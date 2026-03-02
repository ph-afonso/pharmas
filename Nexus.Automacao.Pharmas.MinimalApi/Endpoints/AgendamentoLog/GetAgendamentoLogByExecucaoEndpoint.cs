using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoLog;

public class GetAgendamentoLogByExecucaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/AgendamentoLog/execucao/{id:long}", async (long id, IAgendamentoExecucaoService service) =>
        {
            var result = await service.GetLogsByExecucaoIdAsync(id);
            return Results.Ok(result);
        })
        .WithName("GetAgendamentoLogByExecucao")
        .WithTags("AgendamentoLog")
        .Produces(200);
    }
}
