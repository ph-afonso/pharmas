using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IRoboTipoRepository
{
    Task<IEnumerable<RoboTipo>> GetAllAsync();
    Task<RoboTipo?> GetByIdAsync(int id);
    Task<RoboTipo?> GetByNomeAsync(string nome);
    Task<IEnumerable<RoboTipo>> GetAtivosAsync();
}
