using System.Globalization;
using Microsoft.Extensions.Options;
using Nexus.Automacao.Pharmas.Worker.Configuration;

namespace Nexus.Automacao.Pharmas.Worker.Workers;

/// <summary>
/// Worker que limpa periodicamente screenshots, downloads e logs antigos
/// </summary>
public class FileCleanupWorker : BackgroundService
{
    private readonly ILogger<FileCleanupWorker> _logger;
    private readonly FileCleanupOptions _options;

    public FileCleanupWorker(
        ILogger<FileCleanupWorker> logger,
        IOptions<FileCleanupOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogWarning("FileCleanupWorker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation(
            "FileCleanupWorker starting. BasePath: {BasePath}, MaxAgeInDays: {MaxAge}, IntervalHours: {Interval}",
            _options.BasePath,
            _options.MaxAgeInDays,
            _options.CleanupIntervalHours);

        // Aguardar 1 minuto antes da primeira execucao para nao competir com startup
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ExecuteCleanupAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro durante limpeza de arquivos");
            }

            await Task.Delay(TimeSpan.FromHours(_options.CleanupIntervalHours), stoppingToken);
        }

        _logger.LogInformation("FileCleanupWorker stopping.");
    }

    private async Task ExecuteCleanupAsync(CancellationToken cancellationToken)
    {
        var cutoffDate = DateTime.Now.AddDays(-_options.MaxAgeInDays);

        _logger.LogInformation("Iniciando limpeza de arquivos anteriores a {CutoffDate:yyyy-MM-dd}", cutoffDate);

        var screenshotsRemoved = await CleanupScreenshotsAsync(cutoffDate, cancellationToken);
        var logsRemoved = CleanupLogs(cutoffDate);

        _logger.LogInformation(
            "Limpeza concluida. Pastas de screenshots removidas: {Screenshots}, Arquivos de log removidos: {Logs}",
            screenshotsRemoved,
            logsRemoved);
    }

    /// <summary>
    /// Remove pastas de screenshots organizadas por data (yyyy-MM-dd)
    /// </summary>
    private Task<int> CleanupScreenshotsAsync(DateTime cutoffDate, CancellationToken cancellationToken)
    {
        var basePath = _options.BasePath;

        if (!Directory.Exists(basePath))
        {
            _logger.LogDebug("Diretorio de screenshots nao encontrado: {Path}", basePath);
            return Task.FromResult(0);
        }

        var removedCount = 0;
        var dateFolders = Directory.GetDirectories(basePath);

        foreach (var folder in dateFolders)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var folderName = Path.GetFileName(folder);

            // Pastas no formato yyyy-MM-dd
            if (!DateTime.TryParseExact(folderName, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var folderDate))
            {
                _logger.LogDebug("Ignorando pasta com formato invalido: {Folder}", folderName);
                continue;
            }

            if (folderDate >= cutoffDate)
                continue;

            try
            {
                var fileCount = Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Length;
                Directory.Delete(folder, recursive: true);
                removedCount++;

                _logger.LogInformation(
                    "Pasta removida: {Folder} ({FileCount} arquivos, data: {Date:yyyy-MM-dd})",
                    folderName, fileCount, folderDate);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao remover pasta: {Folder}", folder);
            }
        }

        return Task.FromResult(removedCount);
    }

    /// <summary>
    /// Remove arquivos de log do Serilog mais antigos que o limite
    /// </summary>
    private int CleanupLogs(DateTime cutoffDate)
    {
        // Serilog gera arquivos como: rpa-worker-20260316.txt
        var logsPath = Path.Combine(AppContext.BaseDirectory, "logs");

        if (!Directory.Exists(logsPath))
        {
            _logger.LogDebug("Diretorio de logs nao encontrado: {Path}", logsPath);
            return 0;
        }

        var removedCount = 0;
        var logFiles = Directory.GetFiles(logsPath, "rpa-worker-*.txt");

        foreach (var logFile in logFiles)
        {
            var fileInfo = new FileInfo(logFile);
            if (fileInfo.LastWriteTime >= cutoffDate)
                continue;

            try
            {
                fileInfo.Delete();
                removedCount++;
                _logger.LogInformation("Log removido: {File} (ultima escrita: {Date:yyyy-MM-dd})",
                    fileInfo.Name, fileInfo.LastWriteTime);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao remover log: {File}", logFile);
            }
        }

        return removedCount;
    }
}
