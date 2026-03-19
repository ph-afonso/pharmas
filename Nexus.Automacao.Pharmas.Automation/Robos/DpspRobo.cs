using System.Diagnostics;
using ClosedXML.Excel;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Automation.Robos;

/// <summary>
/// Robo para agendamento no portal DPSP (Drogaria Sao Paulo)
/// Portal: https://fiori.sap.dpsp.com.br/sap/bc/ui2/flp
/// Autenticacao: Microsoft Entra ID (Azure AD) - login em duas etapas
/// </summary>
public class DpspRobo : RoboBase
{
    private const string PortalUrl = "https://fiori.sap.dpsp.com.br/sap/bc/ui2/flp";

    #region Selectors

    // Login Microsoft Entra ID (duas etapas)
    private const string SelectorEmailInput = "#i0116";
    private const string SelectorSenhaInput = "#i0118";
    private const string SelectorBtnSubmit = "#idSIButton9";

    // Indicadores de erro no login Microsoft
    private const string SelectorLoginError = "#usernameError, #passwordError";

    // Indicador de que o login SSO foi concluido e redirecionou ao SAP Fiori
    private const string SelectorStaySignedIn = "#idSIButton9"; // Botao "Sim" na tela "Manter-se conectado?"
    private const string SelectorDontStaySignedIn = "#idBtn_Back"; // Botao "Nao" na tela "Manter-se conectado?"
    private const string SelectorKmsiDescription = "#KmsiBanner, #lightbox"; // Tela "Manter-se conectado?"

    // SAP Fiori Launchpad - Tile de Agendamento
    // IDs SAP sao dinamicos (__tile0, __tile1...), entao usamos seletor por texto/aria-label
    private const string SelectorTileAgendamento = "a.sapMGT[aria-label*='Agendamento']";

    // Tela de Agendamento - Campos do formulario
    private const string SelectorBtnUnidadeGerencial = "[id$='filterDSDOCKLOC-vhi']"; // Botao value help "Unidade gerencial de carga"

    private const string SelectorBtnFornecedor = "[id$='filterPARTNER-vhi']"; // Botao value help "Fornecedor"
    private const string SelectorBtnInicioFilterBar = "[id$='filterBar-btnGo']"; // Botao "Inicio" da tela principal (executar pesquisa)
    private const string SelectorBtnExportarPlanilha = "button.sapMBtn .sapMBtnGhost"; // Botao exportar planilha (icone download, ghost style)
    private const string SelectorBtnImportar = ".sapMBtnEmphasized bdi"; // Botao "Importar" (emphasized, texto "Importar")
    private const string SelectorBtnAgendar = "button.sapMBtnInverted:has(.sapMBtnAccept)"; // Botao "Agendar" — button invertido com span Accept
    private const string SelectorInputPeriodo = "input[id$='fieldsPERIODOSEL-inner']"; // Input do periodo de agendamento (DateRangeSelection)
    private const string SelectorBtnBuscarAgenda = "bdi:text-is('Buscar agenda')"; // Botao "Buscar agenda" — emphasized invertido com icone
    private const string SelectorComboTipoEntrega = "input[id$='fieldsTPENTREGA-inner']"; // ComboBox "Tipo de Entrega"
    private const string SelectorComboTipoCarga = "input[id$='fieldsTPCARGA-inner']"; // ComboBox "Tipo de Carga"

    // Dialog PopupAgenda (PlanningCalendar com slots de 15 min, navegacao < > por janelas de 6h)
    private const string SelectorPopupAgendaDialog = "[id$='PopupAgenda']"; // Dialog de agendamento de horario
    private const string SelectorPopupAgendaSlot = "[id$='PopupAgenda'] .sapUiCalendarApp:not(.sapUiCalendarAppDummy)"; // Slots de horario (15 min cada)
    private const string SelectorPopupAgendaSlotDescr = ".sapUiInvisibleText"; // Span com descricao "Hora de inicio/fim; Tipo X"
    private const string SelectorPopupAgendaNavPrev = "[id$='NavToolbar-PrevBtn']"; // Botao < (navegar para tras 6h)
    private const string SelectorPopupAgendaNavNext = "[id$='NavToolbar-NextBtn']"; // Botao > (navegar para frente 6h)
    private const string SelectorPopupAgendaTimeCells = "[id$='PopupAgenda'] .sapUiCalItem[data-sap-time]"; // Celulas de hora visiveis no TimesRow
    private const string SelectorPopupAgendaBtnCancelar = "[id$='PopupAgenda'] footer bdi:text-is('Cancelar')"; // Botao Cancelar do dialog

    // Dialog Value Help simples (SearchField + List) - usado para Unidade Gerencial
    private const string SelectorDialogSearchInput = ".sapMDialog .sapMSFI"; // Campo de pesquisa no dialog
    private const string SelectorDialogSearchBtn = ".sapMDialog .sapMSFS"; // Botao pesquisar no dialog
    private const string SelectorDialogListItem = ".sapMDialog .sapMSLI"; // Itens da lista no dialog

    // Dialog Value Help avancado (SmartFilterBar + sapUiTable) - usado para Fornecedor
    // Labels com IDs semanticos estaveis: filterItem-__basic-NameOrg1 (Nome 1), filterItem-__basic-Stcd1 (Nr ID fiscal)
    private const string SelectorSmartDialogLabelNome = ".compValueHelpDialog label[id$='filterItem-__basic-NameOrg1']"; // Label "Nome 1"
    private const string SelectorSmartDialogLabelCnpj = ".compValueHelpDialog label[id$='filterItem-__basic-Stcd1']"; // Label "Nr ID fiscal"
    private const string SelectorSmartDialogBtnInicio = ".compValueHelpDialog [id$='btnGo']"; // Botao "Inicio" (pesquisar)
    private const string SelectorSmartDialogTableRow = ".compValueHelpDialog tr.sapUiTableContentRow:not(.sapUiTableRowHidden)"; // Linhas visiveis da tabela
    private const string SelectorSmartDialogBtnCancel = ".compValueHelpDialog [id$='-cancel']"; // Botao Cancelar

    #endregion

    public override string RoboTipo => "DPSP";

    private readonly INfeProdutoRepository _nfeProdutoRepository;

    public DpspRobo(ILogger<DpspRobo> logger, ScreenshotManager screenshotManager, INfeProdutoRepository nfeProdutoRepository)
        : base(logger, screenshotManager)
    {
        _nfeProdutoRepository = nfeProdutoRepository;
    }

