using CommunityToolkit.Mvvm.ComponentModel;
using MaintenanceManagement.Models;

namespace MaintenanceManagement.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase? _currentView;

    [ObservableProperty]
    private User? _currentUser;

    public MainViewModel()
    {
        // Start with login view
        CurrentView = new LoginViewModel(this);
    }

    public void NavigateToLogin()
    {
        CurrentView = new LoginViewModel(this);
        CurrentUser = null;
    }

    public void NavigateToDashboard(User user)
    {
        CurrentUser = user;
        CurrentView = user.Role switch
        {
            UserRole.Manager or UserRole.Admin => new ManagerDashboardViewModel(this, user),
            UserRole.Resident => new ResidentDashboardViewModel(this, user),
            UserRole.Worker => new WorkerDashboardViewModel(this, user),
            _ => new LoginViewModel(this)
        };
    }
}
