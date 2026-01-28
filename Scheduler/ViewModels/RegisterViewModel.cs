using ReactiveUI;
using System.Collections.Generic;
using System.Reactive;
using System;
using System.Linq;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System.Threading.Tasks;

namespace Scheduler.ViewModels;
public class RegisterViewModel : ViewModelBase
{
    private readonly SchedulerContext _context;
    private string _registrationResult = string.Empty;
    private bool _isStaffRegistration = true;
    private string _name;
    private string _username;
    private string _email;
    private string _password;
    private string _confirmPassword;
    private Department _departmentInput;
    private EventCategory _categoryInput;
    public RegisterViewModel(SchedulerContext context)
    {
        _context = context;
        
        RegisterCommand = ReactiveCommand.CreateFromTask(RegisterUser, 
            this.WhenAnyValue(
                x => x.Name,
                x => x.Username,
                x => x.Email,
                x => x.Password,
                x => x.ConfirmPassword,
                (name, username, email, pass, confirmPass) => 
                    !string.IsNullOrWhiteSpace(name) &&
                    !string.IsNullOrWhiteSpace(username) &&
                    !string.IsNullOrWhiteSpace(email) && email.Contains("@") &&
                    !string.IsNullOrWhiteSpace(pass) && pass.Length >= 6 &&
                    pass == confirmPass));
    }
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

    public string Password
    {
        get => _password;
        set => this.RaiseAndSetIfChanged(ref _password, value);
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => this.RaiseAndSetIfChanged(ref _confirmPassword, value);
    }

    public Department DepartmentInput
    {
        get => _departmentInput;
        set => this.RaiseAndSetIfChanged(ref _departmentInput, value);
    }
    public EventCategory CategoryInput
    {
        get => _categoryInput;
        set => this.RaiseAndSetIfChanged(ref _categoryInput, value);
    }
    public bool IsStaffRegistration
    {
        get => _isStaffRegistration;
        set => this.RaiseAndSetIfChanged(ref _isStaffRegistration, value);
    }

    public string RegistrationResult
    {
        get => _registrationResult;
        set => this.RaiseAndSetIfChanged(ref _registrationResult, value);
    }

    public ReactiveCommand<Unit, Unit> RegisterCommand { get; }

    public IEnumerable<Department> AllDepartments => Enum.GetValues(typeof(Department)).Cast<Department>();
    public IEnumerable<EventCategory> AllCategories => Enum.GetValues(typeof(EventCategory)).Cast<EventCategory>();


    private async Task RegisterUser()
    {
        try
        {
            string result;

            if (IsStaffRegistration)
            {
                result = UserService.RegisterStaff(Name, Username, Email, DepartmentInput, Password, _context);
            }
            else
            {
                result = UserService.RegisterClient(Name, Username, Email, CategoryInput, Password, _context);
            }

            RegistrationResult = result;
        }
        catch (Exception ex)
        {
            RegistrationResult = $"Registration failed: {ex.Message}";
        }
    }
}