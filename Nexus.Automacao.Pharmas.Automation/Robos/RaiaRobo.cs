using System.Diagnostics;
using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Automation.Robos;

/// <summary>
/// Robo para agendamento no portal RD/Raia (Portal Logistica)
/// Portal: https://portallogistica.rd.com.br/agendamento/
/// </summary>
public class RaiaRobo : RoboBase
{
    private const string PortalUrl = "https://portallogistica.rd.com.br/agendamento/";

    #region Selectors
    // Login
    private const string SelectorEmail = "#email";
    private const string SelectorSenha = "#senha";
    private const string SelectorBtnLogin = "button[type='submit']";

    // Menu
    private const string SelectorMenuToggle = "span.sidebar-toggle";
    private const string SelectorMenuVoucher = "#sidebar_item-voucher > span";
    private const string SelectorMenuNewVoucher = "#sidebar_item-new-voucher";

    // Formulario de Agendamento
    private const string SelectorCdEntrega = "#cd_entrega";
    private const string SelectorTipoVeiculo = "#tipo_veiculo";
    private const string SelectorQtdPaletes = "#veiculo_qtd_paletes";
    private const string SelectorDatePicker = ".DayPickerInput";
    private const string SelectorDateNavNext = ".DayPicker-NavButton--next";
    private const string SelectorHora = "#pedido_hour";
    private const string SelectorObservacoes = "#pedido_obs";
    private const string SelectorPedidoNumero = "#pedido_numero";
    private const string SelectorPedidoVolume = "#pedido_volume";
    private const string SelectorPedidoUnidade = "#pedido_unidade";
    private const string SelectorChaveNfe = "#chave_acesso_nfe";
    private const string SelectorOpTriangular = "#op_triangular";
    private const string SelectorChaveRemessa = "#chave_acesso_remessa";
    private const string SelectorBtnAddNfe = "#adicionar_nfe";

    // Acoes
    private const string SelectorBtnSalvarRascunho = "#salvar_rascunho";
    private const string SelectorBtnSolicitarAgendamento = "#solicitar_agendamento";
    private const string SelectorBtnConfirmar = "span:has-text('Confirmar')";
    private const string SelectorBtnLimpar = "#limpar";

    // Tabela de Vouchers
    private const string SelectorTabelaVouchers = "tbody#lista_vouchers tr";
    private const string SelectorStatusDot = "span[class^='dot status_']";
    private const string SelectorStatusText = "span.xml";
    private const string SelectorChaveText = "td[id^='lista_vouchers-fornecedor'] span";
    private const string SelectorBtnExcluir = "button#lista_vouchers-excluir";

    // Sucesso
    private const string SelectorVoucherSucesso = ".header.voucher-agenda-sucesso p:nth-of-type(2)";
    private const string SelectorRascunhoSucesso = ".header.voucher-rascunho-sucesso";

    // Pesquisa Voucher
    private const string SelectorCampoPesquisaVoucher = "#vouchers-busca";
    private const string SelectorBtnPesquisar = "#vouchers-pesquisar";
    private const string SelectorBtnImprimir = "#vouchers-imprimir-0";
    #endregion

    #region Status Codes
    private const string StatusAgendado = "status_5";
    private const string StatusPendente = "status_-2";
    private const string StatusRejeitado = "status_-3";
    private const string StatusExpirado = "status_-4";
    private const string StatusEmProcessamento = "status_8";
    #endregion

    public override string RoboTipo => "RAIA";

    public RaiaRobo(ILogger<RaiaRobo> logger, ScreenshotManager screenshotManager)
        : base(logger, screenshotManager)
    {
    }

