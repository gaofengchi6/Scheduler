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
using Scheduler.Views;

namespace Scheduler.ViewModels
{
    public class EditEventViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private readonly Staff _currentUser;
        private readonly Event _event;
        private readonly MainWindowViewModel _mainWindow;

        private string _title;
        private DateTime _startTime;
        private DateTime _endTime;
        private Room _selectedRoom;
        private EventCategory _selectedCategory;
        private Department _selectedDepartment;
        private string _saveResult;
        private string _startDateText;
        private string _startTimeText;
        private string _endDateText;
        private string _endTimeText;

        public ObservableCollection<Room> AvailableRooms { get; } = new();
        public IEnumerable<Department> Departments => Enum.GetValues(typeof(Department)).Cast<Department>();
    public IEnumerable<EventCategory> Categories => Enum.GetValues(typeof(EventCategory)).Cast<EventCategory>();

        public EditEventViewModel(EventService eventService, SchedulerContext context, Staff currentUser, Event evt, MainWindowViewModel mainWindow)
        {
            _eventService = eventService;
            _context = context;
            _currentUser = currentUser;
            _event = evt;
            _mainWindow = mainWindow;

            // Initialize properties from the event
            Title = evt.Title;
            StartTime = evt.StartTime;
            EndTime = evt.EndTime;
            SelectedRoom = evt.Room;
            SelectedCategory = evt.Category;
            SelectedDepartment = evt.Department ?? Department.General;

            // Initialize commands
            SaveCommand = ReactiveCommand.CreateFromTask(SaveEvent);
            CancelCommand = ReactiveCommand.Create(() => 
            {
                var searchViewModel = new SearchViewModel(_eventService, _context, _mainWindow);
                _mainWindow.Content = searchViewModel;
            });

            // Load available rooms
            LoadRooms();

            // Initialize time text
            StartDateText = StartTime.ToString("MM/dd/yyyy");
            StartTimeText = StartTime.ToString("hh:mm tt");
            EndDateText = EndTime.ToString("MM/dd/yyyy");
            EndTimeText = EndTime.ToString("hh:mm tt");
        }

        private async Task LoadRooms()
        {
            try
            {
                var rooms = await _context.Rooms.ToListAsync();
                AvailableRooms.Clear();
                foreach (var room in rooms)
                {
                    AvailableRooms.Add(room);
                }
            }
            catch (Exception ex)
            {
                SaveResult = $"Error loading rooms: {ex.Message}";
            }
        }

        public string Title
        {
            get => _title;
            set => this.RaiseAndSetIfChanged(ref _title, value);
        }

        public DateTime StartTime
        {
            get => _startTime;
            set => this.RaiseAndSetIfChanged(ref _startTime, value);
        }

        public DateTime EndTime
        {
            get => _endTime;
            set => this.RaiseAndSetIfChanged(ref _endTime, value);
        }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set => this.RaiseAndSetIfChanged(ref _selectedRoom, value);
        }

        public EventCategory SelectedCategory
        {
            get => _selectedCategory;
            set => this.RaiseAndSetIfChanged(ref _selectedCategory, value);
        }

        public Department SelectedDepartment
        {
            get => _selectedDepartment;
            set => this.RaiseAndSetIfChanged(ref _selectedDepartment, value);
        }

        public string SaveResult
        {
            get => _saveResult;
            set => this.RaiseAndSetIfChanged(ref _saveResult, value);
        }

        public string StartDateText
        {
            get => _startDateText;
            set => this.RaiseAndSetIfChanged(ref _startDateText, value);
        }

        public string StartTimeText
        {
            get => _startTimeText;
            set => this.RaiseAndSetIfChanged(ref _startTimeText, value);
        }

        public string EndDateText
        {
            get => _endDateText;
            set => this.RaiseAndSetIfChanged(ref _endDateText, value);
        }

        public string EndTimeText
        {
            get => _endTimeText;
            set => this.RaiseAndSetIfChanged(ref _endTimeText, value);
        }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task SaveEvent()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Title))
                {
                    SaveResult = "Please enter a title for the event";
                    return;
                }
                if (SelectedRoom == null)
                {
                    SaveResult = "Please select a room";
                    return;
                }
                if (!DateTime.TryParse($"{StartDateText} {StartTimeText}", out DateTime startTime) || 
                    !DateTime.TryParse($"{EndDateText} {EndTimeText}", out DateTime endTime))
                {
                    SaveResult = "Please enter valid date and time";
                    return;
                }
                if (startTime >= endTime)
                {
                    SaveResult = "End time must be after start time";
                    return;
                }

                var result = EventService.UpdateEvent(
                    _event,
                    Title,
                    startTime,
                    endTime,
                    SelectedRoom,
                    SelectedCategory,
                    SelectedDepartment,
                    _context
                );

                if (result.Success)
                {
                    SaveResult = result.Message;
                    if (result.UnregisteredUsers.Any())
                    {
                        SaveResult += $"\nUnregistered users: {string.Join(", ", result.UnregisteredUsers)}";
                    }
                    var searchVM = new SearchViewModel(_eventService, _context, _mainWindow);
                    _mainWindow.Content = searchVM;
                }
                else
                {
                    SaveResult = result.Message;
                }
            }
            catch (Exception ex)
            {
                var errorMessage = $"Failed to update event: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner error: {ex.InnerException.Message}";
                }
                SaveResult = errorMessage;
            }
        }
    }
} 