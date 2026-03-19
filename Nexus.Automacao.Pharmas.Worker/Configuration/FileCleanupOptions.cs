namespace Nexus.Automacao.Pharmas.Worker.Configuration;

/// <summary>
/// Opcoes de configuracao para limpeza automatica de arquivos
/// </summary>
public class FileCleanupOptions
{
    public const string SectionName = "Screenshots";

    /// <summary>
    /// Diretorio base onde screenshots e downloads sao armazenados
    /// </summary>
    public string BasePath { get; set; } = "C:\\RPA\\Screenshots";

    /// <summary>
    /// Idade maxima dos arquivos em dias. Pastas mais antigas serao removidas.
    /// </summary>
    public int MaxAgeInDays { get; set; } = 30;

    /// <summary>
    /// Intervalo entre execucoes da limpeza em horas
    /// </summary>
    public int CleanupIntervalHours { get; set; } = 24;

    /// <summary>
    /// Habilita/desabilita a limpeza automatica
    /// </summary>
    public bool Enabled { get; set; } = true;
}
