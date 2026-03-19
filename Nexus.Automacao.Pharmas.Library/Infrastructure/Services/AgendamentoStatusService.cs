using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services;

public class AgendamentoStatusService : IAgendamentoStatusService
{
    private readonly IAgendamentoStatusRepository _repository;

    public AgendamentoStatusService(IAgendamentoStatusRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AgendamentoStatusResponse>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return entities.Select(MapToResponse);
    }

    public async Task<AgendamentoStatusResponse?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<AgendamentoStatusResponse> CreateAsync(CreateAgendamentoStatusRequest request)
    {
        var entity = new AgendamentoStatus
        {
            CodAgendamentoStatus = request.CodAgendamentoStatus,
            DsAgendamentoStatus = request.DsAgendamentoStatus,
            DsDescricao = request.DsDescricao,
            DsCorHex = request.DsCorHex,
            FlTerminal = request.FlTerminal,
            FlPermiteRetry = request.FlPermiteRetry,
            NrOrdem = request.NrOrdem
        };

        await _repository.InsertAsync(entity);
        return MapToResponse(entity);
    }

    public async Task<bool> UpdateAsync(int id, CreateAgendamentoStatusRequest request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;

        entity.DsAgendamentoStatus = request.DsAgendamentoStatus;
        entity.DsDescricao = request.DsDescricao;
        entity.DsCorHex = request.DsCorHex;
        entity.FlTerminal = request.FlTerminal;
        entity.FlPermiteRetry = request.FlPermiteRetry;
        entity.NrOrdem = request.NrOrdem;

        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.SoftDeleteAsync(id);
    }

    private static AgendamentoStatusResponse MapToResponse(AgendamentoStatus entity)
    {
        return new AgendamentoStatusResponse
        {
            CodAgendamentoStatus = entity.CodAgendamentoStatus,
            DsAgendamentoStatus = entity.DsAgendamentoStatus,
            DsDescricao = entity.DsDescricao,
            DsCorHex = entity.DsCorHex,
            FlTerminal = entity.FlTerminal,
            FlPermiteRetry = entity.FlPermiteRetry,
            NrOrdem = entity.NrOrdem
        };
    }
}
