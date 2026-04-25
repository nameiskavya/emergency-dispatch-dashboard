using Dispatch.Api.DTOs;
using Dispatch.Api.Services.Interfaces;
using System.Threading.Tasks;

namespace Dispatch.Api.Services;

public class AiDispatchService : IAiDispatchService
{
    public Task<AiIncidentAnalysisResponse> AnalyzeIncidentAsync(AiIncidentAnalysisRequest request)
    {
        var text = request.Description.ToLower();

        var priority = "Medium";
        var unitType = "BLS";

        if (text.Contains("chest pain") || text.Contains("difficulty breathing") || text.Contains("unconscious") || text.Contains("stroke"))
        {
            priority = "High";
            unitType = "ALS";
        }

        if (text.Contains("cardiac arrest") || text.Contains("not breathing") || text.Contains("severe bleeding"))
        {
            priority = "Critical";
            unitType = "ALS";
        }

        if (text.Contains("minor") || text.Contains("small cut") || text.Contains("sprain"))
        {
            priority = "Low";
            unitType = "BLS";
        }

        var response = new AiIncidentAnalysisResponse
        {
            SuggestedPriority = priority,
            RecommendedUnitType = unitType,
            Summary = $"Incident reported at {request.Address}: {request.Description}",
            DispatcherNote = $"AI suggests {priority} priority and recommends a {unitType} unit based on reported symptoms."
        };

        return Task.FromResult(response);
    }
}