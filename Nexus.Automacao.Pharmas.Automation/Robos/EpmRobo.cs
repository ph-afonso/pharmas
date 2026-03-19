using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Automation.Robos;

/// <summary>
/// Robo para agendamento no portal EPM (Pague Menos)
/// Portal: https://agendamentofornecedor.pmenos.com.br
/// </summary>
public class EpmRobo : RoboBase
{
    private const string PortalUrl = "https://agendamentofornecedor.pmenos.com.br/agendamento-fornecedor";

    #region Selectors
    // Login
    private const string SelectorUsuario = "#username";
    private const string SelectorSenha = "#password";
    private const string SelectorBtnLogin = "#root > div > div > div > form > div:nth-child(3) button";

    // Processo 0: Excluir DANFEs existentes
    private const string SelectorBtnExcluir = "table tbody tr td:nth-child(5) button";
    private const string SelectorBtnConfirmarExclusao = "button:has-text('Sim')";

    // Processo 1: Selecionar CD
    private const string SelectorSelectCd = ".ant-select:has(span:text('Selecione o centro de distribuição'))";
    private const string SelectorBtnProximoCd = "main button:has-text('Próximo')";

    // Processo 2: Informar DANFEs
    private const string SelectorInputChaveNfe = "input[placeholder*='chave']";
    private const string SelectorBtnPesquisarChave = "button:near(input[placeholder*='chave'])";
    private const string SelectorSelectFornecedor = ".ant-select-selector";
    private const string SelectorInputQtdVolumes = "input[placeholder*='volumes']";
    private const string SelectorBtnInformarNota = "button:has-text('Informar nota')";
    private const string SelectorSpanImportada = "span:has-text('Importada')";
    private const string SelectorTagErro = ".ant-tag-error";

    // Processo 3: Selecionar notas para agendamento
    private const string SelectorCheckboxTodas = "input[aria-label='Select all']";
    private const string SelectorBtnProximoSelecionar = "main button:has-text('Próximo')";

    // Processo 4: Agendar entrega
    private const string SelectorSelectDoca = ".ant-select:has(input[role='combobox'])";
    private const string SelectorOpcoesDocas = ".ant-select-item-option-content";
    private const string SelectorBtnProximoAgendar = "main button:has-text('Próximo')";

    // Processo 5: Confirmar agendamento
    private const string SelectorBtnConfirmar = "button:has-text('Confirmar')";
    private const string SelectorDataAgendada = "main > div:nth-child(2) > div:nth-child(2) > div:nth-child(2)";
    private const string SelectorHoraAgendada = "main > div:nth-child(2) > div:nth-child(3) > div:nth-child(2)";
    #endregion

    public override string RoboTipo => "EPM";

    public EpmRobo(ILogger<EpmRobo> logger, ScreenshotManager screenshotManager)
        : base(logger, screenshotManager)
    {
    }

    protected override async Task<bool> PreencherCredenciaisAsync(string usuario, string senha, CancellationToken ct)
    {
        if (_page == null) return false;

        try
        {
            await _page.WaitForSelectorAsync(SelectorUsuario, new PageWaitForSelectorOptions { Timeout = 30000 });

            await _page.FillAsync(SelectorUsuario, usuario);
            await _page.FillAsync(SelectorSenha, senha);
            await _page.ClickAsync(SelectorBtnLogin);

            // Aguardar redirecionamento ou elemento de sucesso
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Task.Delay(2000, ct);

            // Verificar se login foi bem-sucedido (verificar se saiu da página de login)
            var currentUrl = _page.Url;
            return !currentUrl.Contains("login") && !currentUrl.Contains("signin");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao preencher credenciais EPM");
            return false;
        }
    }

