using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IAgendamentoScreenshotRepository
{
    Task<AgendamentoScreenshot?> GetByIdAsync(long id);
    Task<IEnumerable<AgendamentoScreenshot>> GetByExecucaoIdAsync(long codExecucao);
    Task<IEnumerable<AgendamentoScreenshot>> GetErrosByExecucaoIdAsync(long codExecucao);
    Task<int> GetProximaSequenciaAsync(long codExecucao);
    Task<long> InsertAsync(AgendamentoScreenshot entity);
    Task<AgendamentoScreenshot?> GetLastByExecucaoIdAsync(long codExecucao);
    Task InsertOcorrenciaScreenshotAsync(long codExecucao, int nrImpressoConhecimentos, int nrCodOcorrencia, string caminhoArquivo, string descricao);
}
