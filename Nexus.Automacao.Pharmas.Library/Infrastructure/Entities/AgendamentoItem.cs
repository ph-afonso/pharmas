namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa um item/NFe de uma solicitacao
/// </summary>
public class AgendamentoItem
{
    public long CodAgendamentoItem { get; set; }
    public long CodAgendamentoSolicitacao { get; set; }

    // Dados da NFe
    public string DsChaveNfe { get; set; } = string.Empty;
    public string? DsDanfe { get; set; }
    public string? DsSerie { get; set; }
    public int? NrNumeroNfe { get; set; }
    public decimal? VlTotalNfe { get; set; }
    public DateTime? DtEmissaoNfe { get; set; }

    // Detalhes do item
    public int? NrVolumes { get; set; }
    public decimal? VlPesoBruto { get; set; }
    public string? DsNaturezaOperacao { get; set; }
    public string? DsFornecedor { get; set; }
    public string? DsPedido { get; set; }

    // Status do processamento
    public bool FlProcessado { get; set; }
    public string? DsResultado { get; set; }

    public bool FlExcluido { get; set; }
    public DateTime DtCriacao { get; set; }

    // Navigation property
    public AgendamentoSolicitacao? Solicitacao { get; set; }
}
