namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa um log de execucao
/// </summary>
public class AgendamentoLog
{
    public long CodAgendamentoLog { get; set; }
    public long CodAgendamentoExecucao { get; set; }

    // Detalhes da entrada de log
    public int NrSequencia { get; set; }
    public DateTime DtTimestamp { get; set; }
    public string DsNivel { get; set; } = string.Empty;
    public string DsEtapa { get; set; } = string.Empty;
    public string DsAcao { get; set; } = string.Empty;
    public string? DsMensagem { get; set; }

    // Captura de dados entrada/saida
    public string? DsDadosEntradaJson { get; set; }
    public string? DsDadosSaidaJson { get; set; }

    // Interacao com elemento
    public string? DsElementoSeletor { get; set; }
    public string? DsElementoValor { get; set; }

    // Timing
    public int? VlDuracaoMs { get; set; }

    // Screenshot deste step
    public string? DsScreenshotPath { get; set; }
    public bool FlScreenshotErro { get; set; }

    // Detalhes de erro (se aplicavel)
    public string? DsErroTipo { get; set; }
    public string? DsErroMensagem { get; set; }

    // Navigation property
    public AgendamentoExecucao? Execucao { get; set; }
}
