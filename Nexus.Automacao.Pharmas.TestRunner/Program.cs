using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Playwright;
using Nexus.Automacao.Pharmas.Automation;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Library.Infrastructure;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║   DPSP Robot Test Runner (modo visual)       ║");
Console.WriteLine("║   Conecta no banco real, browser visivel     ║");
Console.WriteLine("╚══════════════════════════════════════════════╝\n");

// === 1. Build configuration e DI (igual ao Worker) ===
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var services = new ServiceCollection();

// Logging
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(LogLevel.Debug);
});

// Configuration
services.AddSingleton<IConfiguration>(configuration);

// Database
var connectionString = configuration.GetConnectionString("DefaultConnection");
services.AddScoped<IDbConnection>(sp => new SqlConnection(connectionString));

// Library services (repositories + services)
services.AddRpaLibraryServices();

// Automation services (screenshot manager, factory)
services.AddRpaAutomationServices(options =>
{
    options.BasePath = configuration["Screenshots:BasePath"] ?? "C:\\RPA\\Screenshots";
    options.FullPage = true;
});

var serviceProvider = services.BuildServiceProvider();

// Configurar robo types na factory
serviceProvider.ConfigureRoboTypes();

// === 2. Buscar solicitacao pendente DPSP do banco ===
using var scope = serviceProvider.CreateScope();
var solicitacaoService = scope.ServiceProvider.GetRequiredService<IAgendamentoSolicitacaoService>();
var configuracaoRepository = scope.ServiceProvider.GetRequiredService<IRoboConfiguracaoRepository>();
var roboTipoRepository = scope.ServiceProvider.GetRequiredService<IRoboTipoRepository>();
var solicitacaoRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoSolicitacaoRepository>();
var execucaoRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoExecucaoRepository>();
var logRepository = scope.ServiceProvider.GetRequiredService<IAgendamentoLogRepository>();
var roboFactory = scope.ServiceProvider.GetRequiredService<RoboFactory>();
var screenshotManager = scope.ServiceProvider.GetRequiredService<ScreenshotManager>();

Console.WriteLine("[*] Conectando ao banco NexusRPA...");

// Buscar tipo DPSP
var roboTipos = await roboTipoRepository.GetAllAsync();
var dpspTipo = roboTipos.FirstOrDefault(t => t.DsRoboTipo == "DPSP");

if (dpspTipo == null)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("[ERRO] Tipo de robo DPSP nao encontrado no banco. Execute os scripts de seed.");
    Console.ResetColor();
    return;
}

Console.WriteLine($"[OK] Tipo DPSP encontrado: COD_ROBO_TIPO = {dpspTipo.CodRoboTipo}");

// Buscar solicitacao pendente DPSP
var pendentes = await solicitacaoRepository.GetFilaPendenteAsync(10);
var solicitacaoPendente = pendentes.FirstOrDefault(s => s.CodRoboTipo == dpspTipo.CodRoboTipo);

long solicitacaoId;

if (solicitacaoPendente != null)
{
    solicitacaoId = solicitacaoPendente.CodAgendamentoSolicitacao;
    Console.WriteLine($"[OK] Solicitacao pendente encontrada: COD = {solicitacaoId}, Config = {solicitacaoPendente.CodRoboConfiguracao}");
}
else
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("[AVISO] Nenhuma solicitacao pendente DPSP encontrada.");
    Console.ResetColor();

    // Listar todas solicitacoes DPSP (qualquer status)
    Console.WriteLine("\nBuscando todas as solicitacoes DPSP...");
    var filtro = new AgendamentoSolicitacaoFiltro
    {
        CodRoboTipo = dpspTipo.CodRoboTipo,
        Pagina = 1,
        TamanhoPagina = 10
    };

    var paginado = await solicitacaoService.GetPaginatedAsync(filtro);

    if (paginado.Items.Any())
    {
        Console.WriteLine("\nUltimas solicitacoes DPSP:");
        foreach (var s in paginado.Items)
        {
            Console.WriteLine($"  COD={s.CodAgendamentoSolicitacao} | Status={s.DsAgendamentoStatus} | Filial={s.DsFilialSigla} | Data={s.DtCriacao:dd/MM/yyyy HH:mm} | Items={s.TotalItems}");
        }

        Console.Write("\nDigite o COD da solicitacao para testar (ou ENTER para sair): ");
        var input = Console.ReadLine()?.Trim();

        if (!long.TryParse(input, out solicitacaoId))
        {
            Console.WriteLine("Saindo...");
            return;
        }
    }
    else
    {
        Console.WriteLine("Nenhuma solicitacao DPSP encontrada no banco.");
        Console.Write("\nDeseja testar apenas o LOGIN? (S/N): ");
        var resposta = Console.ReadLine()?.Trim().ToUpper();

        if (resposta != "S")
        {
            Console.WriteLine("Saindo...");
            return;
        }

        solicitacaoId = 0;
    }
}

