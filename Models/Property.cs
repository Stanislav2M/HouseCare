namespace MaintenanceManagement.Models;

public class Property
{
    public int Id { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string BuildingNumber { get; set; } = string.Empty;
    public int Floor { get; set; }
}
