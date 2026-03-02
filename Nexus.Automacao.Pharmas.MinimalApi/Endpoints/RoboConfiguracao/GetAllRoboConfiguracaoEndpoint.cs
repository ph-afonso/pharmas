using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.RoboConfiguracao;

public class GetAllRoboConfiguracaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/RoboConfiguracao", async (IRoboConfiguracaoService service) =>
        {
            var result = await service.GetAllAsync();
            return Results.Ok(result);
        })
        .WithName("GetAllRoboConfiguracao")
        .WithTags("RoboConfiguracao")
        .Produces(200);
    }
}
