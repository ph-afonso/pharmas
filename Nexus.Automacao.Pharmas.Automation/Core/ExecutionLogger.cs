using Microsoft.Extensions.Logging;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Automation.Core;

/// <summary>
/// Implementacao do logger de execucao que persiste no banco de dados
/// </summary>
public class ExecutionLogger : IExecutionLogger
{
    private readonly IAgendamentoLogRepository _logRepository;
    private readonly ILogger<ExecutionLogger> _logger;
    private int _sequencia;
    private int _paginasNavegadas;

    public long CodAgendamentoExecucao { get; }

    public ExecutionLogger(
        long codAgendamentoExecucao,
        IAgendamentoLogRepository logRepository,
        ILogger<ExecutionLogger> logger)
    {
        CodAgendamentoExecucao = codAgendamentoExecucao;
        _logRepository = logRepository;
        _logger = logger;
        _sequencia = 0;
        _paginasNavegadas = 0;
    }

    public async Task LogStepAsync(
        string etapa,
        string acao,
        string? mensagem = null,
        string? dadosEntradaJson = null,
        string? dadosSaidaJson = null,
        string? elementoSeletor = null,
        string? elementoValor = null,
        int? duracaoMs = null,
        string? screenshotPath = null)
    {
        _sequencia++;
        var log = new AgendamentoLog
        {
            CodAgendamentoExecucao = CodAgendamentoExecucao,
            NrSequencia = _sequencia,
            DtTimestamp = DateTime.Now,
            DsNivel = LogNivel.Info,
            DsEtapa = etapa,
            DsAcao = acao,
            DsMensagem = mensagem,
            DsDadosEntradaJson = dadosEntradaJson,
            DsDadosSaidaJson = dadosSaidaJson,
            DsElementoSeletor = elementoSeletor,
            DsElementoValor = elementoValor,
            VlDuracaoMs = duracaoMs,
            DsScreenshotPath = screenshotPath
        };

        try
        {
            await _logRepository.InsertAsync(log);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao persistir log: {Etapa}/{Acao}", etapa, acao);
        }
    }

    public async Task LogDebugAsync(string etapa, string acao, string? mensagem = null)
    {
        _sequencia++;
        var log = new AgendamentoLog
        {
            CodAgendamentoExecucao = CodAgendamentoExecucao,
            NrSequencia = _sequencia,
            DtTimestamp = DateTime.Now,
            DsNivel = LogNivel.Debug,
            DsEtapa = etapa,
            DsAcao = acao,
            DsMensagem = mensagem
        };

        _logger.LogDebug("[{Etapa}] {Acao}: {Mensagem}", etapa, acao, mensagem);

        try
        {
            await _logRepository.InsertAsync(log);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao persistir log debug");
        }
    }

    public async Task LogInfoAsync(string etapa, string acao, string? mensagem = null)
    {
        _sequencia++;
        var log = new AgendamentoLog
        {
            CodAgendamentoExecucao = CodAgendamentoExecucao,
            NrSequencia = _sequencia,
            DtTimestamp = DateTime.Now,
            DsNivel = LogNivel.Info,
            DsEtapa = etapa,
            DsAcao = acao,
            DsMensagem = mensagem
        };

        _logger.LogInformation("[{Etapa}] {Acao}: {Mensagem}", etapa, acao, mensagem);

        try
        {
            await _logRepository.InsertAsync(log);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao persistir log info");
        }
    }

    public async Task LogWarningAsync(string etapa, string acao, string? mensagem = null)
    {
        _sequencia++;
        var log = new AgendamentoLog
        {
            CodAgendamentoExecucao = CodAgendamentoExecucao,
            NrSequencia = _sequencia,
            DtTimestamp = DateTime.Now,
            DsNivel = LogNivel.Warning,
            DsEtapa = etapa,
            DsAcao = acao,
            DsMensagem = mensagem
        };

        _logger.LogWarning("[{Etapa}] {Acao}: {Mensagem}", etapa, acao, mensagem);

        try
        {
            await _logRepository.InsertAsync(log);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao persistir log warning");
        }
    }

    public async Task LogErrorAsync(string etapa, string acao, Exception ex, string? screenshotPath = null)
    {
        await LogErrorAsync(etapa, acao, ex.Message, ex.GetType().Name, screenshotPath);
    }

    public async Task LogErrorAsync(string etapa, string acao, string mensagemErro, string? tipoErro = null, string? screenshotPath = null)
    {
        _sequencia++;
        var log = new AgendamentoLog
        {
            CodAgendamentoExecucao = CodAgendamentoExecucao,
            NrSequencia = _sequencia,
            DtTimestamp = DateTime.Now,
            DsNivel = LogNivel.Error,
            DsEtapa = etapa,
            DsAcao = acao,
            DsErroMensagem = mensagemErro,
            DsErroTipo = tipoErro,
            DsScreenshotPath = screenshotPath,
            FlScreenshotErro = !string.IsNullOrEmpty(screenshotPath)
        };

        _logger.LogError("[{Etapa}] {Acao}: {TipoErro} - {MensagemErro}", etapa, acao, tipoErro, mensagemErro);

        try
        {
            await _logRepository.InsertAsync(log);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao persistir log de erro");
        }
    }

    public void IncrementPaginasNavegadas()
    {
        _paginasNavegadas++;
    }

    public int GetPaginasNavegadas()
    {
        return _paginasNavegadas;
    }
}
