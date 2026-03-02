using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoSolicitacao;

public class RetryAgendamentoSolicitacaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/AgendamentoSolicitacao/{id:long}/retry", async (long id, IAgendamentoSolicitacaoService service) =>
        {
            var result = await service.RetryAsync(id);
            return result ? Results.Ok(new { success = true, message = "Solicitacao reenfileirada com sucesso" }) : Results.BadRequest(new { success = false, message = "Nao foi possivel reprocessar a solicitacao" });
        })
        .WithName("RetryAgendamentoSolicitacao")
        .WithTags("AgendamentoSolicitacao")
        .Produces(200)
        .Produces(400);
    }
}
