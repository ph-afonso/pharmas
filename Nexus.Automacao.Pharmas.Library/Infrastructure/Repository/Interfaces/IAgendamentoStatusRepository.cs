using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IAgendamentoStatusRepository
{
    Task<IEnumerable<AgendamentoStatus>> GetAllAsync();
    Task<AgendamentoStatus?> GetByIdAsync(int id);
    Task InsertAsync(AgendamentoStatus entity);
    Task<bool> UpdateAsync(AgendamentoStatus entity);
    Task<bool> SoftDeleteAsync(int id);
}
