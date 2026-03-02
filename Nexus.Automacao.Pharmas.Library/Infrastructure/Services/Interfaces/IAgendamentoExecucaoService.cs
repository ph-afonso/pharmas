using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

public interface IAgendamentoExecucaoService
{
    Task<AgendamentoExecucaoResponse?> GetByIdAsync(long id);
    Task<AgendamentoExecucaoResponse?> GetByIdWithLogsAsync(long id);
    Task<IEnumerable<AgendamentoExecucaoResponse>> GetBySolicitacaoIdAsync(long codSolicitacao);
    Task<IEnumerable<AgendamentoLogResponse>> GetLogsByExecucaoIdAsync(long codExecucao);
}
