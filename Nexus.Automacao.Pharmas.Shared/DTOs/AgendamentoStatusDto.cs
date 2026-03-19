using System.ComponentModel.DataAnnotations;

namespace Nexus.Automacao.Pharmas.Shared.DTOs;

/// <summary>
/// DTO de resposta para status de agendamento
/// </summary>
public class AgendamentoStatusResponse
{
    public int CodAgendamentoStatus { get; set; }
    public string DsAgendamentoStatus { get; set; } = string.Empty;
    public string? DsDescricao { get; set; }
    public string? DsCorHex { get; set; }
    public bool FlTerminal { get; set; }
    public bool FlPermiteRetry { get; set; }
    public int NrOrdem { get; set; }
}

/// <summary>
/// DTO para criacao/atualizacao de status de agendamento
/// </summary>
public class CreateAgendamentoStatusRequest
{
    [Required]
    public int CodAgendamentoStatus { get; set; }

    [Required]
    [StringLength(50)]
    public string DsAgendamentoStatus { get; set; } = string.Empty;

    [StringLength(200)]
    public string? DsDescricao { get; set; }

    [StringLength(10)]
    public string? DsCorHex { get; set; }

    public bool FlTerminal { get; set; }

    public bool FlPermiteRetry { get; set; }

    public int NrOrdem { get; set; }
}
