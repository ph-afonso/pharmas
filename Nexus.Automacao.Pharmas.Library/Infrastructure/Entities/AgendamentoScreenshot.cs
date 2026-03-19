namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa um screenshot de execucao
/// </summary>
public class AgendamentoScreenshot
{
    public long CodAgendamentoScreenshot { get; set; }
    public long CodAgendamentoExecucao { get; set; }
    public long? CodAgendamentoLog { get; set; }

    // Detalhes do screenshot
    public int NrSequencia { get; set; }
    public DateTime DtCaptura { get; set; }
    public string DsDescricao { get; set; } = string.Empty;
    public string DsCaminhoArquivo { get; set; } = string.Empty;
    public string DsCaminhoRelativo { get; set; } = string.Empty;
    public long VlTamanhoBytes { get; set; }

    // Contexto
    public string? DsUrlPagina { get; set; }
    public string? DsEtapa { get; set; }
    public bool FlErro { get; set; }

    // Vinculo com ocorrencia
    public int? NrImpressoConhecimentos { get; set; }
    public int? NrCodOcorrencia { get; set; }

    // Navigation properties
    public AgendamentoExecucao? Execucao { get; set; }
    public AgendamentoLog? Log { get; set; }
}
