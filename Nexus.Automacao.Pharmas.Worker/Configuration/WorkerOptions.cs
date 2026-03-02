namespace Nexus.Automacao.Pharmas.Worker.Configuration;

/// <summary>
/// Opcoes de configuracao do Worker
/// </summary>
public class WorkerOptions
{
    public const string SectionName = "Worker";

    /// <summary>
    /// Intervalo entre polls da fila (milissegundos)
    /// </summary>
    public int PollIntervalMs { get; set; } = 5000;

    /// <summary>
    /// Maximo de execucoes concorrentes
    /// </summary>
    public int MaxConcurrentExecutions { get; set; } = 3;

    /// <summary>
    /// Identificador da instancia do Worker
    /// </summary>
    public string WorkerId { get; set; } = Environment.MachineName;

    /// <summary>
    /// Tipos de robo que este worker processa (vazio = todos)
    /// </summary>
    public string[] RoboTiposHabilitados { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Habilita/desabilita processamento
    /// </summary>
    public bool Enabled { get; set; } = true;
}
