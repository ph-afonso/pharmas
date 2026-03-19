using System.ComponentModel.DataAnnotations;

namespace Nexus.Automacao.Pharmas.Shared.DTOs;

/// <summary>
/// DTO para criacao de configuracao de robo
/// </summary>
public class CreateRoboConfiguracaoRequest
{
    [Required]
    public int CodRoboTipo { get; set; }

    [Required]
    public int CodFilial { get; set; }

    [Required]
    [StringLength(10)]
    public string DsFilialSigla { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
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
}

/// <summary>
/// DTO de resposta para configuracao de robo
/// </summary>
public class RoboConfiguracaoResponse
{
    public int CodRoboConfiguracao { get; set; }
    public int CodRoboTipo { get; set; }
    public string? DsRoboTipo { get; set; }
    public int CodFilial { get; set; }
    public string DsFilialSigla { get; set; } = string.Empty;
    public string DsFilialNome { get; set; } = string.Empty;
    public string? DsCnpjFilial { get; set; }
    public string? DsUsuarioPortal { get; set; }
    public string? DsSenhaPortal { get; set; }
    public string? DsChaveVault { get; set; }
    public string? DsCdPadrao { get; set; }
    public string? DsParametrosJson { get; set; }
    public int VlTimeoutSegundos { get; set; }
    public int VlTentativasMax { get; set; }
    public string? DsEmailNotificacao { get; set; }
    public string? DsEmailCc { get; set; }
    public bool FlSempreRascunho { get; set; }
    public bool FlSalvaComErros { get; set; }
    public bool FlAtivo { get; set; }
    public DateTime DtCriacao { get; set; }
    public DateTime? DtAlteracao { get; set; }
}

/// <summary>
/// DTO de resposta para tipo de robo
/// </summary>
public class RoboTipoResponse
{
    public int CodRoboTipo { get; set; }
    public string DsRoboTipo { get; set; } = string.Empty;
    public string DsPortalUrl { get; set; } = string.Empty;
    public string DsPortalNome { get; set; } = string.Empty;
    public string NmClasseHandler { get; set; } = string.Empty;
    public bool FlAtivo { get; set; }
}

/// <summary>
/// DTO para criacao/atualizacao de tipo de robo
/// </summary>
public class CreateRoboTipoRequest
{
    [Required]
    [StringLength(100)]
    public string DsRoboTipo { get; set; } = string.Empty;

    public string? DsPortalUrl { get; set; }

    public string? DsPortalNome { get; set; }

    public string? NmClasseHandler { get; set; }

    public bool FlAtivo { get; set; } = true;
}
