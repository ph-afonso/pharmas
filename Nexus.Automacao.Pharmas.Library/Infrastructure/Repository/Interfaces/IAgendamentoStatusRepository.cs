using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IAgendamentoStatusRepository
{
    Task<IEnumerable<AgendamentoStatus>> GetAllAsync();
    Task<AgendamentoStatus?> GetByIdAsync(int id);
}
