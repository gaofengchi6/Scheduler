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
using System.Reactive.Linq;
using Microsoft.EntityFrameworkCore;
using Scheduler.Views;

namespace Scheduler.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        private readonly EventService _eventService;
        private readonly SchedulerContext _context;
        private readonly MainWindowViewModel _mainWindow;
        private string _searchResult = string.Empty;
        private string _searchText = string.Empty;
        private EventCategory? _selectedCategory;
        private Department? _selectedDepartment;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private bool _isStaff;
        private ObservableCollection<Event> _registeredEvents = new();
        private bool _showRegisteredEvents;

        public ObservableCollection<Event> Events { get; } = new();
        public ObservableCollection<Event> FilteredEvents { get; } = new();
        public ReactiveCommand<Event, Unit> EditEventCommand { get; }
        public ReactiveCommand<Event, Unit> JoinEventCommand { get; }
        public ReactiveCommand<Event, Unit> ViewEventCommand { get; }
        public ReactiveCommand<Unit, Unit> ToggleRegisteredEventsCommand { get; }
        public ObservableCollection<Event> DisplayedEvents => 
             ShowRegisteredEvents ? RegisteredEvents : FilteredEvents;
        public ObservableCollection<Event> RegisteredEvents
        {
            get => _registeredEvents;
            set => this.RaiseAndSetIfChanged(ref _registeredEvents, value);
        }
        public bool ShowRegisteredEvents
        {
            get => _showRegisteredEvents;
            set
            {
                this.RaiseAndSetIfChanged(ref _showRegisteredEvents, value);
                LoadAllEvents().ConfigureAwait(false);
            }
        }

        public string SearchResult
        {
            get => _searchResult;
            set => this.RaiseAndSetIfChanged(ref _searchResult, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                this.RaiseAndSetIfChanged(ref _searchText, value);
                ApplyFilters();
            }
        }

        public EventCategory? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedCategory, value);
                ApplyFilters();
            }
        }

        public Department? SelectedDepartment
        {
            get => _selectedDepartment;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedDepartment, value);
                ApplyFilters();
            }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                this.RaiseAndSetIfChanged(ref _startDate, value);
                ApplyFilters();
            }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                this.RaiseAndSetIfChanged(ref _endDate, value);
                ApplyFilters();
            }
        }

        public IEnumerable<EventCategory> Categories => Enum.GetValues<EventCategory>();
        public IEnumerable<Department> Departments => Enum.GetValues<Department>();

        public bool IsStaff => _isStaff;

        public SearchViewModel(EventService eventService, SchedulerContext context, MainWindowViewModel mainWindow)
        {
            _eventService = eventService;
            _context = context;
            _mainWindow = mainWindow;
            _isStaff = mainWindow.IsStaff;
            EditEventCommand = ReactiveCommand.Create<Event>(EditEvent);
            JoinEventCommand = ReactiveCommand.Create<Event>(JoinEvent);
            ViewEventCommand = ReactiveCommand.Create<Event>(ViewEvent);
            ToggleRegisteredEventsCommand = ReactiveCommand.Create(() => 
            {
                ShowRegisteredEvents = !ShowRegisteredEvents;
            });
            LoadAllEvents().ConfigureAwait(false);
        }

        private void ApplyFilters()
        {
            var filtered = Events.AsEnumerable();

            // Apply text search
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(e => 
                    e.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    e.Room.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            // Apply category filter
            if (SelectedCategory.HasValue)
            {
                filtered = filtered.Where(e => e.Category == SelectedCategory.Value);
            }

            // Apply department filter
            if (SelectedDepartment.HasValue)
            {
                filtered = filtered.Where(e => e.Department == SelectedDepartment.Value);
            }

            // Apply date range filter
            if (StartDate.HasValue)
            {
                filtered = filtered.Where(e => e.StartTime.Date >= StartDate.Value.Date);
            }
            if (EndDate.HasValue)
            {
                filtered = filtered.Where(e => e.StartTime.Date <= EndDate.Value.Date);
            }

            // Update filtered collection
            FilteredEvents.Clear();
            foreach (var evt in filtered.OrderByDescending(e => e.StartTime))
            {
                FilteredEvents.Add(evt);
            }

            SearchResult = $"Found {FilteredEvents.Count} events";
        }

        private void EditEvent(Event evt)
        {
            if (evt != null && _mainWindow.CurrentUser is Staff staff)
            {
                var editViewModel = new EditEventViewModel(_eventService, _context, staff, evt, _mainWindow);
                _mainWindow.Content = editViewModel;
            }
        }

        private async void JoinEvent(Event evt)
        {
            if (evt == null || _mainWindow.CurrentUser == null)
            {
                SearchResult = "Please log in to join events";
                return;
            }
            // add validation
            var result = UserService.RegisterUserForEvent(_mainWindow.CurrentUser, evt, _context, MainWindow.NotificationService);
            SearchResult = result.Message;
        }

        private void ViewEvent(Event evt)
        {
            if (evt != null)
            {
                try
                {
                    SearchResult = $"Viewing event: {evt.Title}";
                    var eventDisplayViewModel = new EventDisplayViewModel(evt, _eventService, _context, _mainWindow);
                    _mainWindow.Content = eventDisplayViewModel;
                }
                catch (Exception ex)
                {
                    SearchResult = $"Error viewing event: {ex.Message}";
                }
            }
            else
            {
                SearchResult = "No event selected";
            }
        }

        //Load all existing events
        private async Task LoadAllEvents()
        {
            try
            {
                if (ShowRegisteredEvents && _mainWindow.CurrentUser != null)
                {
                    var events = await Task.Run(() =>
                        UserService.GetRegisteredEventsForUser(_mainWindow.CurrentUser.UserId, _context));

                    Events.Clear();
                    foreach (var evt in events)
                    {
                        Events.Add(evt);
                    }

                    RegisteredEvents.Clear();
                    foreach (var evt in events)
                    {
                        RegisteredEvents.Add(evt);
                    }
                }
                else
                {
                    var events = await _context.Events
                        .Include(e => e.Room)
                        .Include(e => e.Organizer)
                        .Include(e => e.Reminders)
                        .Include(e => e.CheckIns)
                        .OrderByDescending(e => e.StartTime)
                        .ToListAsync();

                    Events.Clear();
                    foreach (var evt in events)
                    {
                        Events.Add(evt);
                    }
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                SearchResult = $"Error loading events: {ex.Message}";
            }
        }
    }
}
