using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboTipo;

public class GetRoboTipoByIdEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/RoboTipo/{id:int}", async (int id, IRoboTipoService service) =>
        {
            var result = await service.GetByIdAsync(id);
            return result == null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetRoboTipoById")
        .WithTags("RoboTipo")
        .Produces(200)
        .Produces(404);
    }
}
