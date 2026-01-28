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
    public class UserDisplayViewModel : ViewModelBase
    {
        private readonly SchedulerContext _context;
        private readonly MainWindowViewModel _mainWindow;
        private readonly User _user;
        private string _statusMessage = string.Empty;

        public UserDisplayViewModel(User user, SchedulerContext context, MainWindowViewModel mainWindow)
        {
            _context = context;
            _mainWindow = mainWindow;
            _user = user;

            // Initialize commands
            BackCommand = ReactiveCommand.Create(GoBack);
            DeleteUserCommand = ReactiveCommand.CreateFromTask(DeleteUser);
        }

        public string Name => _user.Name;
        public string Email => _user.Email;
        public string Username => _user.UserName;
        public DateTime DateJoined => _user.DateJoined;
        public string UserType => _user.Role;
        public string PreferredCategory => _user is Client client ? client.PreferredEventCategory?.ToString() ?? "None" : "N/A";
        public string Department => _user is Staff staff ? staff.Department?.ToString() ?? "None" : "N/A";

        public ObservableCollection<CheckIn> CheckIns { get; } = new();
        public ObservableCollection<Reminder> Reminders { get; } = new();

        public string StatusMessage
        {
            get => _statusMessage;
            set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

        public ReactiveCommand<Unit, Unit> BackCommand { get; }
        public ReactiveCommand<Unit, Unit> DeleteUserCommand { get; }

        private void GoBack()
        {
            var userListViewModel = new UserListViewModel(_context, _mainWindow);
            _mainWindow.Content = userListViewModel;
        }

        private async Task DeleteUser()
        {
            try
            {
                if (_user is Staff)
                {
                    StatusMessage = "Cannot delete staff accounts.";
                    return;
                }

                UserService.DeleteAccount(_user, _context);
                StatusMessage = "User deleted successfully.";
                GoBack();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting user: {ex.Message}";
            }
        }

        public async Task LoadUserData()
        {
            try
            {
                // Load check-ins
                var checkIns = await _context.CheckIns
                    .Where(ci => ci.UserId == _user.UserId)
                    .Include(ci => ci.Event)
                    .OrderByDescending(ci => ci.CheckInTime)
                    .ToListAsync();

                CheckIns.Clear();
                foreach (var checkIn in checkIns)
                {
                    CheckIns.Add(checkIn);
                }

                // Load reminders
                var reminders = await _context.Reminders
                    .Where(r => r.UserId == _user.UserId)
                    .Include(r => r.Event)
                    .OrderByDescending(r => r.NotifyTime)
                    .ToListAsync();

                Reminders.Clear();
                foreach (var reminder in reminders)
                {
                    Reminders.Add(reminder);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading user data: {ex.Message}";
            }
        }
    }
} 