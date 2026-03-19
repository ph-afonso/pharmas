using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IRoboConfiguracaoRepository
{
    Task<IEnumerable<RoboConfiguracao>> GetAllAsync();
    Task<RoboConfiguracao?> GetByIdAsync(int id);
    Task<IEnumerable<RoboConfiguracao>> GetByRoboTipoAsync(int codRoboTipo);
    Task<RoboConfiguracao?> GetByRoboTipoAndFilialAsync(int codRoboTipo, int codFilial);
    Task<IEnumerable<RoboConfiguracao>> GetAtivosAsync();
    Task<int> InsertAsync(RoboConfiguracao entity);
    Task<bool> UpdateAsync(RoboConfiguracao entity);
    Task<bool> SetAtivoAsync(int id, bool ativo);
    Task<bool> SoftDeleteAsync(int id);
}
