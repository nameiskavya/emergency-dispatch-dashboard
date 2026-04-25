namespace Dispatch.Api.DTOs;

public class AiIncidentAnalysisResponse
{
    public string SuggestedPriority { get; set; } = "Medium";
    public string RecommendedUnitType { get; set; } = "BLS";
    public string Summary { get; set; } = string.Empty;
    public string DispatcherNote { get; set; } = string.Empty;
}