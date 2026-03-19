using Microsoft.Extensions.DependencyInjection;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure;

/// <summary>
/// Extensoes para registro de servicos da Library
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adiciona os servicos da Library (repositories e services)
    /// </summary>
    public static IServiceCollection AddRpaLibraryServices(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IRoboTipoRepository, RoboTipoRepository>();
        services.AddScoped<IRoboConfiguracaoRepository, RoboConfiguracaoRepository>();
        services.AddScoped<IAgendamentoStatusRepository, AgendamentoStatusRepository>();
        services.AddScoped<IAgendamentoSolicitacaoRepository, AgendamentoSolicitacaoRepository>();
        services.AddScoped<IAgendamentoItemRepository, AgendamentoItemRepository>();
        services.AddScoped<IAgendamentoExecucaoRepository, AgendamentoExecucaoRepository>();
        services.AddScoped<IAgendamentoLogRepository, AgendamentoLogRepository>();
        services.AddScoped<IAgendamentoScreenshotRepository, AgendamentoScreenshotRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<INfeProdutoRepository, NfeProdutoRepository>();
        services.AddScoped<IOcorrenciaNewsitexRepository, OcorrenciaNewsitexRepository>();
        services.AddScoped<IUsuarioNewsitexRepository, UsuarioNewsitexRepository>();

        // Services
        services.AddScoped<IAgendamentoStatusService, AgendamentoStatusService>();
        services.AddScoped<IRoboTipoService, RoboTipoService>();
        services.AddScoped<IRoboConfiguracaoService, RoboConfiguracaoService>();
        services.AddScoped<IAgendamentoSolicitacaoService, AgendamentoSolicitacaoService>();
        services.AddScoped<IAgendamentoExecucaoService, AgendamentoExecucaoService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
