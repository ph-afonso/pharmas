using System.Diagnostics;
using Microsoft.Extensions.Options;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Worker.Configuration;

namespace Nexus.Automacao.Pharmas.Worker.Workers;

/// <summary>
/// Worker que processa a fila de agendamentos
/// </summary>
public class AgendamentoQueueWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AgendamentoQueueWorker> _logger;
    private readonly WorkerOptions _workerOptions;
    private readonly RetryPolicyOptions _retryOptions;
    private readonly SemaphoreSlim _semaphore;

    public AgendamentoQueueWorker(
        IServiceProvider serviceProvider,
        ILogger<AgendamentoQueueWorker> logger,
        IOptions<WorkerOptions> workerOptions,
        IOptions<RetryPolicyOptions> retryOptions)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _workerOptions = workerOptions.Value;
        _retryOptions = retryOptions.Value;
        _semaphore = new SemaphoreSlim(_workerOptions.MaxConcurrentExecutions);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_workerOptions.Enabled)
        {
            _logger.LogWarning("Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation(
            "AgendamentoQueueWorker starting. WorkerId: {WorkerId}, PollInterval: {Interval}ms, MaxConcurrent: {MaxConcurrent}",
            _workerOptions.WorkerId,
            _workerOptions.PollIntervalMs,
            _workerOptions.MaxConcurrentExecutions);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessQueueAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in queue processing loop");
            }

            await Task.Delay(_workerOptions.PollIntervalMs, stoppingToken);
        }

        _logger.LogInformation("AgendamentoQueueWorker stopping.");
    }

    private async Task ProcessQueueAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var solicitacaoRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoSolicitacaoRepository>();

        var pendingItems = await solicitacaoRepository.GetFilaPendenteAsync(_workerOptions.MaxConcurrentExecutions);
        var pendingList = pendingItems.ToList();

        if (!pendingList.Any())
        {
            _logger.LogDebug("No pending items in queue");
            return;
        }

        _logger.LogInformation("Found {Count} pending items in queue", pendingList.Count);

        var tasks = pendingList.Select(item => ProcessItemAsync(item, cancellationToken));
        await Task.WhenAll(tasks);
    }

    private async Task ProcessItemAsync(AgendamentoSolicitacao solicitacao, CancellationToken cancellationToken)
    {
        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            _logger.LogInformation("Processing solicitacao {Id}", solicitacao.CodAgendamentoSolicitacao);

            using var scope = _serviceProvider.CreateScope();
            var solicitacaoRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoSolicitacaoRepository>();
            var execucaoRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoExecucaoRepository>();
            var logRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoLogRepository>();
            var configuracaoRepository = scope.ServiceProvider.GetRequiredService<IRoboConfiguracaoRepository>();
            var roboTipoRepository = scope.ServiceProvider.GetRequiredService<IRoboTipoRepository>();
            var solicitacaoService = scope.ServiceProvider.GetRequiredService<IAgendamentoSolicitacaoService>();
            var roboFactory = scope.ServiceProvider.GetRequiredService<RoboFactory>();
            var screenshotManager = scope.ServiceProvider.GetRequiredService<ScreenshotManager>();

            // Marcar como em processamento
            await solicitacaoRepository.SetProcessamentoIniciadoAsync(solicitacao.CodAgendamentoSolicitacao);
            await solicitacaoRepository.IncrementTentativaAsync(solicitacao.CodAgendamentoSolicitacao);

            // Obter configuracao e tipo do robo
            var configuracao = await configuracaoRepository.GetByIdAsync(solicitacao.CodRoboConfiguracao);
            var roboTipo = await roboTipoRepository.GetByIdAsync(solicitacao.CodRoboTipo);

            if (configuracao == null || roboTipo == null)
            {
                _logger.LogError("Configuracao ou tipo de robo nao encontrado para solicitacao {Id}", solicitacao.CodAgendamentoSolicitacao);
                await solicitacaoRepository.UpdateStatusAsync(solicitacao.CodAgendamentoSolicitacao, 4, "Configuracao ou tipo de robo nao encontrado");
                return;
            }

            // Criar registro de execucao
            var memoryInfo = GC.GetTotalMemory(false) / (1024 * 1024);
            var execucao = new AgendamentoExecucao
            {
                CodAgendamentoSolicitacao = solicitacao.CodAgendamentoSolicitacao,
                NrTentativa = solicitacao.NrTentativaAtual + 1,
                DsWorkerId = _workerOptions.WorkerId,
                DsMaquina = Environment.MachineName,
                DsCorrelationId = Guid.NewGuid().ToString(),
                VlMemoriaMbInicio = (int)memoryInfo
            };

            var execucaoId = await execucaoRepository.InsertAsync(execucao);

            // Setup do logger de execucao
            var executionLoggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var executionLogger = new ExecutionLogger(
                execucaoId,
                logRepository,
                executionLoggerFactory.CreateLogger<ExecutionLogger>());

            // Configurar path de screenshots
            var screenshotPath = screenshotManager.GenerateExecutionPath(
                solicitacao.CodAgendamentoSolicitacao,
                execucaoId,
                roboTipo.DsRoboTipo);

            var sw = Stopwatch.StartNew();
            RoboExecutionResult result;

            try
            {
                // Verificar se o robo esta registrado
                if (!roboFactory.IsRegistered(roboTipo.DsRoboTipo))
                {
                    throw new InvalidOperationException($"Robo nao registrado: {roboTipo.DsRoboTipo}");
                }

                // Obter detalhes da solicitacao com items
                var solicitacaoDetalhes = await solicitacaoService.GetByIdWithDetailsAsync(solicitacao.CodAgendamentoSolicitacao);
                if (solicitacaoDetalhes == null)
                {
                    throw new InvalidOperationException("Solicitacao nao encontrada");
                }

                // Criar e executar o robo
                await using var robo = roboFactory.CreateRobo(roboTipo.DsRoboTipo);

                // Converter configuracao para DTO
                var configDto = new Nexus.Automacao.Pharmas.Shared.DTOs.RoboConfiguracaoResponse
                {
                    CodRoboConfiguracao = configuracao.CodRoboConfiguracao,
                    CodRoboTipo = configuracao.CodRoboTipo,
                    CodFilial = configuracao.CodFilial,
                    DsFilialSigla = configuracao.DsFilialSigla,
                    DsFilialNome = configuracao.DsFilialNome,
                    DsUsuarioPortal = configuracao.DsUsuarioPortal,
                    DsCdPadrao = configuracao.DsCdPadrao,
                    VlTimeoutSegundos = configuracao.VlTimeoutSegundos,
                    VlTentativasMax = configuracao.VlTentativasMax
                };

                await robo.InitializeAsync(configDto, cancellationToken);
                result = await robo.ExecutarAgendamentoAsync(solicitacaoDetalhes, executionLogger, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar robo para solicitacao {Id}", solicitacao.CodAgendamentoSolicitacao);
                result = RoboExecutionResult.FromException(ex);
            }

            sw.Stop();

            // Atualizar execucao
            await execucaoRepository.UpdateResultadoAsync(
                execucaoId,
                result.Sucesso,
                result.Sucesso ? "Sucesso" : null,
                result.MensagemErro,
                result.StackTrace,
                result.TipoErro);

            var memoryFim = GC.GetTotalMemory(false) / (1024 * 1024);
            await execucaoRepository.UpdateFinalizacaoAsync(
                execucaoId,
                DateTime.Now,
                sw.ElapsedMilliseconds,
                executionLogger.GetPaginasNavegadas());

            await execucaoRepository.UpdateMemoriaFimAsync(execucaoId, (int)memoryFim);

            // Atualizar solicitacao com resultado
            if (result.Sucesso)
            {
                await solicitacaoRepository.UpdateStatusAsync(solicitacao.CodAgendamentoSolicitacao, 3); // Sucesso
                await solicitacaoRepository.UpdateProtocoloAsync(
                    solicitacao.CodAgendamentoSolicitacao,
                    result.Protocolo ?? string.Empty,
                    result.Voucher,
                    result.DataAgendamentoConfirmado);

                _logger.LogInformation("Solicitacao {Id} processada com sucesso. Protocolo: {Protocolo}",
                    solicitacao.CodAgendamentoSolicitacao, result.Protocolo);
            }
            else
            {
                // Verificar se deve retentar
                if (result.PodeRetentar && solicitacao.NrTentativaAtual < configuracao.VlTentativasMax)
                {
                    var proximaTentativa = CalcularProximaTentativa(solicitacao.NrTentativaAtual);
                    await solicitacaoRepository.UpdateStatusAsync(
                        solicitacao.CodAgendamentoSolicitacao,
                        1, // Pendente novamente
                        result.MensagemErro,
                        proximaTentativa);

                    _logger.LogWarning("Solicitacao {Id} falhou, tentativa {Tentativa}/{Max}. Proxima tentativa: {Proxima}",
                        solicitacao.CodAgendamentoSolicitacao,
                        solicitacao.NrTentativaAtual + 1,
                        configuracao.VlTentativasMax,
                        proximaTentativa);
                }
                else
                {
                    await solicitacaoRepository.UpdateStatusAsync(
                        solicitacao.CodAgendamentoSolicitacao,
                        4, // Erro
                        result.MensagemErro);

                    _logger.LogError("Solicitacao {Id} falhou definitivamente: {Erro}",
                        solicitacao.CodAgendamentoSolicitacao, result.MensagemErro);
                }
            }

            await solicitacaoRepository.SetProcessamentoFinalizadoAsync(solicitacao.CodAgendamentoSolicitacao);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private DateTime CalcularProximaTentativa(int tentativaAtual)
    {
        var delay = _retryOptions.InitialDelaySeconds * Math.Pow(_retryOptions.BackoffMultiplier, tentativaAtual);
        delay = Math.Min(delay, _retryOptions.MaxDelaySeconds);
        return DateTime.Now.AddSeconds(delay);
    }
}
