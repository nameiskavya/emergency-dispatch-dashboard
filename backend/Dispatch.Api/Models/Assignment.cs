namespace Dispatch.Api.Models;

public class Assignment
{
    public int Id { get; set; }
    public int IncidentId { get; set; }
    public Incident? Incident { get; set; }
    public int UnitId { get; set; }
    public Unit? Unit { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public int ResponseTimeSeconds { get; set; }
}
