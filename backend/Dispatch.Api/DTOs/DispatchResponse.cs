namespace Dispatch.Api.DTOs;

public class DispatchResponse
{
    public int IncidentId { get; set; }
    public int UnitId { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public string UnitType { get; set; } = string.Empty;
    public double DistanceKm { get; set; }
    public int ResponseTimeSeconds { get; set; }
    public string Message { get; set; } = string.Empty;
}
