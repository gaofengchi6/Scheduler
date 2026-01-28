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
    public class EditUserViewModel : ViewModelBase
    {
        private readonly SchedulerContext _context;
        private readonly MainWindowViewModel _mainWindow;
        private readonly User _user;
        private string _statusMessage = string.Empty;
        private string _name;
        private string _email;
        private string _username;
        private EventCategory? _preferredCategory;

        public EditUserViewModel(User user, SchedulerContext context, MainWindowViewModel mainWindow)
        {
            _context = context;
            _mainWindow = mainWindow;
            _user = user;

            // Initialize edit fields with current values
            _name = user.Name;
            _email = user.Email;
            _username = user.UserName;
            _preferredCategory = user is Client client ? client.PreferredEventCategory : null;

            // Initialize commands
            BackCommand = ReactiveCommand.Create(GoBack);
            SaveCommand = ReactiveCommand.CreateFromTask(SaveChanges);
        }

        public Array AvailableCategories => Enum.GetValues(typeof(EventCategory));

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        public string Email
        {
            get => _email;
            set => this.RaiseAndSetIfChanged(ref _email, value);
        }

        public string Username
        {
            get => _username;
            set => this.RaiseAndSetIfChanged(ref _username, value);
        }

        public EventCategory? PreferredCategory
        {
            get => _preferredCategory;
            set => this.RaiseAndSetIfChanged(ref _preferredCategory, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

        public ReactiveCommand<Unit, Unit> BackCommand { get; }
        public ReactiveCommand<Unit, Unit> SaveCommand { get; }

        private void GoBack()
        {
            var userListViewModel = new UserListViewModel(_context, _mainWindow);
            _mainWindow.Content = userListViewModel;
        }

        private async Task SaveChanges()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Username))
                {
                    StatusMessage = "Please fill in all required fields.";
                    return;
                }

                _user.Name = Name;
                _user.Email = Email;
                _user.UserName = Username;

                if (_user is Client client)
                {
                    client.PreferredEventCategory = PreferredCategory;
                }

                await _context.SaveChangesAsync();
                StatusMessage = "User updated successfully.";
                GoBack();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating user: {ex.Message}";
            }
        }
    }
} 