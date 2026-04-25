using Dispatch.Api.DTOs;

namespace Dispatch.Api.Services.Interfaces;

public interface IDispatchService
{
    Task<DispatchResponse> SuggestAndAssignUnitAsync(int incidentId);
}