    protected override async Task<bool> PreencherCredenciaisAsync(string usuario, string senha, CancellationToken ct)
    {
        if (_page == null) return false;

        try
        {
            await _page.WaitForSelectorAsync(SelectorEmail, new PageWaitForSelectorOptions { Timeout = 30000 });

            await _page.FillAsync(SelectorEmail, usuario);
            await _page.FillAsync(SelectorSenha, senha);
            await _page.ClickAsync(SelectorBtnLogin);

            // Aguardar carregamento da pagina principal
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Task.Delay(3000, ct);

            // Verificar se login foi bem-sucedido
            var currentUrl = _page.Url;
            return !currentUrl.Contains("login");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao preencher credenciais RAIA");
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
            // Validar dados necessarios
            if (_config == null)
                return RoboExecutionResult.Failure("Configuracao nao inicializada", "ConfigurationException", false);

            if (solicitacao.Items == null || !solicitacao.Items.Any())
                return RoboExecutionResult.Failure("Nenhum item na solicitacao", "ValidationException", false);

            // Etapa 1: Login
            await logger.LogInfoAsync(LogEtapa.Login, "Iniciando", $"Acessando {PortalUrl}");
            var loginSuccess = await ExecutarLoginAsync(PortalUrl, _config.DsUsuarioPortal!, _config.DsSenhaPortal!, ct);

            if (!loginSuccess)
            {
                await CaptureScreenshotAsync("login_falha", true);
                return RoboExecutionResult.Failure("Falha no login", "LoginException", true);
            }

            await CaptureScreenshotAsync("01_login_sucesso");

            // Etapa 2: Acessar menu New Voucher
            await logger.LogInfoAsync(LogEtapa.Navegacao, "Menu", "Acessando menu de novo voucher");
            await AcessarMenuNewVoucherAsync(ct);
            await CaptureScreenshotAsync("02_menu_acessado");

            // Etapa 3: Preencher formulario
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Formulario", "Preenchendo dados do agendamento");
            var dataAgendamento = solicitacao.DtAgendamentoSolicitado ?? DateTime.Now.AddDays(1);

            await PreencherFormularioAsync(
                solicitacao.DsCdDestino ?? _config.DsSenhaPortal!,
                solicitacao.DsVeiculo ?? "Van",
                solicitacao.NrPaletes ?? 1,
                dataAgendamento,
                "08:00",
                ct);
            await CaptureScreenshotAsync("03_formulario_preenchido");

            // Etapa 4: Adicionar NFes
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "NFes", $"Adicionando {solicitacao.Items.Count} notas");
            foreach (var item in solicitacao.Items)
            {
                await AdicionarNfeAsync(item, logger, ct);
            }
            await CaptureScreenshotAsync("04_nfes_adicionadas");

            // Etapa 5: Verificar status dos itens adicionados
            await logger.LogInfoAsync(LogEtapa.Validacao, "Validacao", "Verificando status dos itens");
            var (temErros, mensagemValidacao) = await VerificarStatusItensAsync(_config.FlSalvaComErros, ct);

            if (temErros && !_config.FlSalvaComErros)
            {
                await CaptureScreenshotAsync("05_validacao_erro", true);
                return RoboExecutionResult.Failure(mensagemValidacao, "ValidationException", true);
            }
            await CaptureScreenshotAsync("05_validacao_ok");

            // Etapa 6: Salvar (rascunho ou final)
            string? voucher;
            if (_config.FlSempreRascunho)
            {
                await logger.LogInfoAsync(LogEtapa.Submissao, "Rascunho", "Salvando como rascunho");
                voucher = await SalvarRascunhoAsync(ct);
            }
            else
            {
                await logger.LogInfoAsync(LogEtapa.Submissao, "Agendamento", "Solicitando agendamento");
                voucher = await SolicitarAgendamentoAsync(ct);
            }
            await CaptureScreenshotAsync("06_submissao_concluida");

            if (string.IsNullOrEmpty(voucher))
            {
                await CaptureScreenshotAsync("06_voucher_erro", true);
                return RoboExecutionResult.Failure("Nao foi possivel obter o numero do voucher", "VoucherException", true);
            }

            sw.Stop();
            await logger.LogInfoAsync(LogEtapa.Finalizacao, "Sucesso",
                $"Agendamento concluido em {sw.ElapsedMilliseconds}ms. Voucher: {voucher}");

            return RoboExecutionResult.Success(
                voucher,
                voucher,
                dataAgendamento);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Erro na execucao do robo RAIA");

            var screenshot = await CaptureScreenshotAsync("erro_geral", true);
            await logger.LogErrorAsync(LogEtapa.Erro, "Excecao", ex, screenshot);

            return RoboExecutionResult.FromException(ex, true);
        }
    }

    #region Metodos de Processo

    /// <summary>
    /// Acessa o menu para criar novo voucher
    /// </summary>
    private async Task AcessarMenuNewVoucherAsync(CancellationToken ct)
    {
        if (_page == null) return;

        await Task.Delay(2000, ct);

        // Abrir menu lateral
        var menuToggle = await _page.QuerySelectorAsync(SelectorMenuToggle);
        if (menuToggle != null)
        {
            await menuToggle.ClickAsync();
            await Task.Delay(1000, ct);
        }

        // Clicar em New Voucher
        var menuNewVoucher = await _page.QuerySelectorAsync(SelectorMenuNewVoucher);
        if (menuNewVoucher != null)
        {
            await menuNewVoucher.ClickAsync();
            await Task.Delay(2000, ct);
        }

        _executionLogger?.IncrementPaginasNavegadas();
    }

    /// <summary>
    /// Preenche o formulario de agendamento
    /// </summary>
    private async Task PreencherFormularioAsync(
        string cdEntrega,
        string tipoVeiculo,
        int qtdPaletes,
        DateTime dataAgendamento,
        string hora,
        CancellationToken ct)
    {
        if (_page == null) return;

        // CD Entrega
        var selectCd = await _page.QuerySelectorAsync(SelectorCdEntrega);
        if (selectCd != null)
        {
            await selectCd.SelectOptionAsync(new SelectOptionValue { Label = cdEntrega });
            await Task.Delay(500, ct);
        }

        // Tipo Veiculo
        var selectVeiculo = await _page.QuerySelectorAsync(SelectorTipoVeiculo);
        if (selectVeiculo != null)
        {
            await selectVeiculo.SelectOptionAsync(new SelectOptionValue { Label = tipoVeiculo });
            await Task.Delay(500, ct);
        }

        // Quantidade de Paletes
        var inputPaletes = await _page.QuerySelectorAsync(SelectorQtdPaletes);
        if (inputPaletes != null)
        {
            await inputPaletes.FillAsync(qtdPaletes.ToString());
            await Task.Delay(300, ct);
        }

        // Data do Agendamento
        await SelecionarDataAsync(dataAgendamento, ct);

        // Hora
        var inputHora = await _page.QuerySelectorAsync(SelectorHora);
        if (inputHora != null)
        {
            await inputHora.ClickAsync();
            await Task.Delay(500, ct);
            await inputHora.FillAsync(hora);
            await Task.Delay(300, ct);
        }
    }

    /// <summary>
    /// Seleciona data no calendario DayPicker
    /// </summary>
    private async Task SelecionarDataAsync(DateTime data, CancellationToken ct)
    {
        if (_page == null) return;

        // Formatar data no padrao PT-BR para o aria-label do calendario
        // Formato: "Sex 13 de dez de 2024"
        var culture = new CultureInfo("pt-BR");
        var dataFormatada = FormatarDataParaCalendario(data, culture);

        _logger.LogDebug("Data formatada para calendario: {Data}", dataFormatada);

        // Scroll para cima para garantir que o datepicker esteja visivel
        await _page.Keyboard.PressAsync("PageUp");
        await Task.Delay(300, ct);

        // Abrir datepicker
        var datePicker = await _page.QuerySelectorAsync(SelectorDatePicker);
        if (datePicker != null)
        {
            await datePicker.ClickAsync();
            await Task.Delay(500, ct);
        }

        // Tentar encontrar a data
        var selectorData = $".DayPicker-Day[aria-label='{dataFormatada}']";
        var tentativas = 0;
        var maxTentativas = 3;

        while (tentativas < maxTentativas)
        {
            try
            {
                var diaElement = await _page.QuerySelectorAsync(selectorData);
                if (diaElement != null)
                {
                    var classAttribute = await diaElement.GetAttributeAsync("class");
                    if (classAttribute?.Contains("disabled") == true)
                    {
                        _logger.LogWarning("Data {Data} esta desabilitada", dataFormatada);
                    }
                    else
                    {
                        await diaElement.ClickAsync();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Data nao encontrada na tentativa {Tentativa}", tentativas + 1);
            }

            // Navegar para proximo mes
            var btnNext = await _page.QuerySelectorAsync(SelectorDateNavNext);
            if (btnNext != null)
            {
                await btnNext.ClickAsync();
                await Task.Delay(500, ct);
            }

            tentativas++;
        }

        _logger.LogWarning("Nao foi possivel selecionar a data {Data} apos {Tentativas} tentativas", dataFormatada, maxTentativas);
    }

    /// <summary>
    /// Adiciona uma NF-e ao agendamento
    /// </summary>
    private async Task AdicionarNfeAsync(AgendamentoItemResponse item, IExecutionLogger logger, CancellationToken ct)
    {
        if (_page == null) return;

        await logger.LogDebugAsync(LogEtapa.Preenchimento, "NF-e", $"Adicionando: {item.DsChaveNfe}");

        // Numero do Pedido
        var inputPedido = await _page.QuerySelectorAsync(SelectorPedidoNumero);
        if (inputPedido != null)
        {
            await inputPedido.FillAsync(item.DsPedido ?? string.Empty);
            await Task.Delay(300, ct);
        }

        // Volume
        var inputVolume = await _page.QuerySelectorAsync(SelectorPedidoVolume);
        if (inputVolume != null)
        {
            await inputVolume.FillAsync((item.NrVolumes ?? 1).ToString());
            await Task.Delay(300, ct);
        }

        // Unidade
        var inputUnidade = await _page.QuerySelectorAsync(SelectorPedidoUnidade);
        if (inputUnidade != null)
        {
            await inputUnidade.FillAsync("CX");
            await Task.Delay(300, ct);
        }

        // Chave NF-e
        var inputChave = await _page.QuerySelectorAsync(SelectorChaveNfe);
        if (inputChave != null)
        {
            await inputChave.FillAsync(item.DsChaveNfe);
            await Task.Delay(300, ct);
        }

        // Operacao Triangular - selecionar "Nao"
        var selectTriangular = await _page.QuerySelectorAsync(SelectorOpTriangular);
        if (selectTriangular != null)
        {
            await selectTriangular.SelectOptionAsync(new SelectOptionValue { Label = "Não" });
            await Task.Delay(300, ct);
        }

        // Clicar em Adicionar NF-e
        var btnAdd = await _page.QuerySelectorAsync(SelectorBtnAddNfe);
        if (btnAdd != null)
        {
            await btnAdd.ClickAsync();
            await Task.Delay(3000, ct);
        }

        await logger.LogInfoAsync(LogEtapa.Preenchimento, "NF-e adicionada", $"Chave: {item.DsChaveNfe}");
    }

    /// <summary>
    /// Verifica o status dos itens adicionados na tabela
    /// </summary>
    private async Task<(bool temErros, string mensagem)> VerificarStatusItensAsync(bool salvarComErros, CancellationToken ct)
    {
        if (_page == null) return (true, "Page nao inicializada");

        var errosEncontrados = new List<string>();
        var itensRemovidos = 0;

        try
        {
            var rows = await _page.QuerySelectorAllAsync(SelectorTabelaVouchers);

            foreach (var row in rows.Reverse())
            {
                try
                {
                    var statusDot = await row.QuerySelectorAsync(SelectorStatusDot);
                    if (statusDot == null) continue;

                    var statusClass = await statusDot.GetAttributeAsync("class") ?? string.Empty;

                    var statusElement = await row.QuerySelectorAsync(SelectorStatusText);
                    var statusText = statusElement != null ? await statusElement.TextContentAsync() : "Desconhecido";

                    var chaveElement = await row.QuerySelectorAsync(SelectorChaveText);
                    var chaveText = chaveElement != null ? await chaveElement.TextContentAsync() : "N/A";

                    _logger.LogDebug("Item: {Chave}, Status: {Status}, Class: {Class}", chaveText, statusText, statusClass);

                    // Status de erro que devem ser removidos
                    if (statusClass.Contains(StatusRejeitado) || statusClass.Contains(StatusExpirado))
                    {
                        _logger.LogWarning("Removendo item com status de erro: {Chave} - {Status}", chaveText, statusText);
                        var btnExcluir = await row.QuerySelectorAsync(SelectorBtnExcluir);
                        if (btnExcluir != null)
                        {
                            await btnExcluir.ClickAsync();
                            await Task.Delay(2000, ct);
                            itensRemovidos++;
                        }
                        errosEncontrados.Add($"{chaveText}: {statusText}");
                    }
                    // Status pendente ou em processamento
                    else if (statusClass.Contains(StatusPendente) || statusClass.Contains(StatusEmProcessamento))
                    {
                        if (salvarComErros)
                        {
                            _logger.LogWarning("Removendo item pendente (FlSalvaComErros=true): {Chave}", chaveText);
                            var btnExcluir = await row.QuerySelectorAsync(SelectorBtnExcluir);
                            if (btnExcluir != null)
                            {
                                await btnExcluir.ClickAsync();
                                await Task.Delay(2000, ct);
                                itensRemovidos++;
                            }
                        }
                        else
                        {
                            errosEncontrados.Add($"{chaveText}: {statusText} (pendente)");
                        }
                    }
                    // Status agendado - OK
                    else if (statusClass.Contains(StatusAgendado))
                    {
                        _logger.LogDebug("Item OK: {Chave}", chaveText);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Erro ao processar linha da tabela");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao verificar status dos itens");
            return (true, ex.Message);
        }

        if (errosEncontrados.Any() && !salvarComErros)
        {
            return (true, $"Itens com erro: {string.Join(", ", errosEncontrados)}");
        }

        _logger.LogInformation("Validacao concluida. {Removidos} itens removidos", itensRemovidos);
        return (false, "OK");
    }

    /// <summary>
    /// Salva como rascunho e retorna o numero
    /// </summary>
    private async Task<string?> SalvarRascunhoAsync(CancellationToken ct)
    {
        if (_page == null) return null;

        var btnRascunho = await _page.QuerySelectorAsync(SelectorBtnSalvarRascunho);
        if (btnRascunho != null)
        {
            await btnRascunho.ClickAsync();
            await Task.Delay(10000, ct);
        }

        // Capturar numero do rascunho
        try
        {
            var headerRascunho = await _page.WaitForSelectorAsync(SelectorRascunhoSucesso, new PageWaitForSelectorOptions { Timeout = 15000 });
            if (headerRascunho != null)
            {
                var textoCompleto = await headerRascunho.TextContentAsync();
                if (!string.IsNullOrEmpty(textoCompleto) && textoCompleto.Contains("RASCUNHO Nº "))
                {
                    var inicio = textoCompleto.IndexOf("RASCUNHO Nº ") + "RASCUNHO Nº ".Length;
                    var fim = textoCompleto.IndexOf('\n', inicio);
                    if (fim == -1) fim = textoCompleto.Length;
                    return textoCompleto[inicio..fim].Trim();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Nao foi possivel extrair numero do rascunho");
        }

        _executionLogger?.IncrementPaginasNavegadas();
        return null;
    }

    /// <summary>
    /// Solicita o agendamento e retorna o numero do voucher
    /// </summary>
    private async Task<string?> SolicitarAgendamentoAsync(CancellationToken ct)
    {
        if (_page == null) return null;

        // Clicar em Solicitar Agendamento
        var btnAgendamento = await _page.QuerySelectorAsync(SelectorBtnSolicitarAgendamento);
        if (btnAgendamento != null)
        {
            await btnAgendamento.ClickAsync();
            await Task.Delay(5000, ct);
        }

        // Confirmar
        var btnConfirmar = await _page.QuerySelectorAsync(SelectorBtnConfirmar);
        if (btnConfirmar != null)
        {
            await btnConfirmar.ClickAsync();
            await Task.Delay(10000, ct);
        }

        // Capturar numero do voucher
        try
        {
            var voucherElement = await _page.WaitForSelectorAsync(SelectorVoucherSucesso, new PageWaitForSelectorOptions { Timeout = 15000 });
            if (voucherElement != null)
            {
                var voucher = await voucherElement.TextContentAsync();
                _logger.LogInformation("Voucher obtido: {Voucher}", voucher);
                return voucher?.Trim();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Nao foi possivel extrair numero do voucher");
        }

        _executionLogger?.IncrementPaginasNavegadas();
        return null;
    }

    #endregion

    #region Utilitarios

    /// <summary>
    /// Formata data para o padrao do calendario DayPicker (PT-BR)
    /// Formato esperado: "Sex 13 de dez de 2024"
    /// </summary>
    private static string FormatarDataParaCalendario(DateTime data, CultureInfo culture)
    {
        var diaSemana = data.ToString("ddd", culture);
        var dia = data.Day.ToString();
        var mes = data.ToString("MMM", culture).ToLower();
        var ano = data.Year.ToString();

        // Capitalizar primeira letra do dia da semana
        diaSemana = char.ToUpper(diaSemana[0]) + diaSemana[1..];

        // Corrigir possivel problema de encoding com "Sab"
        if (diaSemana.StartsWith("SÃ¡b", StringComparison.OrdinalIgnoreCase))
        {
            diaSemana = "Sáb";
        }

        return $"{diaSemana} {dia} de {mes} de {ano}";
    }

    #endregion
}
