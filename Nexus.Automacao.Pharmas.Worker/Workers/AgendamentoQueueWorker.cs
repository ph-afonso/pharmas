using System.Diagnostics;
using Microsoft.Extensions.Options;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Common;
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

            var ocorrenciaRepository = scope.ServiceProvider.GetRequiredService<IOcorrenciaNewsitexRepository>();
            var itemRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoItemRepository>();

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

            // === PRE-PROCESSAMENTO: Verificar ocorrencias abertas (DPSP) ===
            if (roboTipo.DsRoboTipo == "DPSP")
            {
                var items = await itemRepository.GetBySolicitacaoIdAsync(solicitacao.CodAgendamentoSolicitacao);
                var preItems = items.ToList();
                _logger.LogInformation("Pre-processamento: {Count} items encontrados para solicitacao {Id}",
                    preItems.Count, solicitacao.CodAgendamentoSolicitacao);

                foreach (var item in preItems)
                {
                    if (string.IsNullOrEmpty(item.DsChaveNfe)) continue;

                    var ocorrenciaAberta = await ocorrenciaRepository.GetOcorrenciaAbertaAsync(item.DsChaveNfe);
                    if (ocorrenciaAberta == null) continue;

                    var tipo = ocorrenciaAberta.CodOcorrenciaTipo;

                    // Se tem ocorrencia diferente de 145, 140 ou 91 → Impedimento
                    if (tipo != 145 && tipo != 140 && tipo != 91)
                    {
                        _logger.LogWarning("Solicitacao {Id}: NF {Chave} tem ocorrencia aberta tipo {Tipo} - Impedimento",
                            solicitacao.CodAgendamentoSolicitacao, item.DsChaveNfe, tipo);
                        await solicitacaoRepository.UpdateStatusAsync(
                            solicitacao.CodAgendamentoSolicitacao, 9,
                            $"Ocorrencia aberta tipo {tipo} impede agendamento (NF: {item.DsChaveNfe})");
                        await solicitacaoRepository.SetProcessamentoFinalizadoAsync(solicitacao.CodAgendamentoSolicitacao);
                        return;
                    }

                    // Se tem ocorrencia 145 → Encerrar
                    if (tipo == 145)
                    {
                        var dadosCte = await ocorrenciaRepository.GetDadosConhecimentoAsync(item.DsChaveNfe);
                        if (dadosCte != null)
                        {
                            _logger.LogInformation("Solicitacao {Id}: Encerrando ocorrencia 145 para NF {Chave}",
                                solicitacao.CodAgendamentoSolicitacao, item.DsChaveNfe);
                            await ocorrenciaRepository.EncerrarOcorrenciaAsync(
                                dadosCte.CodConhecimentos,
                                solicitacao.CodUsuarioCriacao ?? 2,
                                configuracao.CodFilial,
                                145);
                        }
                    }
                }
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
                    DsSenhaPortal = configuracao.DsSenhaPortal,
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
                DateTimeHelper.BrasiliaAgora,
                sw.ElapsedMilliseconds,
                executionLogger.GetPaginasNavegadas());

            await execucaoRepository.UpdateMemoriaFimAsync(execucaoId, (int)memoryFim);

            // Atualizar solicitacao com resultado
            if (result.Sucesso)
            {
                await solicitacaoRepository.UpdateStatusAsync(solicitacao.CodAgendamentoSolicitacao, 4); // Sucesso
                await solicitacaoRepository.UpdateProtocoloAsync(
                    solicitacao.CodAgendamentoSolicitacao,
                    result.Protocolo ?? string.Empty,
                    result.Voucher,
                    result.DataAgendamentoConfirmado);

                _logger.LogInformation("Solicitacao {Id} processada com sucesso. Protocolo: {Protocolo}",
                    solicitacao.CodAgendamentoSolicitacao, result.Protocolo);

                // === POS-PROCESSAMENTO: Abrir ocorrencia 140 (DPSP) ===
                _logger.LogInformation("Iniciando pos-processamento para solicitacao {Id}, RoboTipo: {Tipo}",
                    solicitacao.CodAgendamentoSolicitacao, roboTipo.DsRoboTipo);

                if (roboTipo.DsRoboTipo == "DPSP")
                {
                    try
                    {
                        var items = await itemRepository.GetBySolicitacaoIdAsync(solicitacao.CodAgendamentoSolicitacao);
                        var itemsList = items.ToList();
                        _logger.LogInformation("Pos-processamento: {Count} items encontrados para solicitacao {Id}",
                            itemsList.Count, solicitacao.CodAgendamentoSolicitacao);

                        var conhecimentosProcessados = new HashSet<int>();

                        foreach (var item in itemsList)
                        {
                            _logger.LogInformation("Pos-processamento item {ItemId}: DsChaveNfe={Chave}",
                                item.CodAgendamentoItem, item.DsChaveNfe ?? "(null)");

                            if (string.IsNullOrEmpty(item.DsChaveNfe))
                            {
                                _logger.LogWarning("Item {ItemId} sem chave NFe, pulando", item.CodAgendamentoItem);
                                continue;
                            }

                            // Verificar se ja tem 140 aberta
                            _logger.LogInformation("Consultando ocorrencia aberta para NF {Chave}...", item.DsChaveNfe);
                            var ocorrenciaAberta = await ocorrenciaRepository.GetOcorrenciaAbertaAsync(item.DsChaveNfe);
                            _logger.LogInformation("Resultado ocorrencia aberta para NF {Chave}: {Resultado}",
                                item.DsChaveNfe, ocorrenciaAberta != null ? $"Tipo {ocorrenciaAberta.CodOcorrenciaTipo}" : "Nenhuma");

                            _logger.LogInformation("Consultando dados conhecimento para NF {Chave}...", item.DsChaveNfe);
                            var dadosCte = await ocorrenciaRepository.GetDadosConhecimentoAsync(item.DsChaveNfe);
                            if (dadosCte == null)
                            {
                                _logger.LogWarning("NF {Chave} - Conhecimento nao encontrado para abrir 140", item.DsChaveNfe);
                                continue;
                            }

                            _logger.LogInformation("Conhecimento encontrado: Cod={Cod}, IdentFilial={Filial}, Nr={Nr}",
                                dadosCte.CodConhecimentos, dadosCte.IdentFilial, dadosCte.NrImpressoConhecimentos);

                            // Evitar duplicar por conhecimento (varias NFs podem ser do mesmo CTE)
                            if (!conhecimentosProcessados.Add(dadosCte.CodConhecimentos))
                            {
                                _logger.LogInformation("Conhecimento {Cod} ja processado, pulando", dadosCte.CodConhecimentos);
                                continue;
                            }

                            // Abrir 140 apenas se ainda nao existe
                            if (ocorrenciaAberta == null || ocorrenciaAberta.CodOcorrenciaTipo != 140)
                            {
                                _logger.LogInformation("Abrindo ocorrencia 140 para conhecimento {Nr}...", dadosCte.NrImpressoConhecimentos);
                                await ocorrenciaRepository.AbrirOcorrencia140Async(
                                    dadosCte.IdentFilial,
                                    dadosCte.NrImpressoConhecimentos,
                                    solicitacao.CodUsuarioCriacao ?? 2,
                                    configuracao.CodFilial,
                                    "Abertura Automatica via Portal CSPAF");

                                _logger.LogInformation("Ocorrencia 140 aberta com sucesso para conhecimento {Nr} (NF: {Chave})",
                                    dadosCte.NrImpressoConhecimentos, item.DsChaveNfe);
                            }
                            else
                            {
                                _logger.LogInformation("NF {Chave} ja tem ocorrencia 140 aberta, vinculando screenshot a existente", item.DsChaveNfe);
                            }

                            // Vincular ultimo screenshot da execucao com a ocorrencia 140 via Tratativas
                            // (tanto para 140 recem-criada quanto para 140 ja existente)
                            try
                            {
                                var lastScreenshot = screenshotManager.GetLastScreenshotFile(screenshotPath);
                                if (!string.IsNullOrEmpty(lastScreenshot))
                                {
                                    var codOcorrencia = await ocorrenciaRepository.GetCodOcorrencia140AbertaAsync(
                                        dadosCte.NrImpressoConhecimentos, configuracao.CodFilial);

                                    if (codOcorrencia.HasValue)
                                    {
                                        var screenshotBytes = await File.ReadAllBytesAsync(lastScreenshot);
                                        var screenshotName = Path.GetFileName(lastScreenshot);

                                        await ocorrenciaRepository.VincularAnexoOcorrenciaAsync(
                                            codOcorrencia.Value, screenshotName, screenshotBytes);

                                        _logger.LogInformation(
                                            "Screenshot vinculado via tratativas a ocorrencia {CodOco} do conhecimento {Nr}",
                                            codOcorrencia.Value, dadosCte.NrImpressoConhecimentos);
                                    }
                                    else
                                    {
                                        _logger.LogWarning(
                                            "COD_OCORRENCIAS nao encontrado para vincular screenshot ao conhecimento {Nr}",
                                            dadosCte.NrImpressoConhecimentos);
                                    }
                                }
                                else
                                {
                                    _logger.LogWarning("Nenhum screenshot encontrado para vincular a ocorrencia 140 do conhecimento {Nr}",
                                        dadosCte.NrImpressoConhecimentos);
                                }
                            }
                            catch (Exception exScreenshot)
                            {
                                _logger.LogWarning(exScreenshot, "Falha ao vincular screenshot com ocorrencia 140 do conhecimento {Nr}",
                                    dadosCte.NrImpressoConhecimentos);
                            }
                        }

                        await solicitacaoRepository.UpdateOcorrenciaAsync(solicitacao.CodAgendamentoSolicitacao, 140);
                    }
                    catch (Exception exOcorrencia)
                    {
                        _logger.LogError(exOcorrencia, "Erro ao registrar ocorrencia 140 para solicitacao {Id}", solicitacao.CodAgendamentoSolicitacao);
                    }
                }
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
        return DateTimeHelper.BrasiliaAgora.AddSeconds(delay);
    }
}
