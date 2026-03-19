using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboConfiguracao;

public class DeleteRoboConfiguracaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/v1/RoboConfiguracao/{id:int}", async (int id, IRoboConfiguracaoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteRoboConfiguracao")
        .WithTags("RoboConfiguracao")
        .Produces(204)
        .Produces(404);
    }
}
