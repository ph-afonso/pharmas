using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboTipo;

public class CreateRoboTipoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/RoboTipo", async (CreateRoboTipoRequest request, IRoboTipoService service) =>
        {
            var result = await service.CreateAsync(request);
            return Results.Created($"/v1/RoboTipo/{result.CodRoboTipo}", result);
        })
        .WithName("CreateRoboTipo")
        .WithTags("RoboTipo")
        .Produces(201)
        .Produces(400);
    }
}
