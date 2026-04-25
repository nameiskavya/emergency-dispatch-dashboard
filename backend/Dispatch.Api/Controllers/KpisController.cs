using Dispatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dispatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KpisController : ControllerBase
{
    private readonly IKpiService _kpiService;

    public KpisController(IKpiService kpiService)
    {
        _kpiService = kpiService;
    }

    [HttpGet]
    public async Task<IActionResult> GetKpis()
    {
        var kpis = await _kpiService.GetDashboardKpisAsync();
        return Ok(kpis);
    }
}
