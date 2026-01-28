using System;
using System.Reactive.Linq;
using ReactiveUI;
using Scheduler.Data;
using Scheduler.Models;
using Scheduler.Services;
using System.Reactive;

namespace Scheduler.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private ViewModelBase _content;
        private SchedulerContext _context;
        private EventService _eventService;
        private User? _currentUser;
        private Boolean _visibleNavigation;
        private string _saveResult = string.Empty;
        private bool _isStaff;


        public bool IsLoggedOut => !VisibleNavigation;
        public bool IsStaff
        {
            get => _isStaff;
            private set => this.RaiseAndSetIfChanged(ref _isStaff, value);
        }

        public Boolean VisibleNavigation
        {
            get => _visibleNavigation;
            private set
            {
                this.RaiseAndSetIfChanged(ref _visibleNavigation, value);
                this.RaisePropertyChanged(nameof(IsLoggedOut));
            }
        }

        public ViewModelBase Content
        {
            get => _content;
            set => this.RaiseAndSetIfChanged(ref _content, value);
        }

        public User? CurrentUser
        {
            get => _currentUser;
            private set => this.RaiseAndSetIfChanged(ref _currentUser, value);
        }

        public string SaveResult
        {
            get => _saveResult;
            set => this.RaiseAndSetIfChanged(ref _saveResult, value);
        }

        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
        public ReactiveCommand<Unit, Unit> LoginCommand { get; }
        public ReactiveCommand<Unit, Unit> ProfileCommand { get; }
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> ManageRoomsCommand { get; }
        public ReactiveCommand<Unit, Unit> SearchCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateEventCommand { get; }
        public ReactiveCommand<Unit, Unit> ShowUserListCommand { get; }

        public MainWindowViewModel()
        {
            _context = new SchedulerContext();
            _eventService = new EventService();
            RegisterCommand = ReactiveCommand.Create(ShowRegister);
            LoginCommand = ReactiveCommand.Create(ShowLogin);
            LogoutCommand = ReactiveCommand.Create(Logout);
            ManageRoomsCommand = ReactiveCommand.Create(ShowRoom);
            SearchCommand = ReactiveCommand.Create(ShowSearch);
            CreateEventCommand = ReactiveCommand.Create(ShowCreateEvent);
            ProfileCommand = ReactiveCommand.Create(ShowProfile);
            ShowUserListCommand = ReactiveCommand.Create(() => {
                Console.WriteLine("ShowUserListCommand executed");
                ShowUserList();
            });
            ShowLogin();
        }

        private void ShowCreateEvent()
        {
            if (CurrentUser is not Staff staff)
            {
                SaveResult = "Only staff members can create events";
                return;
            }
            var createEventVM = new CreateEventViewModel(_eventService, _context, staff, this);
            Content = createEventVM;
        }

        private void ShowSearch()
        {
            var searchVM = new SearchViewModel(_eventService, _context, this);
            Content = searchVM;
        }

        private void ShowRoom()
        {
            if (CurrentUser is not Staff staff)
            {
                SaveResult = "Only staff members can manage rooms";
                return;
            }
            var roomVM = new RoomListViewModel(_context, staff);
            Content = roomVM;
        }

        private void ShowRegister()
        {
            var registerVM = new RegisterViewModel(_context);
            Content = registerVM;
        }

        private void ShowLogin()
        {
            var loginVm = new LoginViewModel(_context);
            loginVm.LoginCommand.Subscribe(user =>
            {
                if (user != null)
                {
                    if (user is Staff staff)
                    {
                        PrepareMainPage(staff);
                    }
                    else if (user is Client client)
                    {
                        // For clients, only show search view and hide staff-only features
                        CurrentUser = client;
                        VisibleNavigation = true;
                        IsStaff = false;
                        ShowSearch();
                    }
                }
            });

            Content = loginVm;
        }

        private void Logout()
        {
            CurrentUser = null;
            VisibleNavigation = false;
            IsStaff = false;
            ShowLogin();
        }

        private void ShowProfile()
        {
            if (CurrentUser != null)
            {
                var profileVM = new ProfileViewModel(CurrentUser, _context);
                Content = profileVM;
            }
            else
            {
                SaveResult = "Please log in to view your profile";
                ShowLogin();
            }
        }

        private void PrepareMainPage(Staff user)
        {
            CurrentUser = user;
            VisibleNavigation = true;
            IsStaff = true;
            ShowSearch();
        }

        private void ShowUserList()
        {
            Console.WriteLine($"ShowUserList called. CurrentUser: {_currentUser?.GetType().Name ?? "null"}, IsStaff: {IsStaff}");
            if (_currentUser is Staff)
            {
                Console.WriteLine("Creating new UserListViewModel...");
                Content = new UserListViewModel(_context, this);
                Console.WriteLine("UserListViewModel set as Content");
            }
            else
            {
                Console.WriteLine("Current user is not Staff, cannot show user list");
                SaveResult = "Only staff members can manage users";
            }
        }
    }
}