using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboConfiguracao;

public class CreateRoboConfiguracaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/RoboConfiguracao", async (CreateRoboConfiguracaoRequest request, IRoboConfiguracaoService service) =>
        {
            var result = await service.CreateAsync(request);
            return Results.Created($"/v1/RoboConfiguracao/{result.CodRoboConfiguracao}", result);
        })
        .WithName("CreateRoboConfiguracao")
        .WithTags("RoboConfiguracao")
        .Produces(201)
        .Produces(400);
    }
}
