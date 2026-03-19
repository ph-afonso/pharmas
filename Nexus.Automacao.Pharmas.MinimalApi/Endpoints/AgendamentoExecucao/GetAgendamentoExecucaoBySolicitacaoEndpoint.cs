using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoExecucao;

public class GetAgendamentoExecucaoBySolicitacaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/AgendamentoExecucao/solicitacao/{codSolicitacao:long}", async (long codSolicitacao, IAgendamentoExecucaoService service) =>
        {
            var result = await service.GetBySolicitacaoIdAsync(codSolicitacao);
            return Results.Ok(result);
        })
        .WithName("GetAgendamentoExecucaoBySolicitacao")
        .WithTags("AgendamentoExecucao")
        .Produces(200);
    }
}
