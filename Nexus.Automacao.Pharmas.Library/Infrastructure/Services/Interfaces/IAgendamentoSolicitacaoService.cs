using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

public interface IAgendamentoSolicitacaoService
{
    Task<AgendamentoSolicitacaoResponse?> GetByIdAsync(long id);
    Task<AgendamentoSolicitacaoResponse?> GetByIdWithDetailsAsync(long id);
    Task<PaginatedResponse<AgendamentoSolicitacaoResponse>> GetPaginatedAsync(AgendamentoSolicitacaoFiltro filtro);
    Task<AgendamentoSolicitacaoResponse> CreateAsync(CreateAgendamentoSolicitacaoRequest request);
    Task<bool> RetryAsync(long id);
    Task<bool> CancelAsync(long id);
}
