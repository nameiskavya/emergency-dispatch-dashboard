using Dispatch.Api.Hubs;
using Dispatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Dispatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DispatchController : ControllerBase
{
    private readonly IDispatchService _dispatchService;
    private readonly IHubContext<DispatchHub> _hub;

    public DispatchController(IDispatchService dispatchService, IHubContext<DispatchHub> hub)
    {
        _dispatchService = dispatchService;
        _hub = hub;
    }

    [HttpPost("assign/{incidentId}")]
    public async Task<IActionResult> AssignNearestUnit(int incidentId)
    {
        var result = await _dispatchService.SuggestAndAssignUnitAsync(incidentId);

        await _hub.Clients.Group("dispatch-dashboard").SendAsync("DispatchAssignmentCompleted", result);

        return Ok(result);
    }
}
