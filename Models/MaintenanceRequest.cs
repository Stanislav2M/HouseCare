using System;
using System.Collections.Generic;

namespace MaintenanceManagement.Models;

public enum Priority
{
    Low,
    Medium,
    High,
    Critical
}

public enum RequestStatus
{
    Pending,
    Assigned,
    InProgress,
    OnHold,
    Completed,
    Cancelled
}

public class MaintenanceRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Priority Priority { get; set; }
    public RequestStatus Status { get; set; }
    public int CategoryId { get; set; }
    public int ResidentId { get; set; }
    public int? AssignedWorkerId { get; set; }
    public int PropertyId { get; set; }

    // Navigation properties
    public MaintenanceCategory Category { get; set; } = null!;
    public User Resident { get; set; } = null!;
    public User? AssignedWorker { get; set; }
    public Property Property { get; set; } = null!;
    public List<MaintenanceLog> Logs { get; set; } = new();
}
