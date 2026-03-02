using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoExecucao;

public class GetAgendamentoExecucaoByIdEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/AgendamentoExecucao/{id:long}", async (long id, IAgendamentoExecucaoService service) =>
        {
            var result = await service.GetByIdWithLogsAsync(id);
            return result == null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetAgendamentoExecucaoById")
        .WithTags("AgendamentoExecucao")
        .Produces(200)
        .Produces(404);
    }
}
