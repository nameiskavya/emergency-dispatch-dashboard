namespace Dispatch.Api.DTOs;

public class UpdateUnitStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}
