using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.MinimalApi.Common;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.AgendamentoStatus;

public class CreateAgendamentoStatusEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/AgendamentoStatus", async (CreateAgendamentoStatusRequest request, IAgendamentoStatusService service) =>
        {
            var result = await service.CreateAsync(request);
            return Results.Created($"/v1/AgendamentoStatus/{result.CodAgendamentoStatus}", result);
        })
        .WithName("CreateAgendamentoStatus")
        .WithTags("AgendamentoStatus")
        .Produces(201)
        .Produces(400);
    }
}