// Obter detalhes da solicitacao e sua configuracao vinculada
AgendamentoSolicitacaoResponse? solicitacaoDetalhes;
Nexus.Automacao.Pharmas.Library.Infrastructure.Entities.RoboConfiguracao? configEntity;

if (solicitacaoId > 0)
{
    // Buscar solicitacao com items
    solicitacaoDetalhes = await solicitacaoService.GetByIdWithDetailsAsync(solicitacaoId);

    if (solicitacaoDetalhes == null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERRO] Solicitacao {solicitacaoId} nao encontrada.");
        Console.ResetColor();
        return;
    }

    // Buscar configuracao vinculada a ESTA solicitacao
    configEntity = await configuracaoRepository.GetByIdAsync(solicitacaoDetalhes.CodRoboConfiguracao);

    Console.WriteLine($"\n[OK] Solicitacao carregada:");
    Console.WriteLine($"     CD Destino: {solicitacaoDetalhes.DsCdDestino}");
    Console.WriteLine($"     Data Agendamento: {solicitacaoDetalhes.DtAgendamentoSolicitado:dd/MM/yyyy}");
    Console.WriteLine($"     Items: {solicitacaoDetalhes.Items?.Count ?? 0} NF-es");
    Console.WriteLine($"     Config: COD={solicitacaoDetalhes.CodRoboConfiguracao}, Filial={solicitacaoDetalhes.DsFilialSigla}");
}
else
{
    // Modo somente login - usar primeira config DPSP ativa
    var configuracoes = await configuracaoRepository.GetByRoboTipoAsync(dpspTipo.CodRoboTipo);
    configEntity = configuracoes.FirstOrDefault(c => c.FlAtivo);

    solicitacaoDetalhes = new AgendamentoSolicitacaoResponse
    {
        CodAgendamentoSolicitacao = 0,
        DtAgendamentoSolicitado = DateTime.Now.AddDays(1),
        Items =
        [
            new AgendamentoItemResponse
            {
                CodAgendamentoItem = 0,
                DsChaveNfe = "00000000000000000000000000000000000000000000",
                NrVolumes = 1
            }
        ]
    };
    Console.WriteLine("\n[*] Modo somente LOGIN (solicitacao fake)");
}

if (configEntity == null)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("[ERRO] Configuracao nao encontrada para esta solicitacao.");
    Console.ResetColor();
    return;
}

// === 3. Montar config do robo COM a senha real da configuracao vinculada ===
var configDto = new RoboConfiguracaoResponse
{
    CodRoboConfiguracao = configEntity.CodRoboConfiguracao,
    CodRoboTipo = configEntity.CodRoboTipo,
    CodFilial = configEntity.CodFilial,
    DsFilialSigla = configEntity.DsFilialSigla,
    DsFilialNome = configEntity.DsFilialNome,
    DsUsuarioPortal = configEntity.DsUsuarioPortal,
    DsCdPadrao = configEntity.DsSenhaPortal, // Senha real do DS_SENHA_PORTAL
    VlTimeoutSegundos = configEntity.VlTimeoutSegundos,
    VlTentativasMax = configEntity.VlTentativasMax,
    FlSempreRascunho = configEntity.FlSempreRascunho,
    FlSalvaComErros = configEntity.FlSalvaComErros,
    FlAtivo = configEntity.FlAtivo
};

Console.WriteLine($"\n[OK] Configuracao carregada:");
Console.WriteLine($"     Filial: {configEntity.DsFilialSigla} ({configEntity.DsFilialNome})");
Console.WriteLine($"     Usuario: {configEntity.DsUsuarioPortal}");
Console.WriteLine($"     Senha: {"*".PadRight(configEntity.DsSenhaPortal?.Length ?? 0, '*')}");
Console.WriteLine($"     CD Padrao: {configEntity.DsCdPadrao}");

