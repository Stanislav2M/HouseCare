namespace MaintenanceManagement.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainViewModel MainContent { get; }

    public MainWindowViewModel()
    {
        MainContent = new MainViewModel();
    }
}
