using RecetteApp.Core.DTOs;

namespace RecetteApp.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}
