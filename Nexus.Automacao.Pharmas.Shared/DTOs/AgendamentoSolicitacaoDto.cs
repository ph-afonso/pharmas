using System.ComponentModel.DataAnnotations;

namespace Nexus.Automacao.Pharmas.Shared.DTOs;

/// <summary>
/// DTO para criacao de solicitacao de agendamento
/// </summary>
public class CreateAgendamentoSolicitacaoRequest
{
    [Required]
    public int CodRoboTipo { get; set; }

    [Required]
    public int CodRoboConfiguracao { get; set; }

    public string DsOrigem { get; set; } = "API";

    public string? CodReferenciaExterna { get; set; }

    public DateTime? DtAgendamentoSolicitado { get; set; }

    public string? DsCdDestino { get; set; }

    public string? DsDoca { get; set; }

    public string? DsVeiculo { get; set; }

    public int? NrPaletes { get; set; }

    public string? DsParametrosJson { get; set; }

    public int? CodUsuarioCriacao { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreateAgendamentoItemRequest> Items { get; set; } = new();
}

/// <summary>
/// DTO para criacao de item de agendamento
/// </summary>
public class CreateAgendamentoItemRequest
{
    [StringLength(50)]
    public string? DsChaveNfe { get; set; }

    public string? DsDanfe { get; set; }

    public string? DsSerie { get; set; }

    public int? NrNumeroNfe { get; set; }

    public decimal? VlTotalNfe { get; set; }

    public DateTime? DtEmissaoNfe { get; set; }

    public int? NrVolumes { get; set; }

    public decimal? VlPesoBruto { get; set; }

    public string? DsNaturezaOperacao { get; set; }

    public string? DsFornecedor { get; set; }

    public string? DsPedido { get; set; }
}

/// <summary>
/// DTO de resposta para solicitacao de agendamento
/// </summary>
public class AgendamentoSolicitacaoResponse
{
    public long CodAgendamentoSolicitacao { get; set; }
    public int CodRoboTipo { get; set; }
    public string? DsRoboTipo { get; set; }
    public int CodRoboConfiguracao { get; set; }
    public string? DsFilialSigla { get; set; }
    public int CodAgendamentoStatus { get; set; }
    public string? DsAgendamentoStatus { get; set; }
    public string? DsCorStatus { get; set; }
    public string DsOrigem { get; set; } = string.Empty;
    public string? CodReferenciaExterna { get; set; }
    public DateTime? DtAgendamentoSolicitado { get; set; }
    public string? DsCdDestino { get; set; }
    public string? DsDoca { get; set; }
    public string? DsVeiculo { get; set; }
    public int? NrPaletes { get; set; }
    public string? DsProtocoloPortal { get; set; }
    public string? DsVoucher { get; set; }
    public DateTime? DtAgendamentoConfirmado { get; set; }
    public int NrTentativaAtual { get; set; }
    public DateTime? DtProximaTentativa { get; set; }
    public string? DsUltimoErro { get; set; }
    public DateTime DtCriacao { get; set; }
    public DateTime? DtInicioProcessamento { get; set; }
    public DateTime? DtFimProcessamento { get; set; }
    public int? CodUsuarioCriacao { get; set; }
    public string? DsUsuarioCriacao { get; set; }
    public int TotalItems { get; set; }
    public List<AgendamentoItemResponse>? Items { get; set; }
}

/// <summary>
/// DTO de resposta para item de agendamento
/// </summary>
public class AgendamentoItemResponse
{
    public long CodAgendamentoItem { get; set; }
    public string? DsChaveNfe { get; set; }
    public string? DsDanfe { get; set; }
    public string? DsSerie { get; set; }
    public int? NrNumeroNfe { get; set; }
    public decimal? VlTotalNfe { get; set; }
    public DateTime? DtEmissaoNfe { get; set; }
    public int? NrVolumes { get; set; }
    public decimal? VlPesoBruto { get; set; }
    public string? DsFornecedor { get; set; }
    public string? DsPedido { get; set; }
    public bool FlProcessado { get; set; }
    public string? DsResultado { get; set; }
}
