using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceManagement.Data;
using MaintenanceManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace MaintenanceManagement.ViewModels;

public partial class WorkerDashboardViewModel : ViewModelBase
{
    private readonly MainViewModel _mainViewModel;
    private readonly User _currentUser;

    [ObservableProperty]
    private ObservableCollection<MaintenanceRequest> _assignedRequests = new();

    [ObservableProperty]
    private MaintenanceRequest? _selectedRequest;

    [ObservableProperty]
    private RequestStatus _selectedStatus = RequestStatus.InProgress;

    [ObservableProperty]
    private string _newComment = string.Empty;

    public WorkerDashboardViewModel(MainViewModel mainViewModel, User currentUser)
    {
        _mainViewModel = mainViewModel;
        _currentUser = currentUser;
        LoadData();
    }

    private void LoadData()
    {
        using var context = new AppDbContext();

        // Load requests assigned to this worker
        var requests = context.MaintenanceRequests
            .Include(r => r.Category)
            .Include(r => r.Resident)
            .Include(r => r.Property)
            .Include(r => r.Logs)
                .ThenInclude(l => l.User)
            .Where(r => r.AssignedWorkerId == _currentUser.Id)
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.CreatedAt)
            .ToList();

        AssignedRequests.Clear();
        foreach (var request in requests)
        {
            AssignedRequests.Add(request);
        }
    }

    [RelayCommand]
    private void UpdateStatus()
    {
        if (SelectedRequest == null)
        {
            return;
        }

        using var context = new AppDbContext();
        var request = context.MaintenanceRequests.Find(SelectedRequest.Id);
        if (request != null)
        {
            var oldStatus = request.Status;
            request.Status = SelectedStatus;
            request.UpdatedAt = System.DateTime.Now;

            // Add system log
            context.MaintenanceLogs.Add(new MaintenanceLog
            {
                RequestId = request.Id,
                UserId = _currentUser.Id,
                Note = $"Status changed from {oldStatus} to {SelectedStatus}",
                Timestamp = System.DateTime.Now,
                IsSystemGenerated = true
            });

            context.SaveChanges();
        }

        LoadData();
    }

    [RelayCommand]
    private void AddComment()
    {
        if (SelectedRequest == null || string.IsNullOrWhiteSpace(NewComment))
        {
            return;
        }

        using var context = new AppDbContext();
        var request = context.MaintenanceRequests.Find(SelectedRequest.Id);
        if (request != null)
        {
            request.UpdatedAt = System.DateTime.Now;

            // Add user comment
            context.MaintenanceLogs.Add(new MaintenanceLog
            {
                RequestId = request.Id,
                UserId = _currentUser.Id,
                Note = NewComment,
                Timestamp = System.DateTime.Now,
                IsSystemGenerated = false
            });

            context.SaveChanges();
        }

        NewComment = string.Empty;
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
