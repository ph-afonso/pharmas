using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboConfiguracao;

public class GetRoboConfiguracaoByIdEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/RoboConfiguracao/{id:int}", async (int id, IRoboConfiguracaoService service) =>
        {
            var result = await service.GetByIdAsync(id);
            return result == null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetRoboConfiguracaoById")
        .WithTags("RoboConfiguracao")
        .Produces(200)
        .Produces(404);
    }
}
