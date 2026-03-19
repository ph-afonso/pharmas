using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

public interface IRoboConfiguracaoService
{
    Task<IEnumerable<RoboConfiguracaoResponse>> GetAllAsync();
    Task<RoboConfiguracaoResponse?> GetByIdAsync(int id);
    Task<IEnumerable<RoboConfiguracaoResponse>> GetByRoboTipoAsync(int codRoboTipo);
    Task<IEnumerable<RoboConfiguracaoResponse>> GetAtivosAsync();
    Task<RoboConfiguracaoResponse> CreateAsync(CreateRoboConfiguracaoRequest request);
    Task<bool> UpdateAsync(int id, CreateRoboConfiguracaoRequest request);
    Task<bool> SetAtivoAsync(int id, bool ativo);
    Task<bool> DeleteAsync(int id);
}
