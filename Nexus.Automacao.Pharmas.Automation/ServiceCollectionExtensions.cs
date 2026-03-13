using Microsoft.Extensions.DependencyInjection;
using Nexus.Automacao.Pharmas.Automation.Core;
using Nexus.Automacao.Pharmas.Automation.Robos;

namespace Nexus.Automacao.Pharmas.Automation;

/// <summary>
/// Extensoes para registro de servicos de automacao
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adiciona os servicos de automacao RPA
    /// </summary>
    public static IServiceCollection AddRpaAutomationServices(this IServiceCollection services, Action<ScreenshotOptions>? configureScreenshots = null)
    {
        // Configuracao de screenshots
        if (configureScreenshots != null)
        {
            services.Configure(configureScreenshots);
        }
        else
        {
            services.Configure<ScreenshotOptions>(options =>
            {
                options.BasePath = "screenshots";
                options.FullPage = true;
            });
        }

        // Servicos core
        services.AddSingleton<ScreenshotManager>();
        services.AddSingleton<RoboFactory>();

        // Registrar robos especificos
        services.AddTransient<EpmRobo>();
        services.AddTransient<ProfarmaRobo>();
        services.AddTransient<RaiaRobo>();
        services.AddTransient<DpspRobo>();

        return services;
    }

    /// <summary>
    /// Configura os tipos de robos na factory
    /// </summary>
    public static void ConfigureRoboTypes(this IServiceProvider serviceProvider)
    {
        var factory = serviceProvider.GetRequiredService<RoboFactory>();

        // Registrar tipos de robos
        factory.RegisterRoboType<EpmRobo>("EPM");
        factory.RegisterRoboType<ProfarmaRobo>("PROFARMA");
        factory.RegisterRoboType<RaiaRobo>("RAIA");
        factory.RegisterRoboType<DpspRobo>("DPSP");
    }
}
