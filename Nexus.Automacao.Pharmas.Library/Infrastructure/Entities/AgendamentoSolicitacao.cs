namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa uma solicitacao de agendamento (fila)
/// </summary>
public class AgendamentoSolicitacao
{
    public long CodAgendamentoSolicitacao { get; set; }
    public int CodRoboTipo { get; set; }
    public int CodRoboConfiguracao { get; set; }
    public int CodAgendamentoStatus { get; set; }

    // Rastreamento da origem
    public string DsOrigem { get; set; } = string.Empty;
    public string? CodReferenciaExterna { get; set; }

    // Detalhes do agendamento
    public DateTime? DtAgendamentoSolicitado { get; set; }
    public string? DsCdDestino { get; set; }
    public string? DsDoca { get; set; }
    public string? DsVeiculo { get; set; }
    public int? NrPaletes { get; set; }
    public string? DsParametrosJson { get; set; }

    // Resposta do portal
    public string? DsProtocoloPortal { get; set; }
    public string? DsVoucher { get; set; }
    public DateTime? DtAgendamentoConfirmado { get; set; }

    // Metadados de processamento
    public int NrTentativaAtual { get; set; }
    public DateTime? DtProximaTentativa { get; set; }
    public string? DsUltimoErro { get; set; }

    // Integracao Newsitex
    public int? CodOcorrenciaNewsitex { get; set; }
    public bool FlOcorrenciaRegistrada { get; set; }

    // Timestamps
    public DateTime DtCriacao { get; set; }
    public DateTime? DtInicioProcessamento { get; set; }
    public DateTime? DtFimProcessamento { get; set; }
    public DateTime? DtAlteracao { get; set; }

    public bool FlExcluido { get; set; }
    public int? CodUsuarioCriacao { get; set; }

    // Computed (populated via subquery in paginated queries)
    public int TotalItems { get; set; }

    // Navigation properties
    public RoboTipo? RoboTipo { get; set; }
    public RoboConfiguracao? RoboConfiguracao { get; set; }
    public AgendamentoStatus? Status { get; set; }
    public ICollection<AgendamentoItem>? Items { get; set; }
    public ICollection<AgendamentoExecucao>? Execucoes { get; set; }
}