    protected override async Task<bool> PreencherCredenciaisAsync(string usuario, string senha, CancellationToken ct)
    {
        if (_page == null) return false;

        try
        {
            // === Etapa 1: Preencher email e clicar em "Avancar" ===
            _logger.LogInformation("DPSP Login - Etapa 1: Aguardando campo de email");
            await _page.WaitForSelectorAsync(SelectorEmailInput, new PageWaitForSelectorOptions { Timeout = 30000 });

            await _page.FillAsync(SelectorEmailInput, usuario);
            _logger.LogDebug("DPSP Login - Email preenchido: {Email}", usuario);

            await _page.ClickAsync(SelectorBtnSubmit);
            _logger.LogDebug("DPSP Login - Botao 'Avancar' clicado");

            // Aguardar transicao para pagina de senha (a pagina Microsoft faz animacao de slide)
            await _page.WaitForSelectorAsync(SelectorSenhaInput, new PageWaitForSelectorOptions { Timeout = 30000 });
            await Task.Delay(1000, ct); // Aguardar animacao de transicao

            // === Etapa 2: Preencher senha e clicar em "Entrar" ===
            _logger.LogInformation("DPSP Login - Etapa 2: Preenchendo senha");
            await _page.FillAsync(SelectorSenhaInput, senha);
            await _page.ClickAsync(SelectorBtnSubmit);
            _logger.LogDebug("DPSP Login - Botao 'Entrar' clicado");

            // Aguardar resposta do servidor de autenticacao
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Task.Delay(3000, ct);

            // === Etapa 3: Tratar tela "Manter-se conectado?" (KMSI) se aparecer ===
            await TratarTelaManterConectadoAsync(ct);

            // === Validacao: Verificar se saiu do login Microsoft ===
            var currentUrl = _page.Url;
            var loginBemSucedido = !currentUrl.Contains("login.microsoftonline.com", StringComparison.OrdinalIgnoreCase)
                               && !currentUrl.Contains("login.live.com", StringComparison.OrdinalIgnoreCase);

            if (loginBemSucedido)
            {
                _logger.LogInformation("DPSP Login - Autenticacao concluida com sucesso. URL: {Url}", currentUrl);
            }
            else
            {
                // Verificar se ha mensagem de erro visivel
                var errorElement = await _page.QuerySelectorAsync(SelectorLoginError);
                if (errorElement != null)
                {
                    var errorText = await errorElement.TextContentAsync();
                    _logger.LogError("DPSP Login - Erro de autenticacao: {Erro}", errorText);
                }
                else
                {
                    _logger.LogError("DPSP Login - Nao redirecionou apos autenticacao. URL: {Url}", currentUrl);
                }
            }

            return loginBemSucedido;
        }
        catch (TimeoutException ex)
        {
            _logger.LogError(ex, "DPSP Login - Timeout aguardando elemento. Possivel credencial invalida ou portal indisponivel");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DPSP Login - Falha inesperada ao preencher credenciais");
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
            // Validacoes iniciais
            if (_config == null)
                return RoboExecutionResult.Failure("Configuracao nao inicializada", "ConfigurationException", false);

            if (solicitacao.Items == null || !solicitacao.Items.Any())
                return RoboExecutionResult.Failure("Nenhum item na solicitacao", "ValidationException", false);

            // Etapa 1: Login via Microsoft Entra ID
            await logger.LogInfoAsync(LogEtapa.Login, "Iniciando", $"Acessando {PortalUrl} (SSO Microsoft)");

            var loginSuccess = await ExecutarLoginAsync(PortalUrl, _config.DsUsuarioPortal!, _config.DsSenhaPortal!, ct);

            if (!loginSuccess)
            {
                await CaptureScreenshotAsync("01_login_falha", true);
                return RoboExecutionResult.Failure("Falha no login SSO Microsoft", "LoginException", true);
            }

            await CaptureScreenshotAsync("01_login_sucesso");

            // Aguardar carregamento completo do SAP Fiori Launchpad
            await AguardarCarregamentoFioriAsync(ct);
            await CaptureScreenshotAsync("02_fiori_launchpad");

            // Etapa 2: Clicar no tile "Agendamento" para acessar a tela
            await logger.LogInfoAsync(LogEtapa.Navegacao, "Tile Agendamento", "Clicando no tile Agendamento no Fiori Launchpad");
            await NavegarParaAgendamentoAsync(ct);
            await CaptureScreenshotAsync("03_tela_agendamento");

            // Etapa 3: Selecionar "Unidade gerencial de carga" (DS_CD_DESTINO da solicitacao)
            var cdDestino = solicitacao.DsCdDestino ?? _config.DsCdPadrao ?? string.Empty;
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Unidade Gerencial", $"Selecionando unidade: {cdDestino}");
            await AbrirUnidadeGerencialAsync(ct);
            await SelecionarItemDialogAsync(cdDestino, "Unidade Gerencial", ct);
            await CaptureScreenshotAsync("04_unidade_gerencial_selecionada");

            // Etapa 4: Selecionar Fornecedor (usa SmartValueHelpDialog com FilterBar)
            var fornecedor = solicitacao.Items?.FirstOrDefault()?.DsFornecedor
                          ?? _config.DsCnpjFilial
                          ?? string.Empty;
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Fornecedor", $"Selecionando fornecedor: {fornecedor}");
            await AbrirFornecedorAsync(ct);
            await SelecionarFornecedorDialogAsync(fornecedor, ct);
            await CaptureScreenshotAsync("05_fornecedor_selecionado");

            // Etapa 5: Clicar no botao "Inicio" da FilterBar principal para pesquisar
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Pesquisar", "Clicando em Inicio na FilterBar principal");
            await ClicarInicioFilterBarAsync(ct);
            await CaptureScreenshotAsync("06_pesquisa_executada");

            // Etapa 6: Exportar planilha da tabela de resultados
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Exportar", "Exportando planilha do portal");
            var planilhaPath = await ExportarPlanilhaAsync(ct);
            await CaptureScreenshotAsync("07_planilha_exportada");

            // Etapa 7: Processar planilha - match EAN NF-e x planilha, preencher Qtd.Sel. (UMA)
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Processar Planilha",
                $"Cruzando {solicitacao.Items!.Count} NF-e(s) com planilha exportada");
            var planilhaProcessada = await ProcessarPlanilhaAsync(planilhaPath, solicitacao.Items!, ct);

            // Etapa 8: Importar planilha processada de volta ao portal
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Importar", "Enviando planilha atualizada ao portal");
            await ImportarPlanilhaAsync(planilhaProcessada, ct);
            await CaptureScreenshotAsync("08_planilha_importada");

            // Etapa 9: Clicar em "Agendar" para confirmar o agendamento
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Agendar", "Clicando no botao Agendar");
            await ClicarAgendarAsync(ct);
            await CaptureScreenshotAsync("09_agendamento_confirmado");

            // Etapa 10: Validar e ajustar periodo de agendamento para a data solicitada
            await logger.LogInfoAsync(LogEtapa.Validacao, "Periodo",
                $"Validando periodo para data solicitada: {solicitacao.DtAgendamentoSolicitado:dd/MM/yyyy}");
            await ValidarEAjustarPeriodoAsync(solicitacao.DtAgendamentoSolicitado, ct);
            await CaptureScreenshotAsync("10_periodo_ajustado");

            // Etapa 11: Clicar em "Buscar agenda" para consultar horarios disponiveis
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Buscar Agenda", "Clicando no botao Buscar agenda");
            await ClicarBuscarAgendaAsync(ct);
            await CaptureScreenshotAsync("11_buscar_agenda");

            // Etapa 12: Selecionar horario no PlanningCalendar (PopupAgenda)
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Horario",
                $"Selecionando horario na agenda para {solicitacao.DtAgendamentoSolicitado:dd/MM/yyyy HH:mm}");
            await SelecionarHorarioAgendaAsync(solicitacao.DtAgendamentoSolicitado, ct);
            await CaptureScreenshotAsync("12_horario_selecionado");

