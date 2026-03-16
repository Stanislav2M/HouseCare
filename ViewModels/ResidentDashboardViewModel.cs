using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceManagement.Data;
using MaintenanceManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace MaintenanceManagement.ViewModels;

public partial class ResidentDashboardViewModel : ViewModelBase
{
    private readonly MainViewModel _mainViewModel;
    private readonly User _currentUser;

    [ObservableProperty]
    private ObservableCollection<MaintenanceRequest> _myRequests = new();

    [ObservableProperty]
    private ObservableCollection<MaintenanceCategory> _categories = new();

    [ObservableProperty]
    private string _newRequestTitle = string.Empty;

    [ObservableProperty]
    private string _newRequestDescription = string.Empty;

    [ObservableProperty]
    private MaintenanceCategory? _selectedCategory;

    [ObservableProperty]
    private Priority _selectedPriority = Priority.Medium;

    [ObservableProperty]
    private bool _isCreatingRequest = false;

    public ResidentDashboardViewModel(MainViewModel mainViewModel, User currentUser)
    {
        _mainViewModel = mainViewModel;
        _currentUser = currentUser;
        LoadData();
    }

    private void LoadData()
    {
        using var context = new AppDbContext();

        // Load user's requests
        var requests = context.MaintenanceRequests
            .Include(r => r.Category)
            .Include(r => r.Property)
            .Include(r => r.AssignedWorker)
            .Where(r => r.ResidentId == _currentUser.Id)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        MyRequests.Clear();
        foreach (var request in requests)
        {
            MyRequests.Add(request);
        }

        // Load categories
        var categories = context.MaintenanceCategories.ToList();
        Categories.Clear();
        foreach (var category in categories)
        {
            Categories.Add(category);
        }
    }

    [RelayCommand]
    private void ShowCreateRequest()
    {
        IsCreatingRequest = true;
        NewRequestTitle = string.Empty;
        NewRequestDescription = string.Empty;
        SelectedCategory = Categories.FirstOrDefault();
        SelectedPriority = Priority.Medium;
    }

    [RelayCommand]
    private void CancelCreateRequest()
    {
        IsCreatingRequest = false;
    }

    [RelayCommand]
    private void CreateRequest()
    {
        if (string.IsNullOrWhiteSpace(NewRequestTitle) ||
            string.IsNullOrWhiteSpace(NewRequestDescription) ||
            SelectedCategory == null ||
            _currentUser.PropertyId == null)
        {
            return;
        }

        using var context = new AppDbContext();
        var request = new MaintenanceRequest
        {
            Title = NewRequestTitle,
            Description = NewRequestDescription,
            CategoryId = SelectedCategory.Id,
            Priority = SelectedPriority,
            Status = RequestStatus.Pending,
            ResidentId = _currentUser.Id,
            PropertyId = _currentUser.PropertyId.Value,
            CreatedAt = System.DateTime.Now,
            UpdatedAt = System.DateTime.Now
        };

        context.MaintenanceRequests.Add(request);
        context.SaveChanges();

        IsCreatingRequest = false;
        LoadData();
    }

    [RelayCommand]
    private void Logout()
    {
        _mainViewModel.NavigateToLogin();
    }

    [RelayCommand]
    private void Refresh()
    {
        LoadData();
    }
}
