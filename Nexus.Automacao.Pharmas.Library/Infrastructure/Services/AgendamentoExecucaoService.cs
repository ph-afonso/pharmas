using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services;

public class AgendamentoExecucaoService : IAgendamentoExecucaoService
{
    private readonly IAgendamentoExecucaoRepository _repository;
    private readonly IAgendamentoLogRepository _logRepository;

    public AgendamentoExecucaoService(
        IAgendamentoExecucaoRepository repository,
        IAgendamentoLogRepository logRepository)
    {
        _repository = repository;
        _logRepository = logRepository;
    }

    public async Task<AgendamentoExecucaoResponse?> GetByIdAsync(long id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<AgendamentoExecucaoResponse?> GetByIdWithLogsAsync(long id)
    {
        var entity = await _repository.GetByIdWithLogsAsync(id);
        if (entity == null) return null;

        var response = MapToResponse(entity);
        response.Logs = entity.Logs?.Select(MapLogToResponse).ToList();
        return response;
    }

    public async Task<IEnumerable<AgendamentoExecucaoResponse>> GetBySolicitacaoIdAsync(long codSolicitacao)
    {
        var entities = await _repository.GetBySolicitacaoIdAsync(codSolicitacao);
        return entities.Select(MapToResponse);
    }

    public async Task<IEnumerable<AgendamentoLogResponse>> GetLogsByExecucaoIdAsync(long codExecucao)
    {
        var logs = await _logRepository.GetByExecucaoIdAsync(codExecucao);
        return logs.Select(MapLogToResponse);
    }

    private static AgendamentoExecucaoResponse MapToResponse(Entities.AgendamentoExecucao entity)
    {
        return new AgendamentoExecucaoResponse
        {
            CodAgendamentoExecucao = entity.CodAgendamentoExecucao,
            CodAgendamentoSolicitacao = entity.CodAgendamentoSolicitacao,
            NrTentativa = entity.NrTentativa,
            DsWorkerId = entity.DsWorkerId,
            DsMaquina = entity.DsMaquina,
            DsCorrelationId = entity.DsCorrelationId,
            DtInicio = entity.DtInicio,
            DtFim = entity.DtFim,
            VlDuracaoMs = entity.VlDuracaoMs,
            FlSucesso = entity.FlSucesso,
            DsResultado = entity.DsResultado,
            DsErroMensagem = entity.DsErroMensagem,
            DsErroTipo = entity.DsErroTipo,
            DsScreenshotPath = entity.DsScreenshotPath,
            NrScreenshotsTotal = entity.NrScreenshotsTotal,
            NrPaginasNavegadas = entity.NrPaginasNavegadas
        };
    }

    private static AgendamentoLogResponse MapLogToResponse(Entities.AgendamentoLog log)
    {
        return new AgendamentoLogResponse
        {
            CodAgendamentoLog = log.CodAgendamentoLog,
            NrSequencia = log.NrSequencia,
            DtTimestamp = log.DtTimestamp,
            DsNivel = log.DsNivel,
            DsEtapa = log.DsEtapa,
            DsAcao = log.DsAcao,
            DsMensagem = log.DsMensagem,
            DsElementoSeletor = log.DsElementoSeletor,
            DsElementoValor = log.DsElementoValor,
            VlDuracaoMs = log.VlDuracaoMs,
            DsScreenshotPath = log.DsScreenshotPath,
            FlScreenshotErro = log.FlScreenshotErro,
            DsErroTipo = log.DsErroTipo,
            DsErroMensagem = log.DsErroMensagem
        };
    }
}
