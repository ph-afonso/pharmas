using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IAgendamentoExecucaoRepository
{
    Task<AgendamentoExecucao?> GetByIdAsync(long id);
    Task<AgendamentoExecucao?> GetByIdWithLogsAsync(long id);
    Task<IEnumerable<AgendamentoExecucao>> GetBySolicitacaoIdAsync(long codSolicitacao);
    Task<AgendamentoExecucao?> GetUltimaExecucaoAsync(long codSolicitacao);
    Task<long> InsertAsync(AgendamentoExecucao entity);
    Task<bool> UpdateResultadoAsync(long id, bool sucesso, string? resultado, string? erroMensagem, string? erroStackTrace, string? erroTipo);
    Task<bool> UpdateFinalizacaoAsync(long id, DateTime dtFim, long duracaoMs, int paginasNavegadas);
    Task<bool> UpdateScreenshotPathAsync(long id, string screenshotPath, int totalScreenshots);
    Task<bool> UpdateMemoriaFimAsync(long id, int memoriaMb);
}
