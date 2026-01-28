using System.Collections.Generic;
using System.Collections.ObjectModel;
using ReactiveUI;
using System.Reactive;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System;
using System.Threading.Tasks;
using System.Reactive.Linq;
using System.Linq;

namespace Scheduler.ViewModels
{
    public class EventDisplayViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private Event _event;
        private bool _isEditing;
        private string _title;
        private DateTime _startTime;
        private DateTime _endTime;
        private Room _room;
        private EventCategory _category;
        private Department? _department;
        private int _maxCapacity;
        private int _currentRegistrations;
        private ObservableCollection<Reminder> _reminders;
        private ObservableCollection<CheckIn> _checkIns;
        private Staff _organizer;
        private string _saveResult;
        private readonly MainWindowViewModel _mainWindow;
        private bool _canDelete;
        private bool _canEdit;
        private ObservableCollection<User> _registeredUsers;
        private bool _isUserRegistered;

        public EventDisplayViewModel(Event e, EventService eventService, SchedulerContext context, MainWindowViewModel mainWindow)
        {
            _eventService = eventService;
            _context = context;
            _mainWindow = mainWindow;
            Event = e;
            _title = e.Title;
            _startTime = e.StartTime;
            _endTime = e.EndTime;
            _room = e.Room;
            _category = e.Category;
            _department = e.Department;
            _maxCapacity = e.MaxCapacity;
            _currentRegistrations = EventService.GetTotalCheckInForEvent(e.EventId, context);
            _reminders = new ObservableCollection<Reminder>(e.Reminders);
            _checkIns = new ObservableCollection<CheckIn>(e.CheckIns);
            _organizer = e.Organizer;
            _registeredUsers = new ObservableCollection<User>(EventService.GetUsersForEvent(e, context));

            // Set permissions based on whether current user is the organizer
            bool isOrganizer = _mainWindow.CurrentUser is Staff staff &&
                             e.Organizer != null &&
                             staff.UserId == e.Organizer.UserId;
            _canDelete = isOrganizer;
            _canEdit = isOrganizer;
            if (mainWindow.CurrentUser != null)
            {
                IsUserRegistered = context.CheckIns.Any(c => c.UserId == mainWindow.CurrentUser.UserId && 
                c.EventId == e.EventId);
            }
            

            // Commands
            EditCommand = ReactiveCommand.Create(() => { IsEditing = true; });
            SaveCommand = ReactiveCommand.CreateFromTask(SaveEvent);
            CancelCommand = ReactiveCommand.Create(() => { IsEditing = false; });
            DeleteCommand = ReactiveCommand.CreateFromTask(DeleteEvent);
            BackCommand = ReactiveCommand.Create(GoBack);
            UnregisterCommand = ReactiveCommand.CreateFromTask(UnregisterFromEvent);
        }
        public bool IsUserRegistered
        {
            get => _isUserRegistered;
            set => this.RaiseAndSetIfChanged(ref _isUserRegistered, value);
        }

        private void GoBack()
        {
            var searchViewModel = new SearchViewModel(_eventService, _context, _mainWindow);
            _mainWindow.Content = searchViewModel;
        }

        public ObservableCollection<User> RegisteredUsers
        {
            get => _registeredUsers;
            set => this.RaiseAndSetIfChanged(ref _registeredUsers, value);
        }

        public Event Event
        {
            get => _event;
            private set => this.RaiseAndSetIfChanged(ref _event, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => this.RaiseAndSetIfChanged(ref _isEditing, value);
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

        public Room Room
        {
            get => _room;
            set => this.RaiseAndSetIfChanged(ref _room, value);
        }

        public EventCategory Category
        {
            get => _category;
            set => this.RaiseAndSetIfChanged(ref _category, value);
        }

        public Department? Department
        {
            get => _department;
            set => this.RaiseAndSetIfChanged(ref _department, value);
        }

        public int MaxCapacity
        {
            get => _maxCapacity;
            set => _maxCapacity = value;
        }

        public int CurrentRegistrations
        {
            get => _currentRegistrations;
            set => this.RaiseAndSetIfChanged(ref _currentRegistrations, value);
        }

        public ObservableCollection<Reminder> Reminders
        {
            get => _reminders;
            set => this.RaiseAndSetIfChanged(ref _reminders, value);
        }

        public ObservableCollection<CheckIn> CheckIns
        {
            get => _checkIns;
            set => this.RaiseAndSetIfChanged(ref _checkIns, value);
        }

        public Staff Organizer
        {
            get => _organizer;
            set => this.RaiseAndSetIfChanged(ref _organizer, value);
        }

        public ReactiveCommand<Unit, Unit> EditCommand { get; }
        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }
        public ReactiveCommand<Unit, Unit> DeleteCommand { get; }
        public ReactiveCommand<Unit, Unit> BackCommand { get; }
        public ReactiveCommand<Unit, Unit> UnregisterCommand { get; }

        public string SaveResult
        {
            get => _saveResult;
            set => this.RaiseAndSetIfChanged(ref _saveResult, value);
        }

        public bool CanDelete
        {
            get => _canDelete;
            private set => this.RaiseAndSetIfChanged(ref _canDelete, value);
        }

        public bool CanEdit
        {
            get => _canEdit;
            private set => this.RaiseAndSetIfChanged(ref _canEdit, value);
        }

        private async Task SaveEvent()
        {
            try
            {
                Event.Title = Title;
                Event.StartTime = StartTime;
                Event.EndTime = EndTime;
                Event.Room = Room;
                Event.Category = Category;
                Event.Department = Department;
                Event.MaxCapacity = MaxCapacity;
                Event.CurrentRegistrations = CurrentRegistrations;
                Event.Reminders = new List<Reminder>(Reminders);
                Event.CheckIns = new List<CheckIn>(CheckIns);
                Event.Organizer = Organizer;

                await _context.SaveChangesAsync();
                SaveResult = "Event updated successfully";
                IsEditing = false;
            }
            catch (Exception ex)
            {
                SaveResult = $"Failed to save event: {ex.Message}";
            }
        }
        private async Task UnregisterFromEvent()
        {
            if (_mainWindow.CurrentUser == null || Event == null) return;
            
            var result = UserService.UnregisterUserFromEvent(
                _mainWindow.CurrentUser, 
                Event, 
                _context);

            if (result.Success)
            {
                RegisteredUsers = new ObservableCollection<User>(EventService.GetUsersForEvent(Event, _context));
                CurrentRegistrations = EventService.GetTotalCheckInForEvent(Event.EventId, _context);
                IsUserRegistered = false;
            }
            
            SaveResult = result.Message;
        }

        private async Task DeleteEvent()
        {
            try
            {
                EventService.DeleteEvent(Event.EventId, _context);
                SaveResult = "Event deleted successfully";
                GoBack();
            }
            catch (Exception ex)
            {
                var errorMessage = $"Failed to delete event: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner error: {ex.InnerException.Message}";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += $"\nDetails: {ex.InnerException.InnerException.Message}";
                    }
                }
                SaveResult = errorMessage;
            }
        }
    }
}