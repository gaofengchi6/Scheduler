using ReactiveUI;
using System.Reactive;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Scheduler.ViewModels
{
    public class UserListViewModel : ViewModelBase
    {
        private readonly SchedulerContext _context;
        private readonly MainWindowViewModel _mainWindow;
        private readonly EventService _eventService;
        private string _searchText = string.Empty;
        private string _searchResult = string.Empty;
        private ObservableCollection<User> _users;
        private User _selectedUser;
        private string _statusMessage = string.Empty;


        public UserListViewModel(SchedulerContext context, MainWindowViewModel mainWindow)
        {
            Console.WriteLine("Initializing UserListViewModel...");
            
            if (context == null)
            {
                Console.WriteLine("Error: context is null!");
                return;
            }
            
            _context = context;
            _mainWindow = mainWindow;
            _eventService = new EventService();
            _users = new ObservableCollection<User>();

            Console.WriteLine("Checking database connection...");
            try
            {
                var dbConnectionTest = _context.Database.CanConnect();
                Console.WriteLine($"Database connection test result: {dbConnectionTest}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database connection error: {ex}");
            }

            // Initialize commands
            LoadUsersCommand = ReactiveCommand.CreateFromTask(LoadUsers);
            ViewUserDetailsCommand = ReactiveCommand.Create<User>(ViewUserDetails);
            EditUserCommand = ReactiveCommand.Create<User>(EditUser);

            Console.WriteLine("Commands initialized, about to load users...");
            // Load users when the view model is created
            LoadUsersCommand.Execute().Subscribe();
            Console.WriteLine("Initial user load command executed");
        }

        public ObservableCollection<User> Users
        {
            get => _users;
            set => this.RaiseAndSetIfChanged(ref _users, value);
        }

        public User SelectedUser
        {
            get => _selectedUser;
            set => this.RaiseAndSetIfChanged(ref _selectedUser, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                this.RaiseAndSetIfChanged(ref _searchText, value);
                ApplySearch();
            }
        }

        public string SearchResult
        {
            get => _searchResult;
            set => this.RaiseAndSetIfChanged(ref _searchResult, value);
        }


        public string StatusMessage
        {
            get => _statusMessage;
            set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

        public ReactiveCommand<Unit, Unit> LoadUsersCommand { get; }
        public ReactiveCommand<User, Unit> ViewUserDetailsCommand { get; }
        public ReactiveCommand<User, Unit> EditUserCommand { get; }

        private async Task LoadUsers()
        {
            try
            {
                Console.WriteLine("Starting to load users...");
                // Get all users and filter to only show clients
                var allUsers = UserService.GetAllUsers(_context).ToList();
                Console.WriteLine($"Total users found: {allUsers.Count}");
                
                var users = allUsers.Where(u => u.Role == "Client").ToList();
                Console.WriteLine($"Client users found: {users.Count}");

                Users.Clear();
                foreach (var user in users)
                {
                    Users.Add(user);
                    Console.WriteLine($"Added user: {user.Name} ({user.Email})");
                }

                SearchResult = $"Found {Users.Count} clients";
                Console.WriteLine($"Finished loading users. Total in collection: {Users.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LoadUsers: {ex}");
                SearchResult = $"Error loading clients: {ex.Message}";
            }
        }

        private void ApplySearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                LoadUsersCommand.Execute().Subscribe();
                return;
            }

            var filteredUsers = Users.Where(u =>
                u.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            Users.Clear();
            foreach (var user in filteredUsers)
            {
                Users.Add(user);
            }

            SearchResult = $"Found {Users.Count} clients matching '{SearchText}'";
        }

        private void ViewUserDetails(User user)
        {
            if (user != null)
            {
                var userDisplayViewModel = new UserDisplayViewModel(user, _context, _mainWindow);
                _mainWindow.Content = userDisplayViewModel;
                userDisplayViewModel.LoadUserData().ConfigureAwait(false);
            }
        }

        private void EditUser(User user)
        {
            if (user == null)
            {
                StatusMessage = "Please select a user to edit.";
                return;
            }

            var editUserViewModel = new EditUserViewModel(user, _context, _mainWindow);
            _mainWindow.Content = editUserViewModel;
        }
    }
} 