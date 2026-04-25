using Dispatch.Api.Data;
using Dispatch.Api.DTOs;
using Dispatch.Api.Models;
using Dispatch.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dispatch.Api.Services;

public class DispatchService : IDispatchService
{
    private readonly DispatchDbContext _context;

    public DispatchService(DispatchDbContext context)
    {
        _context = context;
    }

    public async Task<DispatchResponse> SuggestAndAssignUnitAsync(int incidentId)
    {
        var incident = await _context.Incidents.FirstOrDefaultAsync(i => i.Id == incidentId);

        if (incident == null)
            throw new InvalidOperationException("Incident not found.");

        if (incident.Status != "Open")
            throw new InvalidOperationException("Only open incidents can be assigned.");

        var availableUnits = await _context.Units
            .Where(u => u.Status == "Available")
            .ToListAsync();

        if (!availableUnits.Any())
            throw new InvalidOperationException("No available EMS units found.");

        var requiredUnitType = GetPreferredUnitType(incident.Priority);

        var preferredUnits = availableUnits
            .Where(u => requiredUnitType == "ALS" ? u.UnitType == "ALS" : true)
            .ToList();

        if (!preferredUnits.Any())
            throw new InvalidOperationException($"No suitable {requiredUnitType} unit available.");

        var nearestUnit = preferredUnits
            .Select(unit => new
            {
                Unit = unit,
                DistanceKm = CalculateDistanceKm(
                    incident.Latitude,
                    incident.Longitude,
                    unit.Latitude,
                    unit.Longitude)
            })
            .OrderBy(x => x.DistanceKm)
            .First();

        var assignedAt = DateTime.UtcNow;
        var responseTimeSeconds = (int)(assignedAt - incident.CreatedAt).TotalSeconds;

        incident.Status = "Assigned";
        incident.AssignedAt = assignedAt;

        nearestUnit.Unit.Status = "Dispatched";
        nearestUnit.Unit.LastUpdatedAt = assignedAt;

        var assignment = new Assignment
        {
            IncidentId = incident.Id,
            UnitId = nearestUnit.Unit.Id,
            AssignedAt = assignedAt,
            ResponseTimeSeconds = responseTimeSeconds
        };

        var auditLog = new AuditLog
        {
            EntityType = "Incident",
            EntityId = incident.Id,
            Action = "Unit Assigned",
            Details = $"Unit {nearestUnit.Unit.UnitCode} assigned to incident {incident.Id}."
        };

        _context.Assignments.Add(assignment);
        _context.AuditLogs.Add(auditLog);

        await _context.SaveChangesAsync();

        return new DispatchResponse
        {
            IncidentId = incident.Id,
            UnitId = nearestUnit.Unit.Id,
            UnitCode = nearestUnit.Unit.UnitCode,
            UnitType = nearestUnit.Unit.UnitType,
            DistanceKm = Math.Round(nearestUnit.DistanceKm, 2),
            ResponseTimeSeconds = responseTimeSeconds,
            Message = "Nearest suitable unit assigned successfully."
        };
    }

    private static string GetPreferredUnitType(string priority)
    {
        return priority switch
        {
            "Critical" => "ALS",
            "High" => "ALS",
            _ => "BLS"
        };
    }

    private static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371;

        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(DegreesToRadians(lat1)) *
            Math.Cos(DegreesToRadians(lat2)) *
            Math.Sin(dLon / 2) *
            Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
