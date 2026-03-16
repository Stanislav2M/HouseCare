using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceManagement.Data;
using System.Linq;

namespace MaintenanceManagement.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public LoginViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    private void Login()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter username and password";
            return;
        }

        using var context = new AppDbContext();
        var user = context.Users.FirstOrDefault(u => u.Username == Username);

        if (user == null)
        {
            ErrorMessage = "Invalid username or password";
            return;
        }

        if (!DatabaseSeeder.VerifyPassword(Password, user.PasswordHash))
        {
            ErrorMessage = "Invalid username or password";
            return;
        }

        // Login successful
        _mainViewModel.NavigateToDashboard(user);
    }

    [RelayCommand]
    private void LoginAsAdmin()
    {
        Username = "admin";
        Password = "admin123";
        Login();
    }

    [RelayCommand]
    private void LoginAsManager()
    {
        Username = "manager";
        Password = "manager123";
        Login();
    }

    [RelayCommand]
    private void LoginAsWorker()
    {
        Username = "worker";
        Password = "worker123";
        Login();
    }

    [RelayCommand]
    private void LoginAsResident()
    {
        Username = "resident";
        Password = "resident123";
        Login();
    }
}
