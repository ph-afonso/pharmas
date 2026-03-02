using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardResumoResponse> GetResumoAsync();
}
