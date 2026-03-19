using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboConfiguracao;

public class UpdateRoboConfiguracaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/v1/RoboConfiguracao/{id:int}", async (int id, CreateRoboConfiguracaoRequest request, IRoboConfiguracaoService service) =>
        {
            var updated = await service.UpdateAsync(id, request);
            return updated ? Results.NoContent() : Results.NotFound();
        })
        .WithName("UpdateRoboConfiguracao")
        .WithTags("RoboConfiguracao")
        .Produces(204)
        .Produces(404);
    }
}