            // Etapa 13: Selecionar Tipo de Entrega = DIRETA
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Tipo Entrega", "Selecionando tipo de entrega: DIRETA");
            await SelecionarTipoEntregaAsync(ct);
            await CaptureScreenshotAsync("13_tipo_entrega_selecionado");

            // Etapa 14: Preencher Tipo de Carga = DEDICADA
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Tipo Carga", "Preenchendo tipo de carga: DEDICADA");
            await SelecionarTipoCargaAsync(ct);
            await CaptureScreenshotAsync("14_tipo_carga_selecionado");

            // Etapa 15: Clicar em "Criar Agendamento" para finalizar
            await logger.LogInfoAsync(LogEtapa.Preenchimento, "Criar Agendamento", "Clicando no botao Criar Agendamento");
            var protocoloExtraido = await ClicarCriarAgendamentoAsync(ct);

            sw.Stop();

            var protocolo = protocoloExtraido ?? $"DPSP-{solicitacao.CodAgendamentoSolicitacao}-{DateTime.Now:yyyyMMddHHmmss}";
            await logger.LogInfoAsync(LogEtapa.Finalizacao, "Sucesso", $"Agendamento concluido em {sw.ElapsedMilliseconds}ms.");

            return RoboExecutionResult.Success(
                protocolo,
                "Provisório",
                solicitacao.DtAgendamentoSolicitado);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "Erro inesperado na execucao do robo DPSP");

            var screenshot = await CaptureScreenshotAsync("erro_geral", true);
            await logger.LogErrorAsync(LogEtapa.Erro, "Excecao", ex, screenshot);

            return RoboExecutionResult.FromException(ex, true);
        }
    }

    #region Metodos de Processo

    /// <summary>
    /// Trata a tela "Manter-se conectado?" (KMSI - Keep Me Signed In)
    /// que o Microsoft Entra ID exibe apos autenticacao bem-sucedida.
    /// Clica em "Sim" para manter a sessao.
    /// </summary>
    private async Task TratarTelaManterConectadoAsync(CancellationToken ct)
    {
        if (_page == null) return;

        try
        {
            // Verificar se a tela KMSI apareceu (timeout curto, pois pode nao aparecer)
            var kmsiElement = await _page.QuerySelectorAsync(SelectorKmsiDescription);
            if (kmsiElement != null)
            {
                _logger.LogDebug("DPSP Login - Tela 'Manter-se conectado?' detectada, clicando em 'Sim'");
                await _page.ClickAsync(SelectorStaySignedIn);
                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Task.Delay(3000, ct);
            }
        }
        catch (Exception ex)
        {
            // Nao e critico - se nao aparecer, segue normalmente
            _logger.LogDebug(ex, "DPSP Login - Tela KMSI nao detectada ou ja passou");
        }
    }

    /// <summary>
    /// Abre o dialog de Value Help do campo "Unidade gerencial de carga" (DSDOCKLOC).
    /// O seletor usa sufixo de ID pois o prefixo (__xmlview0--) pode variar.
    /// </summary>
    private async Task AbrirUnidadeGerencialAsync(CancellationToken ct)
    {
        if (_page == null) return;

        _logger.LogInformation("DPSP - Aguardando botao 'Unidade gerencial de carga'");
        await _page.WaitForSelectorAsync(SelectorBtnUnidadeGerencial, new PageWaitForSelectorOptions { Timeout = 30000 });

        await _page.ClickAsync(SelectorBtnUnidadeGerencial);
        _logger.LogDebug("DPSP - Botao Value Help 'Unidade gerencial de carga' clicado");

        // Aguardar o dialog de selecao abrir (SAP carrega via OData)
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(3000, ct);

        _logger.LogInformation("DPSP - Dialog de Unidade gerencial aberto");
    }

    /// <summary>
    /// Abre o dialog Value Help do campo "Fornecedor" (PARTNER).
    /// </summary>
    private async Task AbrirFornecedorAsync(CancellationToken ct)
    {
        if (_page == null) return;

        _logger.LogInformation("DPSP - Aguardando botao 'Fornecedor'");
        await _page.WaitForSelectorAsync(SelectorBtnFornecedor, new PageWaitForSelectorOptions { Timeout = 30000 });

        await _page.ClickAsync(SelectorBtnFornecedor);
        _logger.LogDebug("DPSP - Botao Value Help 'Fornecedor' clicado");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(3000, ct);

        _logger.LogInformation("DPSP - Dialog de Fornecedor aberto");
    }

    /// <summary>
    /// Clica no botao "Inicio" da FilterBar principal da tela de agendamento.
    /// Apos selecionar Unidade Gerencial e Fornecedor, este botao executa a pesquisa
    /// e carrega os dados na tela para preenchimento do agendamento.
    /// </summary>
    private async Task ClicarInicioFilterBarAsync(CancellationToken ct)
    {
        if (_page == null) return;

        _logger.LogInformation("DPSP - Aguardando botao 'Inicio' da FilterBar principal");
        await _page.WaitForSelectorAsync(SelectorBtnInicioFilterBar, new PageWaitForSelectorOptions { Timeout = 15000 });

        await _page.ClickAsync(SelectorBtnInicioFilterBar);
        _logger.LogDebug("DPSP - Botao 'Inicio' da FilterBar clicado");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(5000, ct); // Aguardar carregamento dos dados OData

        _executionLogger?.IncrementPaginasNavegadas();
        _logger.LogInformation("DPSP - Pesquisa executada, dados carregados");
    }

    /// <summary>
    /// Preenche o campo de periodo com a data exata solicitada (inicio=fim=data).
    /// </summary>
    private async Task ValidarEAjustarPeriodoAsync(DateTime? dtAgendamentoSolicitado, CancellationToken ct)
    {
        if (_page == null) return;

        if (dtAgendamentoSolicitado == null)
        {
            _logger.LogWarning("DPSP - Data de agendamento nao informada, mantendo periodo do portal");
            return;
        }

        var dataFormatada = dtAgendamentoSolicitado.Value.ToString("dd/MM/yyyy");
        var novoValor = $"{dataFormatada} - {dataFormatada}";

        var inputPeriodo = _page.Locator(SelectorInputPeriodo);
        await inputPeriodo.WaitForAsync(new LocatorWaitForOptions { Timeout = 10000 });

        await inputPeriodo.ClickAsync(new LocatorClickOptions { ClickCount = 3 });
        await inputPeriodo.FillAsync(novoValor);
        await inputPeriodo.PressAsync("Enter");
        await Task.Delay(2000, ct);

        _logger.LogInformation("DPSP - Periodo preenchido: {Periodo}", novoValor);
    }

    /// <summary>
    /// Clica no botao "Agendar" (estilo Accept/verde invertido) para confirmar o agendamento.
    /// </summary>
    private async Task ClicarAgendarAsync(CancellationToken ct)
    {
        if (_page == null) return;

        _logger.LogInformation("DPSP - Aguardando botao 'Agendar'");

        // Localizar o botao via bdi com texto "Agendar" e subir ao button pai
        var btnAgendar = _page.Locator("bdi:text-is('Agendar')").Locator("xpath=ancestor::button").First;
        await btnAgendar.WaitForAsync(new LocatorWaitForOptions { Timeout = 15000 });
        _logger.LogInformation("DPSP - Botao 'Agendar' encontrado");

        await btnAgendar.ScrollIntoViewIfNeededAsync();
        await Task.Delay(500, ct);

        await btnAgendar.ClickAsync(new LocatorClickOptions { Force = true });
        _logger.LogInformation("DPSP - Botao 'Agendar' clicado");

        await Task.Delay(5000, ct);

        _executionLogger?.IncrementPaginasNavegadas();
        _logger.LogInformation("DPSP - Agendamento processado, pagina atual: {Url}", _page.Url);
    }

    /// <summary>
    /// Clica no botao "Buscar agenda" (emphasized invertido com icone) para consultar
    /// os horarios disponiveis apos definir o periodo de agendamento.
    /// </summary>
    private async Task ClicarBuscarAgendaAsync(CancellationToken ct)
    {
        if (_page == null) return;

        _logger.LogInformation("DPSP - Aguardando botao 'Buscar agenda'");

        var btnBuscarAgenda = _page.Locator(SelectorBtnBuscarAgenda).Locator("xpath=ancestor::button").First;
        await btnBuscarAgenda.WaitForAsync(new LocatorWaitForOptions { Timeout = 15000 });
        _logger.LogInformation("DPSP - Botao 'Buscar agenda' encontrado");

        await btnBuscarAgenda.ScrollIntoViewIfNeededAsync();
        await Task.Delay(500, ct);

        await btnBuscarAgenda.ClickAsync(new LocatorClickOptions { Force = true });
        _logger.LogInformation("DPSP - Botao 'Buscar agenda' clicado");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(5000, ct);

        _executionLogger?.IncrementPaginasNavegadas();
        _logger.LogInformation("DPSP - Busca de agenda concluida");
    }

    /// <summary>
    /// Aguarda o dialog PopupAgenda (PlanningCalendar) abrir, navega com &lt; &gt; ate a janela
    /// de 6h que contem o horario solicitado, e clica no slot EXATO (15 min).
    /// Clica no slot mesmo que esteja indisponivel (vermelho). Loga a lista de horarios
    /// disponiveis e indisponiveis para rastreabilidade.
    /// Tipo disponivel (azul) = sapUiCalendarAppType06. Outros tipos = indisponivel (vermelho).
    /// </summary>
    private async Task SelecionarHorarioAgendaAsync(DateTime? dtAgendamentoSolicitado, CancellationToken ct)
    {
        if (_page == null) return;

        if (dtAgendamentoSolicitado == null)
            throw new InvalidOperationException("Data/hora de agendamento nao informada");

        _logger.LogInformation("DPSP - Aguardando dialog PopupAgenda (PlanningCalendar)");
        await _page.WaitForSelectorAsync(SelectorPopupAgendaDialog, new PageWaitForSelectorOptions { Timeout = 15000 });
        await Task.Delay(2000, ct);

        var horaAlvo = dtAgendamentoSolicitado.Value.Hour;
        var minutoAlvo = (dtAgendamentoSolicitado.Value.Minute / 15) * 15; // Arredondar para slot de 15 min

        _logger.LogInformation("DPSP - Horario alvo: {Hora}:{Minuto:D2}", horaAlvo, minutoAlvo);

        // === Fase 1: Coletar TODOS os horarios do dia (00:00 ate 23:45) navegando pelas 4 janelas de 6h ===
        var horariosDoDia = new List<string>();

        // Navegar ate a janela 00:00-06:00 primeiro
        await NavegarParaJanelaHorarioAsync(0, ct);

        for (var janela = 0; janela < 4; janela++)
        {
            if (janela > 0)
            {
                await _page.ClickAsync(SelectorPopupAgendaNavNext);
                await Task.Delay(1500, ct);
            }

            var slots = await _page.QuerySelectorAllAsync(SelectorPopupAgendaSlot);

            foreach (var slot in slots)
            {
                var descrElement = await slot.QuerySelectorAsync(SelectorPopupAgendaSlotDescr);
                var descricao = descrElement != null ? await descrElement.TextContentAsync() : string.Empty;
                var horaSlot = ExtrairHoraDeDescricao(descricao ?? string.Empty);
                if (horaSlot == null) continue;

                horariosDoDia.Add($"{horaSlot.Value.Hours:D2}:{horaSlot.Value.Minutes:D2}");
            }
        }

        _logger.LogInformation("DPSP - Horarios disponiveis no dia (00:00-23:45): {Horarios}", string.Join(", ", horariosDoDia));

        // === Fase 2: Navegar ate a janela do horario alvo e clicar no slot ===
        await NavegarParaJanelaHorarioAsync(horaAlvo, ct);

        var slotsAlvo = await _page.QuerySelectorAllAsync(SelectorPopupAgendaSlot);
        IElementHandle? slotAlvo = null;

        foreach (var slot in slotsAlvo)
        {
            var descrElement = await slot.QuerySelectorAsync(SelectorPopupAgendaSlotDescr);
            var descricao = descrElement != null ? await descrElement.TextContentAsync() : string.Empty;
            var horaSlot = ExtrairHoraDeDescricao(descricao ?? string.Empty);
            if (horaSlot == null) continue;

            if (horaSlot.Value.Hours == horaAlvo && horaSlot.Value.Minutes == minutoAlvo)
            {
                slotAlvo = slot;
                break;
            }
        }

        if (slotAlvo != null)
        {
            _logger.LogInformation("DPSP - Clicando no slot {Hora}:{Minuto:D2}", horaAlvo, minutoAlvo);
            await slotAlvo.ClickAsync();
            await Task.Delay(3000, ct);

            _executionLogger?.IncrementPaginasNavegadas();
            _logger.LogInformation("DPSP - Horario {Hora}:{Minuto:D2} selecionado com sucesso", horaAlvo, minutoAlvo);
            return;
        }

        // Horario nao encontrado -> reportar todos os horarios do dia
        var mensagem = $"Horario {horaAlvo:D2}:{minutoAlvo:D2} nao encontrado na agenda. " +
            $"Horarios disponiveis: [{string.Join(", ", horariosDoDia)}].";

        _logger.LogWarning("DPSP - {Mensagem}", mensagem);
        throw new InvalidOperationException(mensagem);
    }

    /// <summary>
    /// Navega o PlanningCalendar com os botoes &lt; &gt; ate que a janela de 6h visivel
    /// contenha a hora alvo. Le data-sap-time das celulas visiveis para determinar posicao atual.
    /// Cada clique em &lt; ou &gt; avanca/retrocede 6 horas.
    /// </summary>
    private async Task NavegarParaJanelaHorarioAsync(int horaAlvo, CancellationToken ct)
    {
        if (_page == null) return;

        const int tamanhoJanela = 6; // PlanningCalendar mostra 6 horas por vez
        const int maxCliques = 4;    // Maximo 4 cliques (24h / 6h = 4 janelas)

        for (var tentativa = 0; tentativa < maxCliques; tentativa++)
        {
            // Ler as celulas de hora visiveis para determinar a janela atual
            var timeCells = await _page.QuerySelectorAllAsync(SelectorPopupAgendaTimeCells);
            if (timeCells.Count == 0)
            {
                _logger.LogWarning("DPSP - Nenhuma celula de hora visivel no PlanningCalendar");
                return;
            }

            // Extrair hora da primeira celula: data-sap-time="YYYYMMDDHHMM" -> HH nos chars [8..10]
            var primeiroSapTime = await timeCells[0].GetAttributeAsync("data-sap-time") ?? string.Empty;
            if (primeiroSapTime.Length < 12) return;

            var horaInicio = int.Parse(primeiroSapTime.Substring(8, 2));
            var horaFim = horaInicio + tamanhoJanela; // exclusivo

            _logger.LogDebug("DPSP - Janela visivel: {Inicio}:00 - {Fim}:00 | Alvo: {Alvo}:00",
                horaInicio, horaFim, horaAlvo);

            // Verificar se a hora alvo esta na janela visivel
            if (horaAlvo >= horaInicio && horaAlvo < horaFim)
            {
                _logger.LogInformation("DPSP - Horario {Hora}:00 esta na janela visivel ({Inicio}-{Fim})",
                    horaAlvo, horaInicio, horaFim);
                return; // Ja esta na janela correta
            }

            // Navegar para frente ou para tras
            if (horaAlvo >= horaFim)
            {
                _logger.LogDebug("DPSP - Clicando > (avancar 6h)");
                await _page.ClickAsync(SelectorPopupAgendaNavNext);
            }
            else
            {
                _logger.LogDebug("DPSP - Clicando < (retroceder 6h)");
                await _page.ClickAsync(SelectorPopupAgendaNavPrev);
            }

            await Task.Delay(1500, ct); // Aguardar animacao e carregamento dos novos slots
        }

        _logger.LogWarning("DPSP - Nao foi possivel navegar ate a hora {Hora} apos {Max} tentativas", horaAlvo, maxCliques);
    }

    /// <summary>
    /// Extrai o TimeSpan da hora de inicio a partir da descricao invisivel do slot.
    /// Formato: "Hora de início: ... at HH:mm:ss; Hora do fim: ... at HH:mm:ss; Tipo X"
    /// Retorna apenas a primeira ocorrencia (hora de inicio).
    /// </summary>
    private static TimeSpan? ExtrairHoraDeDescricao(string descricao)
    {
        var match = System.Text.RegularExpressions.Regex.Match(descricao, @"at (\d{2}:\d{2}:\d{2})");
        if (match.Success && TimeSpan.TryParse(match.Groups[1].Value, out var hora))
            return hora;

        return null;
    }

    /// <summary>
    /// Digita "DIRETA" no ComboBox Tipo de Entrega (fieldsTPENTREGA).
    /// </summary>
    private async Task SelecionarTipoEntregaAsync(CancellationToken ct)
    {
        if (_page == null) return;

        await _page.WaitForSelectorAsync(SelectorComboTipoEntrega, new PageWaitForSelectorOptions { Timeout = 10000 });
        await _page.FillAsync(SelectorComboTipoEntrega, "DIRETA");
        _logger.LogInformation("DPSP - Tipo de Entrega preenchido: DIRETA");
        await Task.Delay(1000, ct);
    }

    /// <summary>
    /// Digita "DEDICADA" no ComboBox Tipo de Carga (fieldsTPCARGA).
    /// </summary>
    private async Task SelecionarTipoCargaAsync(CancellationToken ct)
    {
        if (_page == null) return;

        await _page.WaitForSelectorAsync(SelectorComboTipoCarga, new PageWaitForSelectorOptions { Timeout = 10000 });
        await _page.FillAsync(SelectorComboTipoCarga, "DEDICADA");
        _logger.LogInformation("DPSP - Tipo de Carga preenchido: DEDICADA");
        await Task.Delay(1000, ct);
    }

    /// <summary>
    /// Clica no botao "Criar Agendamento" (Accept invertido) para finalizar o processo.
    /// Aguarda o dialog de sucesso, extrai o numero do protocolo e retorna.
    /// </summary>
    private async Task<string?> ClicarCriarAgendamentoAsync(CancellationToken ct)
    {
        if (_page == null) return null;

        var btn = _page.Locator("bdi:text-is('Criar Agendamento')").Locator("xpath=ancestor::button").First;
        await btn.WaitForAsync(new LocatorWaitForOptions { Timeout = 15000 });
        await btn.ScrollIntoViewIfNeededAsync();
        await Task.Delay(500, ct);
        await btn.ClickAsync(new LocatorClickOptions { Force = true });
        _logger.LogInformation("DPSP - Botao 'Criar Agendamento' clicado");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(5000, ct);

        _executionLogger?.IncrementPaginasNavegadas();

        // Aguardar dialog de sucesso do SAP Fiori
        string? protocolo = null;
        try
        {
            var dialogSucesso = _page.Locator(".sapMDialogSuccess");
            await dialogSucesso.WaitForAsync(new LocatorWaitForOptions { Timeout = 15000 });
            _logger.LogInformation("DPSP - Dialog de sucesso exibido");

            // Extrair texto da mensagem (ex: "Agendamento 0900007935 criado com sucesso")
            var mensagemElement = dialogSucesso.Locator(".sapMFT").First;
            var mensagemTexto = await mensagemElement.TextContentAsync();
            _logger.LogInformation("DPSP - Mensagem do dialog: {Mensagem}", mensagemTexto);

            if (!string.IsNullOrEmpty(mensagemTexto))
            {
                var match = System.Text.RegularExpressions.Regex.Match(mensagemTexto, @"\d{10}");
                if (match.Success)
                {
                    protocolo = match.Value;
                    _logger.LogInformation("DPSP - Protocolo extraido: {Protocolo}", protocolo);
                }
                else
                {
                    _logger.LogWarning("DPSP - Nao foi possivel extrair protocolo da mensagem: {Mensagem}", mensagemTexto);
                }
            }

            // Capturar screenshot com o dialog de sucesso visivel
            await CaptureScreenshotAsync("15_agendamento_criado");

            // Fechar o dialog clicando em "Fechar"
            var btnFechar = dialogSucesso.Locator("bdi:text-is('Fechar')").Locator("xpath=ancestor::button").First;
            await btnFechar.ClickAsync();
            _logger.LogDebug("DPSP - Dialog de sucesso fechado");
            await Task.Delay(1000, ct);
        }
        catch (TimeoutException)
        {
            _logger.LogWarning("DPSP - Dialog de sucesso nao apareceu no tempo esperado");
        }

        return protocolo;
    }

    /// <summary>
    /// Clica no botao de exportar planilha (icone download, estilo ghost) na toolbar da tabela.
    /// Aguarda o download do arquivo gerado pelo SAP.
    /// </summary>
    private async Task<string> ExportarPlanilhaAsync(CancellationToken ct)
    {
        if (_page == null) return string.Empty;

        _logger.LogInformation("DPSP - Aguardando botao de exportar planilha");
        await _page.WaitForSelectorAsync(SelectorBtnExportarPlanilha, new PageWaitForSelectorOptions { Timeout = 15000 });

        // Iniciar espera pelo download ANTES de clicar no botao
        var downloadTask = _page.WaitForDownloadAsync();
        await _page.ClickAsync(SelectorBtnExportarPlanilha);
        _logger.LogDebug("DPSP - Botao exportar clicado, aguardando download...");

        var download = await downloadTask;
        var suggestedFilename = download.SuggestedFilename;

        // Salvar na pasta de screenshots da execucao
        var downloadPath = Path.Combine(_screenshotBasePath ?? Path.GetTempPath(), suggestedFilename);
        await download.SaveAsAsync(downloadPath);

        _logger.LogInformation("DPSP - Planilha exportada: {Arquivo} ({Path})", suggestedFilename, downloadPath);
        return downloadPath;
    }

    /// <summary>
    /// Clica no botao "Importar", aguarda o dialog de Upload, seta o arquivo
    /// via SetInputFilesAsync e dispara o evento change via jQuery (SAP usa jQuery internamente).
    /// </summary>
    private async Task ImportarPlanilhaAsync(string caminhoArquivo, CancellationToken ct)
    {
        if (_page == null || string.IsNullOrEmpty(caminhoArquivo)) return;

        // Passo 1: Clicar em Importar
        _logger.LogInformation("DPSP - Clicando no botao 'Importar'");
        var btnImportar = await _page.Locator(SelectorBtnImportar).Filter(new() { HasText = "Importar" }).First.ElementHandleAsync();
        if (btnImportar != null)
            await btnImportar.ClickAsync();
        else
            await _page.ClickAsync(".sapMBtnEmphasized");

        await Task.Delay(3000, ct);

        // Passo 2: Aguardar dialog abrir — usar seletor generico do dialog (nao do file input)
        _logger.LogDebug("DPSP - Aguardando dialog de Upload...");
        await _page.WaitForSelectorAsync(".sapMDialog .sapUiFup", new PageWaitForSelectorOptions { Timeout = 10000 });
        _logger.LogInformation("DPSP - Dialog de Upload aberto");

        // Passo 3: Setar arquivo via Playwright SetInputFilesAsync no input nativo
        // O Playwright seta input.files e dispara o evento change automaticamente,
        // que o SAP FileUploader detecta e processa o arquivo.
        var fileInputSelector = ".sapUiFup input[type='file']";
        await _page.SetInputFilesAsync(fileInputSelector, caminhoArquivo);
        _logger.LogInformation("DPSP - Arquivo enviado via SetInputFilesAsync: {Arquivo}", Path.GetFileName(caminhoArquivo));

        // Dialog fecha automaticamente apos upload — aguardar dialog sumir e pagina estabilizar
        await _page.WaitForSelectorAsync(".sapMDialog", new PageWaitForSelectorOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = 15000
        });
        _logger.LogInformation("DPSP - Dialog de upload fechou");
        await Task.Delay(3000, ct);

        _executionLogger?.IncrementPaginasNavegadas();
        _logger.LogInformation("DPSP - Planilha importada com sucesso");
    }

    /// <summary>
    /// Processa a planilha exportada do SAP: busca produtos nas NF-es (via XML do Newsitex),
    /// faz match por EAN e preenche a coluna "Qtd.Sel. (UMA)" com a quantidade de cada produto.
    /// Retorna o caminho do arquivo atualizado.
    /// </summary>
    private async Task<string> ProcessarPlanilhaAsync(string caminhoArquivo, List<AgendamentoItemResponse> items, CancellationToken ct)
    {
        _logger.LogInformation("DPSP - Processando planilha: {Arquivo}", caminhoArquivo);

        var chavesNfe = items
            .Where(i => !string.IsNullOrEmpty(i.DsChaveNfe))
            .Select(i => i.DsChaveNfe)
            .Distinct()
            .ToList();

        if (chavesNfe.Count == 0)
        {
            _logger.LogWarning("DPSP - Nenhuma chave NF-e encontrada nos itens");
            return caminhoArquivo;
        }

        _logger.LogInformation("DPSP - Buscando produtos de {Count} NF-e(s) no Newsitex", chavesNfe.Count);
        var produtosNfe = (await _nfeProdutoRepository.GetProdutosByChavesNfeAsync(chavesNfe)).ToList();
        _logger.LogInformation("DPSP - {Count} produtos encontrados nas NF-es", produtosNfe.Count);

        if (produtosNfe.Count == 0)
        {
            _logger.LogWarning("DPSP - Nenhum produto encontrado nos XMLs das NF-es");
            return caminhoArquivo;
        }

        // Montar dicionario EAN -> Quantidade
        var qtdPorEan = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var produto in produtosNfe)
        {
            if (string.IsNullOrWhiteSpace(produto.Ean) || produto.Ean == "SEM GTIN")
                continue;

            var eanNormalizado = produto.Ean.TrimStart('0');
            if (string.IsNullOrEmpty(eanNormalizado)) continue;

            if (qtdPorEan.ContainsKey(eanNormalizado))
                qtdPorEan[eanNormalizado] += produto.Quantidade;
            else
                qtdPorEan[eanNormalizado] = produto.Quantidade;
        }

        _logger.LogInformation("DPSP - {Count} EANs distintos mapeados", qtdPorEan.Count);

        // Preencher planilha com ClosedXML
        const int colunaEan = 9;       // Coluna I = EAN
        const int colunaQtdSel = 20;   // Coluna T = Qtd.Sel. (UMA)

        using var workbook = new XLWorkbook(caminhoArquivo);
        var ws = workbook.Worksheet(1);
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

        var preenchidos = 0;
        var naoEncontrados = 0;

        for (var row = 2; row <= lastRow; row++)
        {
            var eanPlanilha = ws.Cell(row, colunaEan).GetString().Trim();
            if (string.IsNullOrEmpty(eanPlanilha)) continue;

            var eanNorm = eanPlanilha.TrimStart('0');
            if (string.IsNullOrEmpty(eanNorm)) continue;

            if (qtdPorEan.TryGetValue(eanNorm, out var quantidade))
            {
                ws.Cell(row, colunaQtdSel).Value = quantidade;
                preenchidos++;
            }
            else
            {
                naoEncontrados++;
            }
        }

        workbook.Save();

        _logger.LogInformation("DPSP - Planilha processada: {Preenchidos} preenchidos, {NaoEncontrados} sem match de {Total} linhas",
            preenchidos, naoEncontrados, lastRow - 1);

        return caminhoArquivo;
    }

    /// <summary>
    /// Pesquisa e seleciona um item em um dialog Value Help SAP generico.
    /// Funciona para Unidade Gerencial, Fornecedor, ou qualquer dialog com SearchField + List.
    /// </summary>
    private async Task SelecionarItemDialogAsync(string valorPesquisa, string nomeCampo, CancellationToken ct)
    {
        if (_page == null || string.IsNullOrEmpty(valorPesquisa)) return;

        _logger.LogInformation("DPSP - Pesquisando {Campo}: {Valor}", nomeCampo, valorPesquisa);
        await _page.WaitForSelectorAsync(SelectorDialogSearchInput, new PageWaitForSelectorOptions { Timeout = 10000 });

        await _page.FillAsync(SelectorDialogSearchInput, valorPesquisa);
        await _page.ClickAsync(SelectorDialogSearchBtn);

        // Aguardar filtro da lista (OData request)
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(2000, ct);

        // Buscar itens filtrados
        var items = await _page.QuerySelectorAllAsync(SelectorDialogListItem);

        if (items.Count == 0)
        {
            _logger.LogWarning("DPSP - Nenhum resultado para '{Valor}' no campo {Campo}", valorPesquisa, nomeCampo);
            return;
        }

        // Buscar item que contenha o texto pesquisado (titulo ou descricao)
        foreach (var item in items)
        {
            var texto = await item.TextContentAsync() ?? string.Empty;
            if (texto.Contains(valorPesquisa, StringComparison.OrdinalIgnoreCase))
            {
                await item.ClickAsync();
                _logger.LogInformation("DPSP - {Campo} selecionado: {Texto}", nomeCampo, texto.Trim());
                await Task.Delay(2000, ct);
                return;
            }
        }

        // Fallback: clica no primeiro resultado
        await items[0].ClickAsync();
        var textoSelecionado = await items[0].TextContentAsync();
        _logger.LogWarning("DPSP - Match exato nao encontrado para {Campo}, selecionado primeiro: {Texto}", nomeCampo, textoSelecionado?.Trim());
        await Task.Delay(2000, ct);
    }

    /// <summary>
    /// Pesquisa e seleciona um Fornecedor no SmartValueHelpDialog (FilterBar + sapUiTable).
    /// Usa labels semanticos estaveis (filterItem-__basic-NameOrg1, filterItem-__basic-Stcd1)
    /// para localizar o input correto via atributo "for", evitando dependencia de indices.
    /// Preenche "Nome 1" com apenas a primeira palavra da razao social (ex: "MYRALIS")
    /// para evitar divergencias de cadastro entre sistemas.
    /// </summary>
    private async Task SelecionarFornecedorDialogAsync(string valorPesquisa, CancellationToken ct)
    {
        if (_page == null || string.IsNullOrEmpty(valorPesquisa)) return;

        // Usar apenas a primeira palavra da razao social para busca mais flexivel
        var termoBusca = valorPesquisa.Trim().Split(' ')[0];
        _logger.LogInformation("DPSP - Pesquisando fornecedor no SmartDialog: '{Termo}' (original: '{Original}')", termoBusca, valorPesquisa);

        // Aguardar dialog SmartValueHelp carregar
        await _page.WaitForSelectorAsync(SelectorSmartDialogBtnInicio, new PageWaitForSelectorOptions { Timeout = 15000 });
        await Task.Delay(1000, ct);

        // Localizar o input correto via label semantico (atributo "for")
        // Label "Nome 1" tem id$='filterItem-__basic-NameOrg1', seu "for" aponta para o input
        var labelSelector = SelectorSmartDialogLabelNome;
        var labelName = "Nome 1";

        var label = await _page.QuerySelectorAsync(labelSelector);
        if (label == null)
        {
            _logger.LogWarning("DPSP - Label '{Label}' nao encontrado no SmartDialog", labelName);
            await _page.ClickAsync(SelectorSmartDialogBtnCancel);
            return;
        }

        // Obter o ID do input associado via atributo "for" do label
        var inputId = await label.GetAttributeAsync("for");
        if (string.IsNullOrEmpty(inputId))
        {
            _logger.LogWarning("DPSP - Label '{Label}' sem atributo 'for'", labelName);
            await _page.ClickAsync(SelectorSmartDialogBtnCancel);
            return;
        }

        _logger.LogInformation("DPSP - Preenchendo campo '{Campo}' (input #{InputId}) com: {Valor}",
            labelName, inputId, termoBusca);

        var inputSelector = $"#{inputId}";
        await _page.ClickAsync(inputSelector);
        await _page.FillAsync(inputSelector, termoBusca);

        // Clicar no botao "Inicio" para executar a pesquisa OData
        await _page.ClickAsync(SelectorSmartDialogBtnInicio);
        _logger.LogDebug("DPSP - Botao 'Inicio' clicado, aguardando resultados...");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(3000, ct);

        // Buscar linhas visiveis na sapUiTable de resultados
        var rows = await _page.QuerySelectorAllAsync(SelectorSmartDialogTableRow);
        _logger.LogInformation("DPSP - SmartDialog: {Count} resultados encontrados", rows.Count);

        if (rows.Count == 0)
        {
            _logger.LogWarning("DPSP - Nenhum fornecedor encontrado para '{Valor}'", valorPesquisa);
            await _page.ClickAsync(SelectorSmartDialogBtnCancel);
            return;
        }

        // Capturar texto antes de clicar (apos click o DOM pode mudar)
        var textoLinha = await rows[0].TextContentAsync();
        _logger.LogInformation("DPSP - Fornecedor encontrado: {Texto}", textoLinha?.Trim());

        // Duplo-clique na linha seleciona e fecha o dialog automaticamente (nao tem botao OK)
        await rows[0].DblClickAsync();
        _logger.LogDebug("DPSP - Duplo-clique na linha do fornecedor, dialog fechado");

        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(2000, ct);
    }

    /// <summary>
    /// Navega para a tela de Agendamento clicando no tile do Fiori Launchpad.
    /// O tile possui aria-label contendo "Agendamento" e classe "sapMGT".
    /// IDs SAP sao dinamicos, por isso usamos seletor baseado em atributo.
    /// </summary>
    private async Task NavegarParaAgendamentoAsync(CancellationToken ct)
    {
        if (_page == null) return;

        // Aguardar o tile estar visivel no Launchpad
        _logger.LogInformation("DPSP - Aguardando tile 'Agendamento' no Launchpad");
        await _page.WaitForSelectorAsync(SelectorTileAgendamento, new PageWaitForSelectorOptions { Timeout = 30000 });

        // Clicar no tile
        await _page.ClickAsync(SelectorTileAgendamento);
        _logger.LogDebug("DPSP - Tile 'Agendamento' clicado");

        // Aguardar navegacao para a tela de agendamento (SAP carrega via hash navigation)
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(5000, ct); // Buffer para UI5 renderizar a nova view

        _executionLogger?.IncrementPaginasNavegadas();

        var currentUrl = _page.Url;
        _logger.LogInformation("DPSP - Tela de agendamento carregada. URL: {Url}", currentUrl);
    }

    /// <summary>
    /// Aguarda o carregamento completo do SAP Fiori Launchpad apos o redirect do SSO.
    /// O Fiori pode demorar para carregar todos os tiles e componentes UI5.
    /// </summary>
    private async Task AguardarCarregamentoFioriAsync(CancellationToken ct)
    {
        if (_page == null) return;

        try
        {
            _logger.LogInformation("DPSP - Aguardando carregamento do SAP Fiori Launchpad");

            // Aguardar que a URL contenha o dominio DPSP (redirect do SSO concluido)
            await _page.WaitForURLAsync(url => url.Contains("dpsp.com.br", StringComparison.OrdinalIgnoreCase),
                new PageWaitForURLOptions { Timeout = 60000 });

            // Aguardar estabilidade de rede (SAP Fiori carrega muitos recursos)
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Task.Delay(5000, ct); // Buffer extra para UI5 renderizar

            _executionLogger?.IncrementPaginasNavegadas();
            _logger.LogInformation("DPSP - SAP Fiori Launchpad carregado. URL: {Url}", _page.Url);
        }
        catch (TimeoutException ex)
        {
            _logger.LogWarning(ex, "DPSP - Timeout aguardando carregamento do Fiori. Continuando mesmo assim...");
        }
    }

    #endregion
}