using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Automation.Core;

/// <summary>
/// Interface principal para todos os robos de automacao
/// </summary>
public interface IRoboAutomation : IAsyncDisposable
{
    /// <summary>
    /// Tipo do robo (EPM, PROFARMA, RAIA)
    /// </summary>
    string RoboTipo { get; }

    /// <summary>
    /// Inicializa o robo com a configuracao especificada
    /// </summary>
    Task InitializeAsync(RoboConfiguracaoResponse config, CancellationToken ct = default);

    /// <summary>
    /// Executa o agendamento de uma solicitacao
    /// </summary>
    Task<RoboExecutionResult> ExecutarAgendamentoAsync(
        AgendamentoSolicitacaoResponse solicitacao,
        IExecutionLogger logger,
        CancellationToken ct = default);

    /// <summary>
    /// Captura um screenshot da tela atual
    /// </summary>
    Task<string> CaptureScreenshotAsync(string description, bool isError = false);
}

/// <summary>
/// Resultado da execucao do robo
/// </summary>
public class RoboExecutionResult
{
    public bool Sucesso { get; set; }
    public string? Protocolo { get; set; }
    public string? Voucher { get; set; }
    public DateTime? DataAgendamentoConfirmado { get; set; }
    public string? MensagemErro { get; set; }
    public string? TipoErro { get; set; }
    public string? StackTrace { get; set; }
    public bool PodeRetentar { get; set; } = true;
    public Dictionary<string, string> DadosAdicionais { get; set; } = new();

    public static RoboExecutionResult Success(string protocolo, string? voucher = null, DateTime? dataConfirmada = null)
    {
        return new RoboExecutionResult
        {
            Sucesso = true,
            Protocolo = protocolo,
            Voucher = voucher,
            DataAgendamentoConfirmado = dataConfirmada ?? DateTime.Now
        };
    }

    public static RoboExecutionResult Failure(string mensagem, string? tipoErro = null, bool podeRetentar = true)
    {
        return new RoboExecutionResult
        {
            Sucesso = false,
            MensagemErro = mensagem,
            TipoErro = tipoErro,
            PodeRetentar = podeRetentar
        };
    }

    public static RoboExecutionResult FromException(Exception ex, bool podeRetentar = true)
    {
        return new RoboExecutionResult
        {
            Sucesso = false,
            MensagemErro = ex.Message,
            TipoErro = ex.GetType().Name,
            StackTrace = ex.StackTrace,
            PodeRetentar = podeRetentar
        };
    }
}
