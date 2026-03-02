using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

public interface IRoboTipoService
{
    Task<IEnumerable<RoboTipoResponse>> GetAllAsync();
    Task<RoboTipoResponse?> GetByIdAsync(int id);
    Task<IEnumerable<RoboTipoResponse>> GetAtivosAsync();
}
