using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoSolicitacao;

public class CancelAgendamentoSolicitacaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/AgendamentoSolicitacao/{id:long}/cancel", async (long id, IAgendamentoSolicitacaoService service) =>
        {
            var result = await service.CancelAsync(id);
            return result ? Results.Ok(new { success = true, message = "Solicitacao cancelada com sucesso" }) : Results.BadRequest(new { success = false, message = "Nao foi possivel cancelar a solicitacao" });
        })
        .WithName("CancelAgendamentoSolicitacao")
        .WithTags("AgendamentoSolicitacao")
        .Produces(200)
        .Produces(400);
    }
}
