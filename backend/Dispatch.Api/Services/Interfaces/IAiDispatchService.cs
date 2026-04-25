using Dispatch.Api.DTOs;

namespace Dispatch.Api.Services.Interfaces;

public interface IAiDispatchService
{
    Task<AiIncidentAnalysisResponse> AnalyzeIncidentAsync(AiIncidentAnalysisRequest request);
}