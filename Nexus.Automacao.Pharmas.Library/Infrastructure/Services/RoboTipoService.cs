using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services;

public class RoboTipoService : IRoboTipoService
{
    private readonly IRoboTipoRepository _repository;

    public RoboTipoService(IRoboTipoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RoboTipoResponse>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return entities.Select(MapToResponse);
    }

    public async Task<RoboTipoResponse?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<IEnumerable<RoboTipoResponse>> GetAtivosAsync()
    {
        var entities = await _repository.GetAtivosAsync();
        return entities.Select(MapToResponse);
    }

    private static RoboTipoResponse MapToResponse(Entities.RoboTipo entity)
    {
        return new RoboTipoResponse
        {
            CodRoboTipo = entity.CodRoboTipo,
            DsRoboTipo = entity.DsRoboTipo,
            DsPortalUrl = entity.DsPortalUrl,
            DsPortalNome = entity.DsPortalNome,
            NmClasseHandler = entity.NmClasseHandler,
            FlAtivo = entity.FlAtivo
        };
    }
}
