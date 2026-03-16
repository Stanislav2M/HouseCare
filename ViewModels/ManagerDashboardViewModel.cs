using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceManagement.Data;
using MaintenanceManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace MaintenanceManagement.ViewModels;

public partial class ManagerDashboardViewModel : ViewModelBase
{
    private readonly MainViewModel _mainViewModel;
    private readonly User _currentUser;

    [ObservableProperty]
    private ObservableCollection<MaintenanceRequest> _requests = new();

    [ObservableProperty]
    private ObservableCollection<User> _workers = new();

    [ObservableProperty]
    private MaintenanceRequest? _selectedRequest;

    [ObservableProperty]
    private User? _selectedWorker;

    public ManagerDashboardViewModel(MainViewModel mainViewModel, User currentUser)
    {
        _mainViewModel = mainViewModel;
        _currentUser = currentUser;
        LoadData();
    }

    private void LoadData()
    {
        using var context = new AppDbContext();

        // Load all requests with related data
        var requests = context.MaintenanceRequests
            .Include(r => r.Category)
            .Include(r => r.Resident)
            .Include(r => r.Property)
            .Include(r => r.AssignedWorker)
            .Include(r => r.Logs)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        Requests.Clear();
        foreach (var request in requests)
        {
            Requests.Add(request);
        }

        // Load all workers
        var workers = context.Users
            .Where(u => u.Role == UserRole.Worker)
            .ToList();

        Workers.Clear();
        foreach (var worker in workers)
        {
            Workers.Add(worker);
        }
    }

    [RelayCommand]
    private void AssignWorker()
    {
        if (SelectedRequest == null || SelectedWorker == null)
        {
            return;
        }

        using var context = new AppDbContext();
        var request = context.MaintenanceRequests.Find(SelectedRequest.Id);
        if (request != null)
        {
            request.AssignedWorkerId = SelectedWorker.Id;
            request.Status = RequestStatus.Assigned;
            request.UpdatedAt = System.DateTime.Now;

            // Add system log
            context.MaintenanceLogs.Add(new MaintenanceLog
            {
                RequestId = request.Id,
                UserId = _currentUser.Id,
                Note = $"Assigned to worker: {SelectedWorker.FullName}",
                Timestamp = System.DateTime.Now,
                IsSystemGenerated = true
            });

            context.SaveChanges();
        }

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
