using System;

namespace MaintenanceManagement.Models;

public class MaintenanceLog
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public int UserId { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public bool IsSystemGenerated { get; set; }

    // Navigation properties
    public MaintenanceRequest Request { get; set; } = null!;
    public User User { get; set; } = null!;
}
