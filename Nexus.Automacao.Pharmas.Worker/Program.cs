using Microsoft.Data.SqlClient;
using System.Data;
using Nexus.Automacao.Pharmas.Automation;
using Nexus.Automacao.Pharmas.Library.Infrastructure;
using Nexus.Automacao.Pharmas.Worker.Configuration;
using Nexus.Automacao.Pharmas.Worker.Workers;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

// Configurar Serilog
var seqServerUrl = builder.Configuration["Logging:Seq:ServerUrl"];
var seqApiKey = builder.Configuration["Logging:Seq:ApiKey"];
var applicationName = builder.Configuration["Logging:ApplicationName"] ?? "Nexus.Automacao.Pharmas.Worker";

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithThreadId()
    .Enrich.WithMemoryUsage()
    .Enrich.WithMachineName()
    .Enrich.WithProcessId()
    .Enrich.WithCorrelationId()
    .Enrich.WithEnvironmentName()
    .Enrich.WithProperty("ApplicationName", applicationName)
    .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/rpa-worker-.txt", rollingInterval: RollingInterval.Day)
    .WriteTo.Seq(
        serverUrl: seqServerUrl ?? "http://localhost:5341",
        apiKey: string.IsNullOrEmpty(seqApiKey) ? null : seqApiKey)
    .CreateLogger();

builder.Services.AddSerilog();

// Configuration options
builder.Services.Configure<WorkerOptions>(builder.Configuration.GetSection(WorkerOptions.SectionName));
builder.Services.Configure<RetryPolicyOptions>(builder.Configuration.GetSection(RetryPolicyOptions.SectionName));
builder.Services.Configure<FileCleanupOptions>(builder.Configuration.GetSection(FileCleanupOptions.SectionName));

// Database connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddScoped<IDbConnection>(sp => new SqlConnection(connectionString));

// Add Library services (repositories and services)
builder.Services.AddRpaLibraryServices();

// Add Automation services (Playwright, ScreenshotManager, RoboFactory)
builder.Services.AddRpaAutomationServices(options =>
{
    options.BasePath = builder.Configuration["Screenshots:BasePath"] ?? "screenshots";
    options.FullPage = true;
});

// Add Worker services
builder.Services.AddHostedService<AgendamentoQueueWorker>();
builder.Services.AddHostedService<FileCleanupWorker>();

// Windows Service support
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Nexus RPA Worker";
});

var host = builder.Build();

// Configurar tipos de robos
host.Services.ConfigureRoboTypes();

Log.Information("Nexus.Automacao.Pharmas.Worker starting...");
host.Run();
