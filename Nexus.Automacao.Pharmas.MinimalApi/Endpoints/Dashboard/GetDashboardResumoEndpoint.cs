using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.Dashboard;

public class GetDashboardResumoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/Dashboard/resumo", async (IDashboardService service) =>
        {
            var result = await service.GetResumoAsync();
            return Results.Ok(result);
        })
        .WithName("GetDashboardResumo")
        .WithTags("Dashboard")
        .Produces(200);
    }
}
