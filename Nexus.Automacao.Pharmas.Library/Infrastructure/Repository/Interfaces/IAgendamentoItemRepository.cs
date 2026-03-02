using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IAgendamentoItemRepository
{
    Task<AgendamentoItem?> GetByIdAsync(long id);
    Task<IEnumerable<AgendamentoItem>> GetBySolicitacaoIdAsync(long codSolicitacao);
    Task<AgendamentoItem?> GetByChaveNfeAsync(string chaveNfe);
    Task<long> InsertAsync(AgendamentoItem entity);
    Task<bool> InsertManyAsync(IEnumerable<AgendamentoItem> entities);
    Task<bool> UpdateResultadoAsync(long id, bool processado, string? resultado);
    Task<bool> UpdateResultadosByChaveNfeAsync(long codSolicitacao, string chaveNfe, bool processado, string? resultado);
}
