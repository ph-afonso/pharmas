namespace Nexus.Automacao.Pharmas.Worker.Configuration;

/// <summary>
/// Opcoes de politica de retry
/// </summary>
public class RetryPolicyOptions
{
    public const string SectionName = "RetryPolicy";

    /// <summary>
    /// Maximo de tentativas por solicitacao
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Delay inicial para exponential backoff (segundos)
    /// </summary>
    public int InitialDelaySeconds { get; set; } = 30;

    /// <summary>
    /// Delay maximo entre retries (segundos)
    /// </summary>
    public int MaxDelaySeconds { get; set; } = 3600;

    /// <summary>
    /// Multiplicador do backoff
    /// </summary>
    public double BackoffMultiplier { get; set; } = 2.0;
}
