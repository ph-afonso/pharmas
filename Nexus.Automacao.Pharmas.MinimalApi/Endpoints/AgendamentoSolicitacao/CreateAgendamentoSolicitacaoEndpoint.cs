using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoSolicitacao;

public class CreateAgendamentoSolicitacaoEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/AgendamentoSolicitacao", async (CreateAgendamentoSolicitacaoRequest request, IAgendamentoSolicitacaoService service) =>
        {
            var result = await service.CreateAsync(request);
            return Results.Created($"/v1/AgendamentoSolicitacao/{result.CodAgendamentoSolicitacao}", result);
        })
        .WithName("CreateAgendamentoSolicitacao")
        .WithTags("AgendamentoSolicitacao")
        .Produces(201)
        .Produces(400);
    }
}
