using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

public interface IRoboTipoService
{
    Task<IEnumerable<RoboTipoResponse>> GetAllAsync();
    Task<RoboTipoResponse?> GetByIdAsync(int id);
    Task<IEnumerable<RoboTipoResponse>> GetAtivosAsync();
    Task<RoboTipoResponse> CreateAsync(CreateRoboTipoRequest request);
    Task<bool> UpdateAsync(int id, CreateRoboTipoRequest request);
    Task<bool> DeleteAsync(int id);
}
