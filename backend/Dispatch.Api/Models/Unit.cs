namespace Dispatch.Api.Models;

public class Unit
{
    public int Id { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public string UnitType { get; set; } = "BLS";
    public string Status { get; set; } = "Available";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
}
