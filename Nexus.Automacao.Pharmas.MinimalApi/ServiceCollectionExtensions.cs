using Microsoft.Data.SqlClient;
using System.Data;
using Nexus.Automacao.Pharmas.Library.Infrastructure;

namespace Nexus.Automacao.Pharmas.MinimalApi;

/// <summary>
/// Extensoes para registro de servicos da API
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adiciona os servicos do RPA
    /// </summary>
    public static IServiceCollection AddRpaServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Database connection
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddScoped<IDbConnection>(sp => new SqlConnection(connectionString));

        // Add Library services (repositories and services)
        services.AddRpaLibraryServices();

        return services;
    }
}
