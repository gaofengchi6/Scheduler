using ReactiveUI;
using System.Reactive;
using Scheduler.Models;
using Scheduler.Services;
using Scheduler.Data;
using System;
using System.Threading.Tasks;
namespace Scheduler.ViewModels;
public class LoginViewModel : ViewModelBase
{
    private string _username = string.Empty;
    private string _password = string.Empty;
    private bool _isStaffLogin = true;
    private string _loginResult = string.Empty;
    private readonly SchedulerContext _context;

    public LoginViewModel(SchedulerContext context)
    {
        _context = context;
        
        LoginCommand = ReactiveCommand.CreateFromTask(LoginUser, 
            this.WhenAnyValue(
                x => x.Username,
                x => x.Password,
                (user, pass) => 
                    !string.IsNullOrWhiteSpace(user) &&
                    !string.IsNullOrWhiteSpace(pass)));
    }

    public string Username
    {
        get => _username;
        set => this.RaiseAndSetIfChanged(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => this.RaiseAndSetIfChanged(ref _password, value);
    }

    public bool IsStaffLogin
    {
        get => _isStaffLogin;
        set => this.RaiseAndSetIfChanged(ref _isStaffLogin, value);
    }

    public string LoginResult
    {
        get => _loginResult;
        set => this.RaiseAndSetIfChanged(ref _loginResult, value);
    }

    public ReactiveCommand<Unit, User?> LoginCommand { get; }

    private async Task<User?> LoginUser()
    {
        try
        {
            string role = IsStaffLogin ? "staff" : "client";
            var user = UserService.AuthenticateUser(Username, Password, role, _context);
            
            if (user != null)
            {
                if (IsStaffLogin && user is not Staff)
                {
                    LoginResult = "Invalid staff credentials!";
                    return null;
                }
                LoginResult = "Login Successful!";
                return user;
            }

            LoginResult = "Invalid Credentials!";
            return null;
        }
        catch (Exception ex)
        {
            LoginResult = $"Login failed: {ex.Message}";
            return null;
        }
    }
}