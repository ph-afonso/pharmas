using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Automation.Core;

/// <summary>
/// Classe base abstrata para todos os robos de automacao
/// </summary>
public abstract class RoboBase : IRoboAutomation
{
    protected readonly ILogger _logger;
    protected readonly ScreenshotManager _screenshotManager;

    protected IPlaywright? _playwright;
    protected IBrowser? _browser;
    protected IPage? _page;
    protected RoboConfiguracaoResponse? _config;
    protected IExecutionLogger? _executionLogger;

    protected int _screenshotCount;
    protected string _screenshotBasePath = string.Empty;

    public abstract string RoboTipo { get; }

    protected RoboBase(ILogger logger, ScreenshotManager screenshotManager)
    {
        _logger = logger;
        _screenshotManager = screenshotManager;
    }

    public virtual async Task InitializeAsync(RoboConfiguracaoResponse config, CancellationToken ct = default)
    {
        _config = config;
        _logger.LogInformation("Inicializando robo {RoboTipo} para filial {Filial}", RoboTipo, config.DsFilialSigla);

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
            Args = new[] { "--no-sandbox", "--disable-dev-shm-usage" }
        });

        _page = await _browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
        });

        // Configurar timeout padrao
        _page.SetDefaultTimeout(config.VlTimeoutSegundos * 1000);

        _logger.LogInformation("Browser Playwright inicializado com sucesso");
    }

    public abstract Task<RoboExecutionResult> ExecutarAgendamentoAsync(
        AgendamentoSolicitacaoResponse solicitacao,
        IExecutionLogger logger,
        CancellationToken ct = default);

    public virtual async Task<string> CaptureScreenshotAsync(string description, bool isError = false)
    {
        if (_page == null) return string.Empty;

        try
        {
            _screenshotCount++;
            var fullPath = await _screenshotManager.CaptureAsync(_page, _screenshotBasePath, _screenshotCount, description, isError);

            // Registrar screenshot no log com caminho relativo (para o endpoint /v1/screenshots servir)
            if (!string.IsNullOrEmpty(fullPath) && _executionLogger != null)
            {
                var relativePath = string.IsNullOrEmpty(_screenshotBasePath)
                    ? Path.GetFileName(fullPath)
                    : _screenshotBasePath + "/" + Path.GetFileName(fullPath);

                await _executionLogger.LogStepAsync(
                    isError ? LogEtapa.Erro : LogEtapa.Navegacao,
                    "Screenshot",
                    description,
                    screenshotPath: relativePath);
            }

            return fullPath;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao capturar screenshot: {Description}", description);
            return string.Empty;
        }
    }

    /// <summary>
    /// Executa login no portal
    /// </summary>
    protected virtual async Task<bool> ExecutarLoginAsync(string url, string usuario, string senha, CancellationToken ct)
    {
        if (_page == null || _executionLogger == null) return false;

        var sw = Stopwatch.StartNew();

        await _executionLogger.LogInfoAsync(LogEtapa.Login, "Navegando", $"Acessando {url}");
        await _page.GotoAsync(url);
        _executionLogger.IncrementPaginasNavegadas();

        // Metodo abstrato que cada robo implementa
        var loginSuccess = await PreencherCredenciaisAsync(usuario, senha, ct);
        sw.Stop();

        if (loginSuccess)
        {
            await _executionLogger.LogInfoAsync(LogEtapa.Login, "Sucesso", $"Login realizado em {sw.ElapsedMilliseconds}ms");
        }
        else
        {
            var screenshot = await CaptureScreenshotAsync("login_falha", true);
            await _executionLogger.LogErrorAsync(LogEtapa.Login, "Falha", "Falha no login", "LoginException", screenshot);
        }

        return loginSuccess;
    }

    /// <summary>
    /// Preenche credenciais - cada robo implementa sua propria logica
    /// </summary>
    protected abstract Task<bool> PreencherCredenciaisAsync(string usuario, string senha, CancellationToken ct);

    /// <summary>
    /// Aguarda elemento com retry
    /// </summary>
    protected async Task<ILocator?> WaitForSelectorAsync(string selector, int timeoutMs = 30000)
    {
        if (_page == null) return null;

        try
        {
            var locator = _page.Locator(selector);
            await locator.WaitForAsync(new LocatorWaitForOptions { Timeout = timeoutMs });
            return locator;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Preenche um campo de texto
    /// </summary>
    protected async Task FillAsync(string selector, string value, string? descricao = null)
    {
        if (_page == null || _executionLogger == null) return;

        var sw = Stopwatch.StartNew();
        await _page.FillAsync(selector, value);
        sw.Stop();

        await _executionLogger.LogStepAsync(
            LogEtapa.Preenchimento,
            descricao ?? "Preenchendo campo",
            null,
            null,
            null,
            selector,
            value.Length > 50 ? value[..50] + "..." : value,
            (int)sw.ElapsedMilliseconds);
    }

    /// <summary>
    /// Clica em um elemento
    /// </summary>
    protected async Task ClickAsync(string selector, string? descricao = null)
    {
        if (_page == null || _executionLogger == null) return;

        var sw = Stopwatch.StartNew();
        await _page.ClickAsync(selector);
        sw.Stop();

        await _executionLogger.LogStepAsync(
            LogEtapa.Navegacao,
            descricao ?? "Clicando elemento",
            null,
            null,
            null,
            selector,
            null,
            (int)sw.ElapsedMilliseconds);
    }

    /// <summary>
    /// Seleciona opcao em dropdown
    /// </summary>
    protected async Task SelectOptionAsync(string selector, string value, string? descricao = null)
    {
        if (_page == null || _executionLogger == null) return;

        var sw = Stopwatch.StartNew();
        await _page.SelectOptionAsync(selector, value);
        sw.Stop();

        await _executionLogger.LogStepAsync(
            LogEtapa.Preenchimento,
            descricao ?? "Selecionando opcao",
            null,
            null,
            null,
            selector,
            value,
            (int)sw.ElapsedMilliseconds);
    }

    public virtual async ValueTask DisposeAsync()
    {
        if (_page != null)
        {
            await _page.CloseAsync();
            _page = null;
        }

        if (_browser != null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;

        _logger.LogInformation("Recursos do robo {RoboTipo} liberados", RoboTipo);
    }
}
