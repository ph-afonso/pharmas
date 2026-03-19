using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboTipo;

public class UpdateRoboTipoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/v1/RoboTipo/{id:int}", async (int id, CreateRoboTipoRequest request, IRoboTipoService service) =>
        {
            var updated = await service.UpdateAsync(id, request);
            return updated ? Results.NoContent() : Results.NotFound();
        })
        .WithName("UpdateRoboTipo")
        .WithTags("RoboTipo")
        .Produces(204)
        .Produces(404);
    }
}
