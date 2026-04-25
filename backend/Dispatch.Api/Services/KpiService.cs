using Dispatch.Api.Data;
using Dispatch.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dispatch.Api.Services;

public class KpiService : IKpiService
{
    private readonly DispatchDbContext _context;

    public KpiService(DispatchDbContext context)
    {
        _context = context;
    }

    public async Task<object> GetDashboardKpisAsync()
    {
        var activeIncidents = await _context.Incidents
            .CountAsync(i => i.Status == "Open" || i.Status == "Assigned");

        var availableUnits = await _context.Units
            .CountAsync(u => u.Status == "Available");

        var avgResponseTime = await _context.Assignments.AnyAsync()
            ? await _context.Assignments.AverageAsync(a => a.ResponseTimeSeconds)
            : 0;

        return new
        {
            activeIncidents,
            availableUnits,
            avgResponseTimeSeconds = Math.Round(avgResponseTime, 1)
        };
    }
}
