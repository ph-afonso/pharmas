namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa um status de agendamento
/// </summary>
public class AgendamentoStatus
{
    public int CodAgendamentoStatus { get; set; }
    public string DsAgendamentoStatus { get; set; } = string.Empty;
    public string? DsCor { get; set; }
    public bool FlFinal { get; set; }
}