    public override async Task<RoboExecutionResult> ExecutarAgendamentoAsync(
        AgendamentoSolicitacaoResponse solicitacao,
        IExecutionLogger logger,
        CancellationToken ct = default)
    {
        _executionLogger = logger;
        _screenshotBasePath = _screenshotManager.GenerateExecutionPath(
            solicitacao.CodAgendamentoSolicitacao,
            logger.CodAgendamentoExecucao,
            RoboTipo);

        var sw = Stopwatch.StartNew();

        try
        {
            // Validar dados necessários
            if (_config == null)
                return RoboExecutionResult.Failure("Configuração não inicializada", "ConfigurationException", false);

            if (solicitacao.Items == null || !solicitacao.Items.Any())
                return RoboExecutionResult.Failure("Nenhum item na solicitação", "ValidationException", false);

            // Etapa 1: Login
            await logger.LogInfoAsync(LogEtapa.Login, "Iniciando", $"Acessando {PortalUrl}");
            var loginSuccess = await ExecutarLoginAsync(PortalUrl, _config.DsUsuarioPortal!, _config.DsSenhaPortal!, ct);

            if (!loginSuccess)
            {
                var screenshot = await CaptureScreenshotAsync("login_falha", true);
                return RoboExecutionResult.Failure("Falha no login", "LoginException", true);
            }

            await CaptureScreenshotAsync("01_login_sucesso");

            // Etapa 2: Excluir DANFEs existentes (limpeza)
            await logger.LogInfoAsync(LogEtapa.Navegacao, "Limpeza", "Excluindo DANFEs existentes");
            await ExcluirDanfesExistentesAsync(solicitacao.DsCdDestino ?? _config.DsSenhaPortal!, ct);
            await CaptureScreenshotAsync("02_limpeza_concluida");

            // Etapa 3: Selecionar CD
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Selecionar CD", $"CD: {solicitacao.DsCdDestino ?? _config.DsCdPadrao}");
            await SelecionarCdAsync(solicitacao.DsCdDestino ?? _config.DsSenhaPortal!, ct);
            await CaptureScreenshotAsync("03_cd_selecionado");

            // Etapa 4: Informar DANFEs
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Informar DANFEs", $"Total: {solicitacao.Items.Count} notas");
            var informarResult = await InformarDanfesAsync(solicitacao.Items, logger, ct);

            if (!informarResult.sucesso)
            {
                var screenshot = await CaptureScreenshotAsync("04_informar_danfes_erro", true);
                return RoboExecutionResult.Failure(informarResult.mensagem, "DanfeException", true);
            }
            await CaptureScreenshotAsync("04_danfes_informadas");

            // Etapa 5: Selecionar notas para agendamento
            await logger.LogInfoAsync(LogEtapa.Navegacao, "Selecionar notas", "Marcando todas as notas");
            await SelecionarNotasParaAgendamentoAsync(ct);
            await CaptureScreenshotAsync("05_notas_selecionadas");

            // Etapa 6: Agendar entrega
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Agendar entrega", $"Data solicitada: {solicitacao.DtAgendamentoSolicitado}");
            var agendarResult = await AgendarEntregaAsync(solicitacao.DtAgendamentoSolicitado, ct);

            if (!agendarResult.sucesso)
            {
                var screenshot = await CaptureScreenshotAsync("06_agendar_erro", true);
                return RoboExecutionResult.Failure(agendarResult.mensagem, "AgendamentoException", true);
            }
            await CaptureScreenshotAsync("06_entrega_agendada");

            // Etapa 7: Confirmar agendamento
            await logger.LogInfoAsync(LogEtapa.Confirmacao, "Confirmar", "Confirmando agendamento");
            var confirmarResult = await ConfirmarAgendamentoAsync(ct);

            if (!confirmarResult.sucesso)
            {
                var screenshot = await CaptureScreenshotAsync("07_confirmar_erro", true);
                return RoboExecutionResult.Failure(confirmarResult.mensagem, "ConfirmacaoException", true);
            }
            await CaptureScreenshotAsync("07_agendamento_confirmado");

            sw.Stop();
            await logger.LogInfoAsync(LogEtapa.Finalizacao, "Sucesso",
                $"Agendamento concluído em {sw.ElapsedMilliseconds}ms. Data: {confirmarResult.dataAgendada}, Hora: {confirmarResult.horaAgendada}");

            var protocolo = $"EPM-{solicitacao.CodAgendamentoSolicitacao}-{DateTime.Now:yyyyMMddHHmmss}";

            return RoboExecutionResult.Success(
                protocolo,
                null,
                confirmarResult.dataAgendada);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Erro na execução do robo EPM");

            var screenshot = await CaptureScreenshotAsync("erro_geral", true);
            await logger.LogErrorAsync(LogEtapa.Erro, "Exceção", ex, screenshot);

            return RoboExecutionResult.FromException(ex, true);
        }
    }

    #region Métodos de Processo

