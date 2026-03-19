using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Playwright;

namespace Nexus.Automacao.Pharmas.Automation.Core;

/// <summary>
/// Gerenciador de screenshots para automacao
/// </summary>
public class ScreenshotManager
{
    private readonly ILogger<ScreenshotManager> _logger;
    private readonly ScreenshotOptions _options;

    public ScreenshotManager(ILogger<ScreenshotManager> logger, IOptions<ScreenshotOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    /// <summary>
    /// Captura screenshot da pagina
    /// </summary>
    public async Task<string> CaptureAsync(IPage page, string basePath, int sequencia, string descricao, bool isError = false)
    {
        try
        {
            var directory = Path.Combine(_options.BasePath, basePath);
            Directory.CreateDirectory(directory);

            var fileName = $"{sequencia:D3}_{SanitizeFileName(descricao)}{(isError ? "_ERRO" : "")}.png";
            var filePath = Path.Combine(directory, fileName);

            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = filePath,
                FullPage = _options.FullPage,
                Type = ScreenshotType.Png
            });

            _logger.LogDebug("Screenshot capturado: {FilePath}", filePath);
            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao capturar screenshot");
            return string.Empty;
        }
    }

    /// <summary>
    /// Gera o caminho base para screenshots de uma execucao
    /// </summary>
    public string GenerateExecutionPath(long codSolicitacao, long codExecucao, string roboTipo)
    {
        var date = DateTime.Now.ToString("yyyy-MM-dd");
        return Path.Combine(date, roboTipo, $"sol_{codSolicitacao}", $"exec_{codExecucao}");
    }

    /// <summary>
    /// Obtem o caminho completo para uma execucao
    /// </summary>
    public string GetFullPath(string relativePath)
    {
        return Path.Combine(_options.BasePath, relativePath);
    }

    /// <summary>
    /// Obtem o caminho do ultimo screenshot capturado para uma execucao
    /// </summary>
    public string? GetLastScreenshotFile(string basePath)
    {
        var directory = Path.Combine(_options.BasePath, basePath);
        if (!Directory.Exists(directory))
            return null;

        return Directory.GetFiles(directory, "*.png")
            .OrderByDescending(f => f)
            .FirstOrDefault();
    }

    private static string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
        return sanitized.Length > 50 ? sanitized[..50] : sanitized;
    }
}

/// <summary>
/// Opcoes de configuracao de screenshots
/// </summary>
public class ScreenshotOptions
{
    public string BasePath { get; set; } = "screenshots";
    public bool FullPage { get; set; } = true;
    public int MaxScreenshotsPerExecution { get; set; } = 100;
}