// === 4. Inicializar robo com browser VISIVEL ===
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("\n[*] Abrindo browser VISIVEL (Headless=false, SlowMo=500ms)...\n");
Console.ResetColor();

var robo = roboFactory.CreateRobo("DPSP");

// Inicializar Playwright manualmente com browser visivel
var playwright = await Playwright.CreateAsync();
var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
{
    Headless = false,
    SlowMo = 500,
    Args = ["--no-sandbox", "--disable-dev-shm-usage", "--start-maximized"]
});

var page = await browser.NewPageAsync(new BrowserNewPageOptions
{
    ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
});

page.SetDefaultTimeout(configDto.VlTimeoutSegundos * 1000);

// Injetar campos via reflection (bypass do InitializeAsync que forca headless)
var roboBaseType = typeof(RoboBase);
var bindingFlags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
roboBaseType.GetField("_playwright", bindingFlags)!.SetValue(robo, playwright);
roboBaseType.GetField("_browser", bindingFlags)!.SetValue(robo, browser);
roboBaseType.GetField("_page", bindingFlags)!.SetValue(robo, page);
roboBaseType.GetField("_config", bindingFlags)!.SetValue(robo, configDto);

// Logger de execucao para console
var fakeLogger = new ConsoleExecutionLogger();
roboBaseType.GetField("_executionLogger", bindingFlags)!.SetValue(robo, fakeLogger);
roboBaseType.GetField("_screenshotBasePath", bindingFlags)!.SetValue(robo, "test-dpsp");

// === 5. Executar ===
Console.WriteLine("========================================");
Console.WriteLine("  EXECUTANDO ROBO DPSP");
Console.WriteLine("========================================\n");

var result = await robo.ExecutarAgendamentoAsync(solicitacaoDetalhes, fakeLogger);

Console.WriteLine("\n========================================");
if (result.Sucesso)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("  RESULTADO: SUCESSO");
    Console.WriteLine($"  Protocolo: {result.Protocolo}");
    Console.WriteLine($"  Voucher: {result.Voucher ?? "N/A"}");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  RESULTADO: FALHA");
    Console.WriteLine($"  Erro: {result.MensagemErro}");
    Console.WriteLine($"  Tipo: {result.TipoErro}");
    Console.WriteLine($"  Pode Retentar: {result.PodeRetentar}");
}
Console.ResetColor();
Console.WriteLine("========================================");

Console.WriteLine("\nPressione ENTER para fechar o browser...");
Console.ReadLine();

await robo.DisposeAsync();
Console.WriteLine("Teste finalizado.");

// === Console Execution Logger ===

class ConsoleExecutionLogger : IExecutionLogger
{
    public long CodAgendamentoExecucao => 99999;
    private int _paginasNavegadas;

    public Task LogStepAsync(string etapa, string acao, string? mensagem = null,
        string? dadosEntradaJson = null, string? dadosSaidaJson = null,
        string? elementoSeletor = null, string? elementoValor = null,
        int? duracaoMs = null, string? screenshotPath = null)
    {
        Console.WriteLine($"  [{etapa}] {acao}: {mensagem} {(duracaoMs.HasValue ? $"({duracaoMs}ms)" : "")}");
        return Task.CompletedTask;
    }

    public Task LogDebugAsync(string etapa, string acao, string? mensagem = null)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  [DEBUG] [{etapa}] {acao}: {mensagem}");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public Task LogInfoAsync(string etapa, string acao, string? mensagem = null)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  [INFO]  [{etapa}] {acao}: {mensagem}");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public Task LogWarningAsync(string etapa, string acao, string? mensagem = null)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  [WARN]  [{etapa}] {acao}: {mensagem}");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public Task LogErrorAsync(string etapa, string acao, Exception ex, string? screenshotPath = null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  [ERROR] [{etapa}] {acao}: {ex.Message}");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public Task LogErrorAsync(string etapa, string acao, string mensagemErro, string? tipoErro = null, string? screenshotPath = null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  [ERROR] [{etapa}] {acao}: {mensagemErro}");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public void IncrementPaginasNavegadas() => _paginasNavegadas++;
    public int GetPaginasNavegadas() => _paginasNavegadas;
}
