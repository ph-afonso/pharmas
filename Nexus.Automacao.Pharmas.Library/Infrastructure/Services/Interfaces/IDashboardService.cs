using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardResumoResponse> GetResumoAsync();
}
