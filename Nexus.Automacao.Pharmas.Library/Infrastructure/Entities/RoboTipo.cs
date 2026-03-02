namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa um tipo de robo
/// </summary>
public class RoboTipo
{
    public int CodRoboTipo { get; set; }
    public string DsRoboTipo { get; set; } = string.Empty;
    public string DsPortalUrl { get; set; } = string.Empty;
    public string DsPortalNome { get; set; } = string.Empty;
    public string NmClasseHandler { get; set; } = string.Empty;
    public bool FlAtivo { get; set; } = true;
    public bool FlExcluido { get; set; }
    public DateTime DtCriacao { get; set; }
    public DateTime? DtAlteracao { get; set; }
    public int? CodUsuarioCriacao { get; set; }
    public int? CodUsuarioAlteracao { get; set; }
}
