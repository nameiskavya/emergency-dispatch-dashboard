namespace Dispatch.Api.DTOs;

public class CreateIncidentRequest
{
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Priority { get; set; } = "Low";
    public string Description { get; set; } = string.Empty;
}
