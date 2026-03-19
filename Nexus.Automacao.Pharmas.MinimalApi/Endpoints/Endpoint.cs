using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoExecucao;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoLog;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoSolicitacao;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoStatus;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.Dashboard;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboConfiguracao;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboTipo;
using Nexus.Automacao.Pharmas.MinimalApi.Endpoints.Screenshots;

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
        CreateRoboTipoEndpoint.Map(app);
        UpdateRoboTipoEndpoint.Map(app);
        DeleteRoboTipoEndpoint.Map(app);

        // RoboConfiguracao endpoints
        GetAllRoboConfiguracaoEndpoint.Map(app);
        GetRoboConfiguracaoByIdEndpoint.Map(app);
        CreateRoboConfiguracaoEndpoint.Map(app);
        UpdateRoboConfiguracaoEndpoint.Map(app);
        DeleteRoboConfiguracaoEndpoint.Map(app);

        // AgendamentoStatus endpoints
        GetAllAgendamentoStatusEndpoint.Map(app);
        GetAgendamentoStatusByIdEndpoint.Map(app);
        CreateAgendamentoStatusEndpoint.Map(app);
        UpdateAgendamentoStatusEndpoint.Map(app);
        DeleteAgendamentoStatusEndpoint.Map(app);

        // AgendamentoSolicitacao endpoints
        GetAgendamentoSolicitacaoEndpoint.Map(app);
        GetAgendamentoSolicitacaoByIdEndpoint.Map(app);
        CreateAgendamentoSolicitacaoEndpoint.Map(app);
        RetryAgendamentoSolicitacaoEndpoint.Map(app);
        CancelAgendamentoSolicitacaoEndpoint.Map(app);

        // AgendamentoExecucao endpoints
        GetAgendamentoExecucaoByIdEndpoint.Map(app);
        GetAgendamentoExecucaoBySolicitacaoEndpoint.Map(app);

        // AgendamentoLog endpoints
        GetAgendamentoLogByExecucaoEndpoint.Map(app);

        // Screenshots endpoints
        GetScreenshotEndpoint.Map(app);

        // Dashboard endpoints
        GetDashboardResumoEndpoint.Map(app);
    }
}
