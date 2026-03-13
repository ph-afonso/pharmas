namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa um status de agendamento
/// </summary>
public class AgendamentoStatus
{
    public int CodAgendamentoStatus { get; set; }
    public string DsAgendamentoStatus { get; set; } = string.Empty;
    public string? DsDescricao { get; set; }
    public string? DsCorHex { get; set; }
    public bool FlTerminal { get; set; }
    public bool FlPermiteRetry { get; set; }
    public int NrOrdem { get; set; }
}
