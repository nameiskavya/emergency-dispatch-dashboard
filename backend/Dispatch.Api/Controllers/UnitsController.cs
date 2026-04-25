using Dispatch.Api.Data;
using Dispatch.Api.DTOs;
using Dispatch.Api.Hubs;
using Dispatch.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Dispatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UnitsController : ControllerBase
{
    private readonly DispatchDbContext _context;
    private readonly IHubContext<DispatchHub> _hub;

    public UnitsController(DispatchDbContext context, IHubContext<DispatchHub> hub)
    {
        _context = context;
        _hub = hub;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Unit>>> GetUnits()
    {
        var units = await _context.Units
            .OrderBy(u => u.UnitCode)
            .ToListAsync();

        return Ok(units);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<Unit>> UpdateStatus(int id, UpdateUnitStatusRequest request)
    {
        var unit = await _context.Units.FindAsync(id);

        if (unit == null)
            return NotFound();

        unit.Status = request.Status;
        unit.LastUpdatedAt = DateTime.UtcNow;

        if (request.Latitude.HasValue)
            unit.Latitude = request.Latitude.Value;

        if (request.Longitude.HasValue)
            unit.Longitude = request.Longitude.Value;

        _context.AuditLogs.Add(new AuditLog
        {
            EntityType = "Unit",
            EntityId = unit.Id,
            Action = "Unit Status Updated",
            Details = $"Unit {unit.UnitCode} status changed to {request.Status}."
        });

        await _context.SaveChangesAsync();
        await _hub.Clients.Group("dispatch-dashboard").SendAsync("UnitUpdated", unit);

        return Ok(unit);
    }
}
