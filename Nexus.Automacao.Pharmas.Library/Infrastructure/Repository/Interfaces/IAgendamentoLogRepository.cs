using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IAgendamentoLogRepository
{
    Task<AgendamentoLog?> GetByIdAsync(long id);
    Task<IEnumerable<AgendamentoLog>> GetByExecucaoIdAsync(long codExecucao);
    Task<IEnumerable<AgendamentoLog>> GetByExecucaoIdAndEtapaAsync(long codExecucao, string etapa);
    Task<IEnumerable<AgendamentoLog>> GetErrosByExecucaoIdAsync(long codExecucao);
    Task<int> GetProximaSequenciaAsync(long codExecucao);
    Task<long> InsertAsync(AgendamentoLog entity);
    Task<bool> InsertManyAsync(IEnumerable<AgendamentoLog> entities);
}
