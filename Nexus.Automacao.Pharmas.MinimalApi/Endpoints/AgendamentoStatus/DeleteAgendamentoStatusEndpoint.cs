using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoStatus;

public class DeleteAgendamentoStatusEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/v1/AgendamentoStatus/{id:int}", async (int id, IAgendamentoStatusService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteAgendamentoStatus")
        .WithTags("AgendamentoStatus")
        .Produces(204)
        .Produces(404);
    }
}
