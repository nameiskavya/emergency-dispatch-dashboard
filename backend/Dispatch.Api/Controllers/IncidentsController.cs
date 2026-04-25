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
public class IncidentsController : ControllerBase
{
    private readonly DispatchDbContext _context;
    private readonly IHubContext<DispatchHub> _hub;

    public IncidentsController(DispatchDbContext context, IHubContext<DispatchHub> hub)
    {
        _context = context;
        _hub = hub;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Incident>>> GetIncidents()
    {
        var incidents = await _context.Incidents
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Ok(incidents);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<Incident>>> GetActiveIncidents()
    {
        var incidents = await _context.Incidents
            .Where(i => i.Status == "Open" || i.Status == "Assigned")
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Ok(incidents);
    }

    [HttpPost]
    public async Task<ActionResult<Incident>> CreateIncident(CreateIncidentRequest request)
    {
        var incident = new Incident
        {
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Priority = request.Priority,
            Description = request.Description,
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        _context.Incidents.Add(incident);

        _context.AuditLogs.Add(new AuditLog
        {
            EntityType = "Incident",
            EntityId = incident.Id,
            Action = "Incident Created",
            Details = $"Incident created at {request.Address}."
        });

        await _context.SaveChangesAsync();
        await _hub.Clients.Group("dispatch-dashboard").SendAsync("IncidentCreated", incident);

        return CreatedAtAction(nameof(GetIncidents), new { id = incident.Id }, incident);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<Incident>> UpdateStatus(int id, UpdateIncidentStatusRequest request)
    {
        var incident = await _context.Incidents.FindAsync(id);

        if (incident == null)
            return NotFound();

        incident.Status = request.Status;

        if (request.Status == "Closed")
            incident.ClosedAt = DateTime.UtcNow;

        _context.AuditLogs.Add(new AuditLog
        {
            EntityType = "Incident",
            EntityId = incident.Id,
            Action = "Incident Status Updated",
            Details = $"Incident status changed to {request.Status}."
        });

        await _context.SaveChangesAsync();
        await _hub.Clients.Group("dispatch-dashboard").SendAsync("IncidentUpdated", incident);

        return Ok(incident);
    }
}
