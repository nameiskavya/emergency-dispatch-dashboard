using Dispatch.Api.DTOs;
using Dispatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Dispatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiDispatchService _aiDispatchService;

    public AiController(IAiDispatchService aiDispatchService)
    {
        _aiDispatchService = aiDispatchService;
    }

    [HttpPost("analyze-incident")]
    public async Task<ActionResult<AiIncidentAnalysisResponse>> AnalyzeIncident(AiIncidentAnalysisRequest request)
    {
        var result = await _aiDispatchService.AnalyzeIncidentAsync(request);
        return Ok(result);
    }
}