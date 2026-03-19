using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoStatus;

public class UpdateAgendamentoStatusEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/v1/AgendamentoStatus/{id:int}", async (int id, CreateAgendamentoStatusRequest request, IAgendamentoStatusService service) =>
        {
            var updated = await service.UpdateAsync(id, request);
            return updated ? Results.NoContent() : Results.NotFound();
        })
        .WithName("UpdateAgendamentoStatus")
        .WithTags("AgendamentoStatus")
        .Produces(204)
        .Produces(404);
    }
}
