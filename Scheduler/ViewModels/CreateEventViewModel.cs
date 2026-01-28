using ReactiveUI;
using System.Reactive;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Scheduler.ViewModels
{
    public class CreateEventViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private readonly User _currentUser;
        private readonly MainWindowViewModel _mainWindow;
        private string _title;
        private DateTime _startTime = DateTime.Now;
        private DateTime _endTime = DateTime.Now.AddHours(1);
        private Room _selectedRoom;
        private EventCategory _selectedCategory = Models.EventCategory.Other;
        private Department _selectedDepartment = Models.Department.General;
        private string _saveResult;
        private string _startDateText;
        private string _startTimeText;
        private string _endDateText;
        private string _endTimeText;

        public CreateEventViewModel(EventService eventService, SchedulerContext context, User currentUser, MainWindowViewModel mainWindow)
        {
            _eventService = eventService;
            _context = context;
            _currentUser = currentUser;
            _mainWindow = mainWindow;

            CreateCommand = ReactiveCommand.CreateFromTask(CreateEvent);
            CancelCommand = ReactiveCommand.Create(() =>
            {
                var searchVM = new SearchViewModel(_eventService, _context, _mainWindow);
                _mainWindow.Content = searchVM;
            });

            LoadAvailableRooms();

            // Initialize time text
            StartDateText = _startTime.ToString("MM/dd/yyyy");
            StartTimeText = _startTime.ToString("hh:mm tt");
            EndDateText = _endTime.ToString("MM/dd/yyyy");
            EndTimeText = _endTime.ToString("hh:mm tt");
        }

        public string Title
        {
            get => _title;
            set => this.RaiseAndSetIfChanged(ref _title, value);
        }

        public string StartDateText
        {
            get => _startDateText;
            set
            {
                this.RaiseAndSetIfChanged(ref _startDateText, value);
                UpdateStartTime();
            }
        }

        public string StartTimeText
        {
            get => _startTimeText;
            set
            {
                this.RaiseAndSetIfChanged(ref _startTimeText, value);
                UpdateStartTime();
            }
        }

        public string EndDateText
        {
            get => _endDateText;
            set
            {
                this.RaiseAndSetIfChanged(ref _endDateText, value);
                UpdateEndTime();
            }
        }

        public string EndTimeText
        {
            get => _endTimeText;
            set
            {
                this.RaiseAndSetIfChanged(ref _endTimeText, value);
                UpdateEndTime();
            }
        }

        private void UpdateStartTime()
        {
            if (DateTime.TryParse($"{StartDateText} {StartTimeText}", out DateTime result))
            {
                _startTime = result;
                this.RaisePropertyChanged(nameof(StartTime));
            }
        }

        private void UpdateEndTime()
        {
            if (DateTime.TryParse($"{EndDateText} {EndTimeText}", out DateTime result))
            {
                _endTime = result;
                this.RaisePropertyChanged(nameof(EndTime));
            }
        }

        public DateTime StartTime
        {
            get => _startTime;
            set
            {
                if (value != _startTime)
                {
                    _startTime = value;
                    StartDateText = value.ToString("MM/dd/yyyy");
                    StartTimeText = value.ToString("hh:mm tt");
                    this.RaisePropertyChanged(nameof(StartTime));
                }
            }
        }

        public DateTime EndTime
        {
            get => _endTime;
            set
            {
                if (value != _endTime)
                {
                    _endTime = value;
                    EndDateText = value.ToString("MM/dd/yyyy");
                    EndTimeText = value.ToString("hh:mm tt");
                    this.RaisePropertyChanged(nameof(EndTime));
                }
            }
        }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedRoom, value);
                this.RaisePropertyChanged(nameof(SelectedRoom));
            }
        }

        public EventCategory SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedCategory, value);
                this.RaisePropertyChanged(nameof(SelectedCategory));
            }
        }

        public Department SelectedDepartment
        {
            get => _selectedDepartment;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedDepartment, value);
                this.RaisePropertyChanged(nameof(SelectedDepartment));
            }
        }

        public string SaveResult
        {
            get => _saveResult;
            set => this.RaiseAndSetIfChanged(ref _saveResult, value);
        }

        public ObservableCollection<Room> AvailableRooms { get; } = new();
        public IEnumerable<EventCategory> Categories => Enum.GetValues<EventCategory>();
        public IEnumerable<Department> Departments => Enum.GetValues<Department>();

        public ReactiveCommand<Unit, Unit> CreateCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        // Load all available rooms
        private void LoadAvailableRooms()
        {
            try
            {
                var rooms = _context.Rooms.ToList();
                AvailableRooms.Clear();
                foreach (var room in rooms)
                {
                    AvailableRooms.Add(room);
                }
                if (AvailableRooms.Any())
                {
                    SelectedRoom = AvailableRooms.First();
                }
            }
            catch (Exception ex)
            {
                SaveResult = $"Error loading rooms: {ex.Message}";
            }
        }


        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                SaveResult = "Please enter a title for the event";
                return false;
            }

            if (!DateTime.TryParse($"{StartDateText} {StartTimeText}", out DateTime startTime) || 
                !DateTime.TryParse($"{EndDateText} {EndTimeText}", out DateTime endTime))
            {
                SaveResult = "Please enter valid date and time";
                return false;
            }

            if (startTime >= endTime)
            {
                SaveResult = "End time must be after start time";
                return false;
            }

            return true;
        }

        // Handle Event Creation
        private async Task CreateEvent()
        {
            try
            {
                if (!ValidateInputs())
                {
                    return;
                }

                var startTime = DateTime.Parse($"{StartDateText} {StartTimeText}");
                var endTime = DateTime.Parse($"{EndDateText} {EndTimeText}");

                if (endTime <= startTime)
                {
                    SaveResult = "End time must be after start time";
                    return;
                }

                if (SelectedRoom == null)
                {
                    SaveResult = "Please select a room";
                    return;
                }

                if (SelectedCategory == null)
                {
                    SaveResult = "Please select a category";
                    return;
                }

                if (SelectedDepartment == null)
                {
                    SaveResult = "Please select a department";
                    return;
                }

                if (_currentUser is not Staff staff)
                {
                    SaveResult = "Only staff members can create events";
                    return;
                }
                TimeSlot timeslot = new TimeSlot(startTime, endTime);
                RegistrationResult result = RoomService.ReserveRoom(SelectedRoom.RoomId, timeslot, _context);
                if (result.Success)
                {
                    SaveResult = result.Message + "Event created successfully!";

                }
                else
                {
                    SaveResult = result.Message;
                    return;
                }

                EventService.CreateEvent(
                    Title,
                    startTime,
                    endTime,
                    SelectedRoom,
                    SelectedCategory,
                    SelectedDepartment,
                    _context,
                    staff
                );


                SaveResult = "Event created successfully!";
                var searchVM = new SearchViewModel(_eventService, _context, _mainWindow);
                _mainWindow.Content = searchVM;
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                SaveResult = $"Failed to create event: {errorMessage}";
            }
        }
    }
} 