namespace MaintenanceManagement.Models;

public enum UserRole
{
    Resident,
    Manager,
    Worker,
    Admin
}

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int? PropertyId { get; set; }

    // Navigation property
    public Property? Property { get; set; }
}
