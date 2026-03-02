using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoSolicitacao;

public class GetAgendamentoSolicitacaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/AgendamentoSolicitacao", async (
            [AsParameters] AgendamentoSolicitacaoFiltro filtro,
            IAgendamentoSolicitacaoService service) =>
        {
            var result = await service.GetPaginatedAsync(filtro);
            return Results.Ok(result);
        })
        .WithName("GetAgendamentoSolicitacao")
        .WithTags("AgendamentoSolicitacao")
        .Produces(200);
    }
}
