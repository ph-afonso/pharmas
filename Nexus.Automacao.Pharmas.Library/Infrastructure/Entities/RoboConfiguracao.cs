namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

/// <summary>
/// Entidade que representa a configuracao de um robo por filial
/// </summary>
public class RoboConfiguracao
{
    public int CodRoboConfiguracao { get; set; }
    public int CodRoboTipo { get; set; }
    public int CodFilial { get; set; }
    public string DsFilialSigla { get; set; } = string.Empty;
    public string DsFilialNome { get; set; } = string.Empty;
    public string? DsCnpjFilial { get; set; }
    public string? DsUsuarioPortal { get; set; }
    public string? DsSenhaPortal { get; set; }
    public string? DsChaveVault { get; set; }
    public string? DsCdPadrao { get; set; }
    public string? DsParametrosJson { get; set; }
    public int VlTimeoutSegundos { get; set; } = 300;
    public int VlTentativasMax { get; set; } = 3;
    public string? DsEmailNotificacao { get; set; }
    public string? DsEmailCc { get; set; }
    public bool FlSempreRascunho { get; set; }
    public bool FlSalvaComErros { get; set; }
    public bool FlAtivo { get; set; } = true;
    public bool FlExcluido { get; set; }
    public DateTime DtCriacao { get; set; }
    public DateTime? DtAlteracao { get; set; }
    public int? CodUsuarioCriacao { get; set; }
    public int? CodUsuarioAlteracao { get; set; }

    // Navigation property
    public RoboTipo? RoboTipo { get; set; }
}
