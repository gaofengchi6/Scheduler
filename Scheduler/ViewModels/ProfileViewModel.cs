using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using Scheduler.Services;
using Scheduler.Data;
using Scheduler.Models;
using System;
using System.Threading.Tasks;
namespace Scheduler.ViewModels
{
    public class ProfileViewModel : ViewModelBase
    {
        private readonly SchedulerContext _context;
        private readonly User _user;
        private string _name;
        private string _username;
        private string _email;
        private string _newPassword;
        private string _confirmPassword;
        private string _updateStatus;
        private Department? _departmentInput;
        private EventCategory? _categoryInput;

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }
        public string Username
        {
            get => _username;
            set => this.RaiseAndSetIfChanged(ref _username, value);
        }

        public string Email
        {
            get => _email;
            set => this.RaiseAndSetIfChanged(ref _email, value);
        }

        public string UpdateStatus
        {
            get => _updateStatus;
            set => this.RaiseAndSetIfChanged(ref _updateStatus, value);
        }

        public Department? DepartmentInput
        {
            get => _departmentInput;
            set => this.RaiseAndSetIfChanged(ref _departmentInput, value);
        }

        public EventCategory? CategoryInput
        {
            get => _categoryInput;
            set => this.RaiseAndSetIfChanged(ref _categoryInput, value);
        }

        public string NewPassword
        {
            get => _newPassword;
            set => this.RaiseAndSetIfChanged(ref _newPassword, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => this.RaiseAndSetIfChanged(ref _confirmPassword, value);
        }

        public ObservableCollection<Department> AllDepartments { get; } = new(Enum.GetValues<Department>());
        public ObservableCollection<EventCategory> AllCategories { get; } = new(Enum.GetValues<EventCategory>());

        public bool IsClient => _user is Client;
        public bool IsStaff => _user is Staff;

        public ReactiveCommand<Unit, Unit> UpdateProfileCommand { get; }

        public ProfileViewModel(User user, SchedulerContext context)
        {
            _context = context;
            _user = user;

            Name = user.Name;  
            Username = user.UserName;
            Email = user.Email;

            if (user is Client client)
                CategoryInput = client.PreferredEventCategory;
            else if (user is Staff staff)
                DepartmentInput = staff.Department;

            UpdateProfileCommand = ReactiveCommand.CreateFromTask(UpdateProfileAsync);
        }

        private async Task UpdateProfileAsync()
        {
            if (_user is Client client)
            {
                client.Name = Name;
                client.UserName = Username;
                client.Email = Email;
                client.PreferredEventCategory = CategoryInput.Value;
                UserService.UpdateUser(client, _context);
            }
            else if (_user is Staff staff)
            {
                staff.Name = Name;
                staff.UserName = Username;
                staff.Email = Email;
                staff.Department = DepartmentInput.Value;
                UserService.UpdateUser(staff, _context);
            }
            if (!string.IsNullOrWhiteSpace(NewPassword) || !string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                if (NewPassword != ConfirmPassword)
                {
                    UpdateStatus = "Passwords do not match.";
                    return;
                }

                if (NewPassword.Length < 6)
                {
                    UpdateStatus = "Password must be at least 6 characters.";
                    return;
                }

                _user.SetPassword(NewPassword);
                await _context.SaveChangesAsync();
            }
            UpdateStatus = "Profile updated successfully!";
        }
    }
}