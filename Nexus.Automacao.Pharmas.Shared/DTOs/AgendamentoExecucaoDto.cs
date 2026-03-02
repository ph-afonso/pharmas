namespace Nexus.Automacao.Pharmas.Shared.DTOs;

/// <summary>
/// DTO de resposta para execucao de agendamento
/// </summary>
public class AgendamentoExecucaoResponse
{
    public long CodAgendamentoExecucao { get; set; }
    public long CodAgendamentoSolicitacao { get; set; }
    public int NrTentativa { get; set; }
    public string DsWorkerId { get; set; } = string.Empty;
    public string DsMaquina { get; set; } = string.Empty;
    public string DsCorrelationId { get; set; } = string.Empty;
    public DateTime DtInicio { get; set; }
    public DateTime? DtFim { get; set; }
    public long? VlDuracaoMs { get; set; }
    public bool? FlSucesso { get; set; }
    public string? DsResultado { get; set; }
    public string? DsErroMensagem { get; set; }
    public string? DsErroTipo { get; set; }
    public string? DsScreenshotPath { get; set; }
    public int NrScreenshotsTotal { get; set; }
    public int NrPaginasNavegadas { get; set; }
    public List<AgendamentoLogResponse>? Logs { get; set; }
}

/// <summary>
/// DTO de resposta para log de execucao
/// </summary>
public class AgendamentoLogResponse
{
    public long CodAgendamentoLog { get; set; }
    public int NrSequencia { get; set; }
    public DateTime DtTimestamp { get; set; }
    public string DsNivel { get; set; } = string.Empty;
    public string DsEtapa { get; set; } = string.Empty;
    public string DsAcao { get; set; } = string.Empty;
    public string? DsMensagem { get; set; }
    public string? DsElementoSeletor { get; set; }
    public string? DsElementoValor { get; set; }
    public int? VlDuracaoMs { get; set; }
    public string? DsScreenshotPath { get; set; }
    public bool FlScreenshotErro { get; set; }
    public string? DsErroTipo { get; set; }
    public string? DsErroMensagem { get; set; }
}

/// <summary>
/// DTO para criacao de log de execucao (uso interno)
/// </summary>
public class CreateAgendamentoLogRequest
{
    public long CodAgendamentoExecucao { get; set; }
    public int NrSequencia { get; set; }
    public string DsNivel { get; set; } = "INFO";
    public string DsEtapa { get; set; } = string.Empty;
    public string DsAcao { get; set; } = string.Empty;
    public string? DsMensagem { get; set; }
    public string? DsDadosEntradaJson { get; set; }
    public string? DsDadosSaidaJson { get; set; }
    public string? DsElementoSeletor { get; set; }
    public string? DsElementoValor { get; set; }
    public int? VlDuracaoMs { get; set; }
    public string? DsScreenshotPath { get; set; }
    public bool FlScreenshotErro { get; set; }
    public string? DsErroTipo { get; set; }
    public string? DsErroMensagem { get; set; }
}
