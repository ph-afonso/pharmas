using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoSolicitacao;

public class GetAgendamentoSolicitacaoByIdEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/AgendamentoSolicitacao/{id:long}", async (long id, IAgendamentoSolicitacaoService service) =>
        {
            var result = await service.GetByIdWithDetailsAsync(id);
            return result == null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetAgendamentoSolicitacaoById")
        .WithTags("AgendamentoSolicitacao")
        .Produces(200)
        .Produces(404);
    }
}
