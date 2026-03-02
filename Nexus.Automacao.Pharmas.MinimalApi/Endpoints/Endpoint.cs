using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoExecucao;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoLog;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoSolicitacao;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.Dashboard;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboConfiguracao;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboTipo;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints;

/// <summary>
/// Registro central de todos os endpoints da API
/// </summary>
public static class Endpoint
{
    public static void MapEndpoints(this WebApplication app)
    {
        // Health Check base
        app.MapGet("/", () => new { message = "OK", service = "Nexus.Automacao.Pharmas.MinimalApi" })
           .WithTags("Health Check");

        // RoboTipo endpoints
        GetAllRoboTipoEndpoint.Map(app);
        GetRoboTipoByIdEndpoint.Map(app);

        // RoboConfiguracao endpoints
        GetAllRoboConfiguracaoEndpoint.Map(app);
        GetRoboConfiguracaoByIdEndpoint.Map(app);
        CreateRoboConfiguracaoEndpoint.Map(app);

        // AgendamentoSolicitacao endpoints
        GetAgendamentoSolicitacaoEndpoint.Map(app);
        GetAgendamentoSolicitacaoByIdEndpoint.Map(app);
        CreateAgendamentoSolicitacaoEndpoint.Map(app);
        RetryAgendamentoSolicitacaoEndpoint.Map(app);
        CancelAgendamentoSolicitacaoEndpoint.Map(app);

        // AgendamentoExecucao endpoints
        GetAgendamentoExecucaoByIdEndpoint.Map(app);

        // AgendamentoLog endpoints
        GetAgendamentoLogByExecucaoEndpoint.Map(app);

        // Dashboard endpoints
        GetDashboardResumoEndpoint.Map(app);
    }
}
