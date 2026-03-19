using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Automation.Robos;

/// <summary>
/// Robo para agendamento no portal PROFARMA/eSales
/// Portal: https://accounts.esales.com.br/login
/// </summary>
public class ProfarmaRobo : RoboBase
{
    private const string PortalUrl = "https://accounts.esales.com.br/login";

    #region Selectors
    // Login
    private const string SelectorEmail = "#form-login input[type='email'], #form-login div:nth-child(3) input";
    private const string SelectorSenha = "#form-login input[type='password'], #form-login div:nth-child(4) input";
    private const string SelectorBtnLogin = "#btn-login";

    // Navegacao Menu
    private const string SelectorAcessoEntregou = "#solucao-lista tbody tr:first-child td:nth-child(2) a";
    private const string SelectorMenuAgendamento = "#solucao7";
    private const string SelectorSubMenuAgenda = "#modulo47";
    private const string SelectorAgendamentoFavorito = "[id^='menu-favorito'] a:has-text('Agendamento')";
    private const string SelectorAbaAgendamento = "#ui-id-9";

    // Formulario - Select2 Dropdowns
    private const string SelectorProprietarioCombobox = "#select2-chosen-3";
    private const string SelectorProprietarioInput = "#s2id_autogen3_search";
    private const string SelectorDepositoCombobox = "#select2-chosen-5";
    private const string SelectorDepositoInput = "#s2id_autogen5_search";
    private const string SelectorFornecedorCombobox = "#select2-chosen-7";
    private const string SelectorFornecedorInput = "#s2id_autogen7_search";
    private const string SelectorDataInput = "#fpes_dtagenda";

    // Pesquisa NF
    private const string SelectorBtnPesquisarNf = "#pesq_nf";
    private const string SelectorPesquisarNfInput = "#s2id_autogen1";
    private const string SelectorBtnPesqNf = "#btn_pesq_nf";
    private const string SelectorCheckNfAll = "#agendnf_check_nf_all";
    private const string SelectorBtnAddNfAll = "#agendnf-btn-addnf";
    private const string SelectorBtnFinalizarNf = "#agendnf-btn-fechar";
    private const string SelectorBtnFiltrosNf = "#div-filtros";
    private const string SelectorDataIniPesquisa = "#fpnf_dtini";

    // Fila de Agendamento
    private const string SelectorAbaFilaAgendamento = "#ui-id-11";
    private const string SelectorBtnDocasDisponiveis = "#fila-conteudo button";
    private const string SelectorBtnContinuarAgend = "#btn_datas_disponiveis_continuar";
    private const string SelectorBtnConfirmarAgend = "#dialog-agend-ver button:nth-child(9)";
    private const string SelectorBtnVoucherAgend = "#dialog-agend-ver button:nth-child(5)";
    private const string SelectorBtnNotasFiscais = "#dialog-agend-ver button:nth-child(4)";
    private const string SelectorBtnFecharModalNf = "#dialog-agend-ver button:nth-child(14)";
    private const string SelectorDataFilaAgendamento = "#agendfila_fpes_dtagenda";

    // Lista de Agendamentos
    private const string SelectorListaAgendamento = "ul.lista-agendamento li.agendado";
    private const string SelectorVoucherNumero = "dt:has-text('Voucher:') + dd.tipo-agenda";
    private const string SelectorStatus = "dd.status";

    // Select2 Results
    private const string SelectorSelect2Results = ".select2-results li";
    #endregion

    public override string RoboTipo => "PROFARMA";

    public ProfarmaRobo(ILogger<ProfarmaRobo> logger, ScreenshotManager screenshotManager)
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
            await Task.Delay(5000, ct);

            // Verificar se login foi bem-sucedido
            var currentUrl = _page.Url;
            return !currentUrl.Contains("login");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao preencher credenciais PROFARMA");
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

            // Etapa 2: Acessar menu de agendamento
            await logger.LogInfoAsync(LogEtapa.Navegacao, "Menu", "Acessando menu de agendamento");
            await AcessarAgendamentoAsync(ct);
            await CaptureScreenshotAsync("02_menu_acessado");

            // Etapa 3: Preencher formulario (Select2 dropdowns)
            var dataAgendamento = solicitacao.DtAgendamentoSolicitado ?? DateTime.Now.AddDays(1);
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Formulario", "Preenchendo dados do agendamento");

            await PreencherFormularioAsync(
                solicitacao.DsCdDestino ?? _config.DsSenhaPortal!,
                _config.DsSenhaPortal!,
                solicitacao.Items.First().DsFornecedor ?? string.Empty,
                dataAgendamento,
                ct);
            await CaptureScreenshotAsync("03_formulario_preenchido");

