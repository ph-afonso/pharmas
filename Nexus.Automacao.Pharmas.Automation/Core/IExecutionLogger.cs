namespace Nexus.Automacao.Pharmas.Automation.Core;

/// <summary>
/// Interface para logging detalhado de execucao do robo
/// </summary>
public interface IExecutionLogger
{
    /// <summary>
    /// ID da execucao atual
    /// </summary>
    long CodAgendamentoExecucao { get; }

    /// <summary>
    /// Loga um passo da execucao
    /// </summary>
    Task LogStepAsync(
        string etapa,
        string acao,
        string? mensagem = null,
        string? dadosEntradaJson = null,
        string? dadosSaidaJson = null,
        string? elementoSeletor = null,
        string? elementoValor = null,
        int? duracaoMs = null,
        string? screenshotPath = null);

    /// <summary>
    /// Loga um passo de debug
    /// </summary>
    Task LogDebugAsync(string etapa, string acao, string? mensagem = null);

    /// <summary>
    /// Loga uma informacao
    /// </summary>
    Task LogInfoAsync(string etapa, string acao, string? mensagem = null);

    /// <summary>
    /// Loga um aviso
    /// </summary>
    Task LogWarningAsync(string etapa, string acao, string? mensagem = null);

    /// <summary>
    /// Loga um erro
    /// </summary>
    Task LogErrorAsync(
        string etapa,
        string acao,
        Exception ex,
        string? screenshotPath = null);

    /// <summary>
    /// Loga um erro com mensagem customizada
    /// </summary>
    Task LogErrorAsync(
        string etapa,
        string acao,
        string mensagemErro,
        string? tipoErro = null,
        string? screenshotPath = null);

    /// <summary>
    /// Incrementa o contador de paginas navegadas
    /// </summary>
    void IncrementPaginasNavegadas();

    /// <summary>
    /// Obtem o total de paginas navegadas
    /// </summary>
    int GetPaginasNavegadas();
}

/// <summary>
/// Constantes para niveis de log
/// </summary>
public static class LogNivel
{
    public const string Debug = "DEBUG";
    public const string Info = "INFO";
    public const string Warning = "WARNING";
    public const string Error = "ERROR";
}

/// <summary>
/// Constantes para etapas comuns
/// </summary>
public static class LogEtapa
{
    public const string Inicializacao = "INICIALIZACAO";
    public const string Login = "LOGIN";
    public const string Navegacao = "NAVEGACAO";
    public const string Preenchimento = "PREENCHIMENTO";
    public const string Validacao = "VALIDACAO";
    public const string Submissao = "SUBMISSAO";
    public const string Confirmacao = "CONFIRMACAO";
    public const string Finalizacao = "FINALIZACAO";
    public const string Erro = "ERRO";
}
