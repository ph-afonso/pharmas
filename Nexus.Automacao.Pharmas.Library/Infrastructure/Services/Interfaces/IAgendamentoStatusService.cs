using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;

public interface IAgendamentoStatusService
{
    Task<IEnumerable<AgendamentoStatusResponse>> GetAllAsync();
    Task<AgendamentoStatusResponse?> GetByIdAsync(int id);
    Task<AgendamentoStatusResponse> CreateAsync(CreateAgendamentoStatusRequest request);
    Task<bool> UpdateAsync(int id, CreateAgendamentoStatusRequest request);
    Task<bool> DeleteAsync(int id);
}