            // Etapa 4: Pesquisar e adicionar NFs
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "NFs", $"Processando {solicitacao.Items.Count} notas");
            var chavesNf = solicitacao.Items.Select(i => i.DsChaveNfe).ToList();
            await ProcessarNfsAsync(chavesNf, dataAgendamento, logger, ct);
            await CaptureScreenshotAsync("04_nfs_adicionadas");

            // Etapa 5: Processar fila de agendamento
            await logger.LogInfoAsync(LogEtapa.Submissao, "Fila", "Processando fila de agendamento");
            var filaResult = await ProcessarFilaAgendamentoAsync(dataAgendamento, ct);

            if (!filaResult.sucesso)
            {
                await CaptureScreenshotAsync("05_fila_erro", true);
                return RoboExecutionResult.Failure(filaResult.mensagem, "FilaException", true);
            }
            await CaptureScreenshotAsync("05_fila_processada");

            // Etapa 6: Acessar voucher
            await logger.LogInfoAsync(LogEtapa.Confirmacao, "Voucher", "Extraindo numero do voucher");
            var voucher = await ExtrairVoucherAsync(solicitacao.Items.First().DsFornecedor ?? string.Empty, chavesNf, ct);
            await CaptureScreenshotAsync("06_voucher_extraido");

            if (string.IsNullOrEmpty(voucher))
            {
                await CaptureScreenshotAsync("06_voucher_erro", true);
                return RoboExecutionResult.Failure("Nao foi possivel extrair o voucher", "VoucherException", true);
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
            _logger.LogError(ex, "Erro na execucao do robo PROFARMA");

            var screenshot = await CaptureScreenshotAsync("erro_geral", true);
            await logger.LogErrorAsync(LogEtapa.Erro, "Excecao", ex, screenshot);

            return RoboExecutionResult.FromException(ex, true);
        }
    }

    #region Metodos de Processo

    /// <summary>
    /// Acessa o menu de agendamento (via favorito ou menu padrao)
    /// </summary>
    private async Task AcessarAgendamentoAsync(CancellationToken ct)
    {
        if (_page == null) return;

        await Task.Delay(2000, ct);

        try
        {
            // Clicar em Acesso Entregou
            var acessoEntregou = await _page.QuerySelectorAsync(SelectorAcessoEntregou);
            if (acessoEntregou != null)
            {
                await acessoEntregou.ClickAsync();
                await Task.Delay(2000, ct);
            }

            // Tentar menu favoritado primeiro
            var menuFavorito = await _page.QuerySelectorAsync(SelectorAgendamentoFavorito);
            if (menuFavorito != null)
            {
                await menuFavorito.ClickAsync();
                await Task.Delay(2000, ct);
                _executionLogger?.IncrementPaginasNavegadas();
                return;
            }

            // Fallback: menu padrao
            var menuAgendamento = await _page.QuerySelectorAsync(SelectorMenuAgendamento);
            if (menuAgendamento != null)
            {
                await menuAgendamento.ClickAsync();
                await Task.Delay(1000, ct);
            }

            var subMenuAgenda = await _page.QuerySelectorAsync(SelectorSubMenuAgenda);
            if (subMenuAgenda != null)
            {
                await subMenuAgenda.ClickAsync();
                await Task.Delay(2000, ct);
            }

            _executionLogger?.IncrementPaginasNavegadas();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Erro ao acessar menu de agendamento");
        }
    }

    /// <summary>
    /// Preenche o formulario com dropdowns Select2
    /// </summary>
    private async Task PreencherFormularioAsync(
        string proprietario,
        string deposito,
        string fornecedor,
        DateTime dataAgendamento,
        CancellationToken ct)
    {
        if (_page == null) return;

        // Preencher data usando JavaScript
        var dataFormatada = dataAgendamento.ToString("dd/MM/yyyy");
        await _page.EvaluateAsync($@"
            var element = document.getElementById('fpes_dtagenda');
            if (element) {{ element.value = '{dataFormatada}'; }}
        ");
        await Task.Delay(500, ct);

        // Selecionar Proprietario (Select2)
        await SelecionarSelect2Async(SelectorProprietarioCombobox, SelectorProprietarioInput, proprietario, ct);

        // Selecionar Deposito (Select2)
        await SelecionarSelect2Async(SelectorDepositoCombobox, SelectorDepositoInput, deposito, ct);

        // Selecionar Fornecedor (Select2)
        await SelecionarSelect2Async(SelectorFornecedorCombobox, SelectorFornecedorInput, fornecedor, ct);

        // Clicar na aba de agendamento
        var abaAgendamento = await _page.QuerySelectorAsync(SelectorAbaAgendamento);
        if (abaAgendamento != null)
        {
            await abaAgendamento.ClickAsync();
            await Task.Delay(1000, ct);
        }

        _executionLogger?.IncrementPaginasNavegadas();
    }

    /// <summary>
    /// Seleciona uma opcao em um dropdown Select2
    /// </summary>
    private async Task SelecionarSelect2Async(string comboboxSelector, string inputSelector, string value, CancellationToken ct)
    {
        if (_page == null || string.IsNullOrEmpty(value)) return;

        try
        {
            // Clicar no combobox para abrir
            var combobox = await _page.QuerySelectorAsync(comboboxSelector);
            if (combobox != null)
            {
                await combobox.ClickAsync();
                await Task.Delay(500, ct);
            }

            // Digitar no campo de busca
            var input = await _page.QuerySelectorAsync(inputSelector);
            if (input != null)
            {
                await input.FillAsync(string.Empty);
                await input.FillAsync(value);
                await Task.Delay(1000, ct);

                // Pressionar Enter para selecionar
                await _page.Keyboard.PressAsync("Enter");
                await Task.Delay(500, ct);
            }

            _logger.LogDebug("Select2 preenchido: {Value}", value);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Erro ao preencher Select2 com valor: {Value}", value);
        }
    }

    /// <summary>
    /// Processa as NFs: pesquisa, seleciona e adiciona
    /// </summary>
    private async Task ProcessarNfsAsync(
        List<string> chavesNf,
        DateTime dataAgendamento,
        IExecutionLogger logger,
        CancellationToken ct)
    {
        if (_page == null) return;

        try
        {
            // Abrir modal de pesquisa
            var btnPesquisar = await _page.QuerySelectorAsync(SelectorBtnPesquisarNf);
            if (btnPesquisar != null)
            {
                await btnPesquisar.ClickAsync();
                await Task.Delay(2000, ct);
            }

            // Preencher data inicial de pesquisa (90 dias antes)
            var dataIniPesquisa = dataAgendamento.AddDays(-90).ToString("dd/MM/yyyy");
            await _page.EvaluateAsync($@"
                var element = document.getElementById('fpnf_dtini');
                if (element) {{ element.value = '{dataIniPesquisa}'; }}
            ");
            await Task.Delay(500, ct);

            // Pesquisar cada NF
            foreach (var chave in chavesNf)
            {
                await logger.LogDebugAsync(LogEtapa.Preenchimento, "Pesquisando NF", chave);

                var inputNf = await _page.QuerySelectorAsync(SelectorPesquisarNfInput);
                if (inputNf != null)
                {
                    await inputNf.FillAsync(string.Empty);
                    await inputNf.FillAsync(chave);
                    await _page.Keyboard.PressAsync("Enter");
                    await Task.Delay(500, ct);
                }
            }

            // Clicar em pesquisar
            var btnPesqNf = await _page.QuerySelectorAsync(SelectorBtnPesqNf);
            if (btnPesqNf != null)
            {
                await btnPesqNf.ClickAsync();
                await Task.Delay(2000, ct);
            }

            // Selecionar todas as NFs
            var checkAll = await _page.QuerySelectorAsync(SelectorCheckNfAll);
            if (checkAll != null)
            {
                await checkAll.ClickAsync();
                await Task.Delay(1000, ct);
            }

            // Adicionar NFs
            var btnAddAll = await _page.QuerySelectorAsync(SelectorBtnAddNfAll);
            if (btnAddAll != null)
            {
                await btnAddAll.ClickAsync();
                await Task.Delay(2000, ct);
            }

            // Limpar campo de pesquisa (remover tags Select2)
            await LimparCampoPesquisaNfsAsync(ct);

            // Fechar modal
            var btnFinalizar = await _page.QuerySelectorAsync(SelectorBtnFinalizarNf);
            if (btnFinalizar != null)
            {
                await btnFinalizar.ClickAsync();
                await Task.Delay(1000, ct);
            }

            await logger.LogInfoAsync(LogEtapa.Preenchimento, "NFs processadas", $"Total: {chavesNf.Count}");
        }
        catch (Exception ex)
        {
            await logger.LogWarningAsync(LogEtapa.Preenchimento, "Erro NFs", ex.Message);
        }
    }

    /// <summary>
    /// Limpa o campo de pesquisa de NFs (remove tags Select2)
    /// </summary>
    private async Task LimparCampoPesquisaNfsAsync(CancellationToken ct)
    {
        if (_page == null) return;

        try
        {
            // Clicar no botao de filtros para ativar o Select2
            var btnFiltros = await _page.QuerySelectorAsync(SelectorBtnFiltrosNf);
            if (btnFiltros != null)
            {
                await btnFiltros.ClickAsync();
                await Task.Delay(300, ct);
            }

            // Remover todos os botoes X do campo de NF
            var xpath = "#s2id_fpnf_numero .select2-search-choice-close";
            var maxRemocoes = 50;

            for (var i = 0; i < maxRemocoes; i++)
            {
                var botaoX = await _page.QuerySelectorAsync(xpath);
                if (botaoX == null) break;

                await botaoX.ClickAsync();
                await Task.Delay(200, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Erro ao limpar campo de NFs");
        }
    }

    /// <summary>
    /// Processa a fila de agendamento
    /// </summary>
    private async Task<(bool sucesso, string mensagem)> ProcessarFilaAgendamentoAsync(DateTime dataAgendamento, CancellationToken ct)
    {
        if (_page == null) return (false, "Page nao inicializada");

        try
        {
            // Clicar na aba Fila de Agendamento
            var abaFila = await _page.QuerySelectorAsync(SelectorAbaFilaAgendamento);
            if (abaFila != null)
            {
                await abaFila.ClickAsync();
                await Task.Delay(2000, ct);
            }

            // Preencher data de lead time
            var dataFormatada = dataAgendamento.ToString("dd/MM/yyyy");
            await _page.EvaluateAsync($@"
                var element = document.getElementById('agendfila_fpes_dtagenda');
                if (element) {{ element.value = '{dataFormatada}'; }}
            ");
            await Task.Delay(500, ct);

            // Clicar em Docas Disponiveis
            var btnDocas = await _page.QuerySelectorAsync(SelectorBtnDocasDisponiveis);
            if (btnDocas != null)
            {
                await btnDocas.ClickAsync();
                await Task.Delay(3000, ct);
            }

            // Configurar handler para aceitar dialogs automaticamente
            _page.Dialog += async (_, dialog) =>
            {
                _logger.LogDebug("Dialog recebido: {Message}", dialog.Message);
                await dialog.AcceptAsync();
            };

            // Clicar em Continuar
            var btnContinuar = await _page.QuerySelectorAsync(SelectorBtnContinuarAgend);
            if (btnContinuar != null)
            {
                await btnContinuar.ClickAsync();
                await Task.Delay(3000, ct);
            }

            // Clicar em Confirmar
            var btnConfirmar = await _page.QuerySelectorAsync(SelectorBtnConfirmarAgend);
            if (btnConfirmar != null)
            {
                await btnConfirmar.ClickAsync();
                await Task.Delay(3000, ct);
            }

            _executionLogger?.IncrementPaginasNavegadas();
            return (true, "Fila processada com sucesso");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar fila de agendamento");
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// Extrai o numero do voucher da lista de agendamentos
    /// </summary>
    private async Task<string?> ExtrairVoucherAsync(string nomeFornecedor, List<string> chavesNf, CancellationToken ct)
    {
        if (_page == null) return null;

        try
        {
            await Task.Delay(2000, ct);

            // Buscar agendamentos do fornecedor
            var agendamentos = await _page.QuerySelectorAllAsync(SelectorListaAgendamento);

            foreach (var agendamento in agendamentos)
            {
                var texto = await agendamento.TextContentAsync();
                if (texto?.Contains(nomeFornecedor, StringComparison.OrdinalIgnoreCase) != true)
                    continue;

                // Clicar no agendamento
                await agendamento.ClickAsync();
                await Task.Delay(1500, ct);

                // Extrair numero do voucher
                var voucherElement = await _page.QuerySelectorAsync(SelectorVoucherNumero);
                if (voucherElement != null)
                {
                    var voucher = await voucherElement.TextContentAsync();
                    if (!string.IsNullOrEmpty(voucher))
                    {
                        _logger.LogInformation("Voucher extraido: {Voucher}", voucher.Trim());
                        return voucher.Trim();
                    }
                }

                // Verificar status
                var statusElement = await _page.QuerySelectorAsync(SelectorStatus);
                if (statusElement != null)
                {
                    var status = await statusElement.TextContentAsync();
                    _logger.LogDebug("Status do agendamento: {Status}", status);
                }

                // Fechar modal
                var btnFechar = await _page.QuerySelectorAsync(SelectorBtnFecharModalNf);
                if (btnFechar != null)
                {
                    await btnFechar.ClickAsync();
                    await Task.Delay(500, ct);
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao extrair voucher");
            return null;
        }
    }

    #endregion
}
