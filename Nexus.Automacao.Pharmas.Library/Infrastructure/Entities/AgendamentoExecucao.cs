namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa uma execucao de agendamento
/// </summary>
public class AgendamentoExecucao
{
    public long CodAgendamentoExecucao { get; set; }
    public long CodAgendamentoSolicitacao { get; set; }
    public int NrTentativa { get; set; }

    // Contexto de execucao
    public string DsWorkerId { get; set; } = string.Empty;
    public string DsMaquina { get; set; } = string.Empty;
    public string DsCorrelationId { get; set; } = string.Empty;

    // Timing
    public DateTime DtInicio { get; set; }
    public DateTime? DtFim { get; set; }
    public long? VlDuracaoMs { get; set; }

    // Resultado
    public bool? FlSucesso { get; set; }
    public string? DsResultado { get; set; }
    public string? DsErroMensagem { get; set; }
    public string? DsErroStackTrace { get; set; }
    public string? DsErroTipo { get; set; }

    // Screenshots
    public string? DsScreenshotPath { get; set; }
    public int NrScreenshotsTotal { get; set; }

    // Metricas
    public int? VlMemoriaMbInicio { get; set; }
    public int? VlMemoriaMbFim { get; set; }
    public int NrPaginasNavegadas { get; set; }

    public bool FlExcluido { get; set; }

    // Navigation properties
    public AgendamentoSolicitacao? Solicitacao { get; set; }
    public ICollection<AgendamentoLog>? Logs { get; set; }
}