    /// <summary>
    /// Processo 0: Excluir DANFEs existentes no sistema
    /// </summary>
    private async Task ExcluirDanfesExistentesAsync(string cdDestino, CancellationToken ct)
    {
        if (_page == null) return;

        // Primeiro seleciona o CD para ver as DANFEs existentes
        await SelecionarCdAsync(cdDestino, ct);
        await Task.Delay(1000, ct);

        try
        {
            // Tentar excluir todas as DANFEs existentes em loop
            var maxTentativas = 50;
            var tentativa = 0;

            while (tentativa < maxTentativas)
            {
                tentativa++;
                var btnExcluir = await _page.QuerySelectorAsync(SelectorBtnExcluir);

                if (btnExcluir == null)
                {
                    _logger.LogDebug("Nenhuma DANFE existente para excluir");
                    break;
                }

                await btnExcluir.ClickAsync();
                await Task.Delay(500, ct);

                // Confirmar exclusão
                var btnSim = await _page.QuerySelectorAsync(SelectorBtnConfirmarExclusao);
                if (btnSim != null)
                {
                    await btnSim.ClickAsync();
                    await Task.Delay(1000, ct);
                    _logger.LogDebug("DANFE excluída com sucesso");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Finalizado processo de exclusão de DANFEs");
        }

        // Refresh para voltar ao estado inicial
        await _page.ReloadAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Processo 1: Selecionar Centro de Distribuição com navegação por setas
    /// </summary>
    private async Task SelecionarCdAsync(string cdDestino, CancellationToken ct)
    {
        if (_page == null) return;

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(1000, ct);

        // Clicar no dropdown de CD
        var selectCd = await _page.WaitForSelectorAsync(SelectorSelectCd, new PageWaitForSelectorOptions { Timeout = 30000 });
        if (selectCd != null)
        {
            await selectCd.ClickAsync();
            await Task.Delay(500, ct);

            // Extrair número do CD para navegação por setas
            var cdMatch = System.Text.RegularExpressions.Regex.Match(cdDestino, @"\d+");
            if (cdMatch.Success)
            {
                var cdIndex = int.Parse(cdMatch.Value) - 1;
                for (var i = 0; i < cdIndex; i++)
                {
                    await _page.Keyboard.PressAsync("ArrowDown");
                    await Task.Delay(100, ct);
                }
            }

            await _page.Keyboard.PressAsync("Enter");
            await Task.Delay(500, ct);
        }

        // Clicar no botão Próximo
        var btnProximo = await _page.QuerySelectorAsync(SelectorBtnProximoCd);
        if (btnProximo != null)
        {
            await btnProximo.ClickAsync();
            await Task.Delay(1000, ct);
        }

        _executionLogger?.IncrementPaginasNavegadas();
    }

    /// <summary>
    /// Processo 2: Informar DANFEs para agendamento
    /// </summary>
    private async Task<(bool sucesso, string mensagem)> InformarDanfesAsync(
        List<AgendamentoItemResponse> items,
        IExecutionLogger logger,
        CancellationToken ct)
    {
        if (_page == null) return (false, "Page não inicializada");

        foreach (var item in items)
        {
            await logger.LogDebugAsync(LogEtapa.Preenchimento, "Processando NF-e", $"Chave: {item.DsChaveNfe}");

            try
            {
                // Preencher chave NF-e
                var inputChave = await _page.WaitForSelectorAsync(SelectorInputChaveNfe, new PageWaitForSelectorOptions { Timeout = 30000 });
                if (inputChave != null)
                {
                    await inputChave.FillAsync(string.Empty);
                    await inputChave.FillAsync(item.DsChaveNfe);
                    await Task.Delay(500, ct);
                }

                // Clicar em pesquisar
                var btnPesquisar = await _page.QuerySelectorAsync(SelectorBtnPesquisarChave);
                if (btnPesquisar != null)
                {
                    await btnPesquisar.ClickAsync();
                    await Task.Delay(3000, ct);
                }

                // Verificar se há erro/bloqueio
                var tagErro = await _page.QuerySelectorAsync(SelectorTagErro);
                if (tagErro != null)
                {
                    var textoErro = await tagErro.TextContentAsync();
                    if (!string.IsNullOrEmpty(textoErro) && !textoErro.Contains("Não importada", StringComparison.OrdinalIgnoreCase))
                    {
                        await logger.LogWarningAsync(LogEtapa.Preenchimento, "Bloqueio", $"NF-e bloqueada: {textoErro}");
                        await _page.Keyboard.PressAsync("Escape");
                        continue;
                    }
                }

                // Verificar se já está importada
                var spanImportada = await _page.QuerySelectorAsync(SelectorSpanImportada);
                if (spanImportada == null)
                {
                    // Precisa selecionar fornecedor
                    var selectFornecedor = await _page.QuerySelectorAsync(SelectorSelectFornecedor);
                    if (selectFornecedor != null)
                    {
                        await selectFornecedor.ClickAsync();
                        await Task.Delay(500, ct);

                        // Formatar CNPJ e buscar
                        var cnpjFormatado = FormatarCnpj(item.DsFornecedor ?? string.Empty);

                        // Navegar com setas até encontrar
                        for (var i = 0; i < 100; i++)
                        {
                            await _page.Keyboard.PressAsync("ArrowDown");
                            await Task.Delay(50, ct);

                            var options = await _page.QuerySelectorAllAsync(".ant-select-item-option");
                            foreach (var option in options)
                            {
                                var text = await option.TextContentAsync();
                                if (text?.Contains(cnpjFormatado) == true)
                                {
                                    await option.ClickAsync();
                                    break;
                                }
                            }
                        }

                        await _page.Keyboard.PressAsync("Enter");
                        await Task.Delay(500, ct);
                    }
                }

                // Preencher quantidade de volumes
                var inputVolumes = await _page.QuerySelectorAsync(SelectorInputQtdVolumes);
                if (inputVolumes != null)
                {
                    await inputVolumes.FillAsync((item.NrVolumes ?? 1).ToString());
                    await Task.Delay(300, ct);
                }

                // Clicar em Informar Nota
                var btnInformar = await _page.QuerySelectorAsync(SelectorBtnInformarNota);
                if (btnInformar != null)
                {
                    await btnInformar.ClickAsync();
                    await Task.Delay(3000, ct);
                }

                await logger.LogInfoAsync(LogEtapa.Preenchimento, "NF-e informada", $"Chave: {item.DsChaveNfe}");
            }
            catch (Exception ex)
            {
                await logger.LogWarningAsync(LogEtapa.Preenchimento, "Erro NF-e", $"Erro ao informar {item.DsChaveNfe}: {ex.Message}");
            }
        }

        return (true, "DANFEs informadas com sucesso");
    }

    /// <summary>
    /// Processo 3: Selecionar todas as notas para agendamento
    /// </summary>
    private async Task SelecionarNotasParaAgendamentoAsync(CancellationToken ct)
    {
        if (_page == null) return;

        await Task.Delay(1000, ct);

        // Marcar checkbox de selecionar todas
        var checkbox = await _page.QuerySelectorAsync(SelectorCheckboxTodas);
        if (checkbox != null)
        {
            await checkbox.ClickAsync();
            await Task.Delay(500, ct);
        }

        // Clicar no botão Próximo
        var btnProximo = await _page.QuerySelectorAsync(SelectorBtnProximoSelecionar);
        if (btnProximo != null)
        {
            await btnProximo.ClickAsync();
            await Task.Delay(1000, ct);
        }

        _executionLogger?.IncrementPaginasNavegadas();
    }

    /// <summary>
    /// Processo 4: Agendar entrega com busca de data disponível
    /// </summary>
    private async Task<(bool sucesso, string mensagem, DateTime? dataAgendada)> AgendarEntregaAsync(
        DateTime? dataSolicitada,
        CancellationToken ct)
    {
        if (_page == null) return (false, "Page não inicializada", null);

        var dataAgendamento = dataSolicitada ?? DateTime.Now.AddDays(1);
        var maxDias = 30;
        var diasVerificados = 0;

        while (diasVerificados < maxDias)
        {
            _logger.LogDebug("Tentando agendar para {Data}", dataAgendamento.ToString("dd/MM/yyyy"));

            // Obter lista de docas
            var selectDoca = await _page.QuerySelectorAsync(SelectorSelectDoca);
            if (selectDoca == null)
            {
                return (false, "Seletor de doca não encontrado", null);
            }

            await selectDoca.ClickAsync();
            await Task.Delay(500, ct);

            var opcoes = await _page.QuerySelectorAllAsync(SelectorOpcoesDocas);
            var totalDocas = opcoes.Count;

            await _page.Keyboard.PressAsync("Escape");
            await Task.Delay(500, ct);

            // Tentar cada doca
            for (var docaIndex = 0; docaIndex < totalDocas; docaIndex++)
            {
                _logger.LogDebug("Tentando Doca {Doca} de {Total}", docaIndex + 1, totalDocas);

                // Selecionar doca com setas
                selectDoca = await _page.QuerySelectorAsync(SelectorSelectDoca);
                if (selectDoca != null)
                {
                    await selectDoca.ClickAsync();
                    await Task.Delay(300, ct);

                    for (var i = 0; i < docaIndex; i++)
                    {
                        await _page.Keyboard.PressAsync("ArrowDown");
                        await Task.Delay(100, ct);
                    }

                    await _page.Keyboard.PressAsync("Enter");
                    await Task.Delay(1000, ct);
                }

                // Tentar selecionar data no calendário
                var dataFormatada = dataAgendamento.ToString("yyyy-MM-dd");
                var selectorData = $"td[title='{dataFormatada}']";

                try
                {
                    var celulaData = await _page.WaitForSelectorAsync(selectorData, new PageWaitForSelectorOptions { Timeout = 5000 });
                    if (celulaData != null)
                    {
                        await celulaData.ClickAsync();
                        await Task.Delay(1000, ct);

                        // Tentar selecionar horário disponível
                        var horarioDisponivel = await _page.QuerySelectorAsync("button:visible");
                        if (horarioDisponivel != null)
                        {
                            await horarioDisponivel.ClickAsync();
                            await Task.Delay(500, ct);

                            // Clicar em Próximo
                            var btnProximo = await _page.QuerySelectorAsync(SelectorBtnProximoAgendar);
                            if (btnProximo != null)
                            {
                                await btnProximo.ClickAsync();
                                await Task.Delay(1000, ct);
                            }

                            _executionLogger?.IncrementPaginasNavegadas();
                            return (true, "Entrega agendada", dataAgendamento);
                        }
                    }
                }
                catch (TimeoutException)
                {
                    _logger.LogDebug("Data {Data} não disponível para doca {Doca}", dataFormatada, docaIndex + 1);
                }
            }

            // Tentar próximo dia
            dataAgendamento = dataAgendamento.AddDays(1);
            diasVerificados++;
        }

        return (false, $"Nenhuma vaga disponível nos próximos {maxDias} dias", null);
    }

    /// <summary>
    /// Processo 5: Confirmar agendamento e capturar dados
    /// </summary>
    private async Task<(bool sucesso, string mensagem, DateTime? dataAgendada, string? horaAgendada)> ConfirmarAgendamentoAsync(
        CancellationToken ct)
    {
        if (_page == null) return (false, "Page não inicializada", null, null);

        await Task.Delay(1000, ct);

        string? dataAgendadaStr = null;
        string? horaAgendadaStr = null;

        try
        {
            // Capturar data agendada
            var divData = await _page.QuerySelectorAsync(SelectorDataAgendada);
            if (divData != null)
            {
                dataAgendadaStr = await divData.TextContentAsync();
                _logger.LogDebug("Data agendada extraída: {Data}", dataAgendadaStr);
            }

            // Capturar hora agendada
            var divHora = await _page.QuerySelectorAsync(SelectorHoraAgendada);
            if (divHora != null)
            {
                horaAgendadaStr = await divHora.TextContentAsync();
                _logger.LogDebug("Hora agendada extraída: {Hora}", horaAgendadaStr);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Erro ao extrair data/hora do agendamento");
        }

        // Clicar em Confirmar
        var btnConfirmar = await _page.WaitForSelectorAsync(SelectorBtnConfirmar, new PageWaitForSelectorOptions { Timeout = 10000 });
        if (btnConfirmar != null)
        {
            await btnConfirmar.ClickAsync();
            await Task.Delay(3000, ct);
        }

        _executionLogger?.IncrementPaginasNavegadas();

        // Tentar parsear a data
        DateTime? dataConfirmada = null;
        if (!string.IsNullOrEmpty(dataAgendadaStr))
        {
            if (DateTime.TryParseExact(dataAgendadaStr.Trim(), "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var parsed))
            {
                dataConfirmada = parsed;
            }
        }

        return (true, "Agendamento confirmado", dataConfirmada, horaAgendadaStr);
    }

    #endregion

    #region Utilitários

    /// <summary>
    /// Formata CNPJ de 14 dígitos para formato visual
    /// </summary>
    private static string FormatarCnpj(string cnpj)
    {
        if (string.IsNullOrEmpty(cnpj) || cnpj.Length < 14)
            return cnpj;

        // Remove caracteres não numéricos
        var numeros = new string(cnpj.Where(char.IsDigit).ToArray());

        if (numeros.Length != 14)
            return cnpj;

        return $"0{numeros[..2]}.{numeros[2..5]}.{numeros[5..8]}/{numeros[8..12]}-{numeros[12..]}";
    }

    #endregion
}
