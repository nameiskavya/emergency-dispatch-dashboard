namespace Dispatch.Api.Services.Interfaces;

public interface IKpiService
{
    Task<object> GetDashboardKpisAsync();
}
