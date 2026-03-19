using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services;

public class RoboConfiguracaoService : IRoboConfiguracaoService
{
    private readonly IRoboConfiguracaoRepository _repository;
    private readonly IRoboTipoRepository _roboTipoRepository;

    public RoboConfiguracaoService(
        IRoboConfiguracaoRepository repository,
        IRoboTipoRepository roboTipoRepository)
    {
        _repository = repository;
        _roboTipoRepository = roboTipoRepository;
    }

    public async Task<IEnumerable<RoboConfiguracaoResponse>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        var roboTipos = (await _roboTipoRepository.GetAllAsync()).ToDictionary(r => r.CodRoboTipo);
        return entities.Select(e => MapToResponse(e, roboTipos));
    }

    public async Task<RoboConfiguracaoResponse?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return null;

        var roboTipo = await _roboTipoRepository.GetByIdAsync(entity.CodRoboTipo);
        return MapToResponse(entity, roboTipo?.DsRoboTipo);
    }

    public async Task<IEnumerable<RoboConfiguracaoResponse>> GetByRoboTipoAsync(int codRoboTipo)
    {
        var entities = await _repository.GetByRoboTipoAsync(codRoboTipo);
        var roboTipo = await _roboTipoRepository.GetByIdAsync(codRoboTipo);
        return entities.Select(e => MapToResponse(e, roboTipo?.DsRoboTipo));
    }

    public async Task<IEnumerable<RoboConfiguracaoResponse>> GetAtivosAsync()
    {
        var entities = await _repository.GetAtivosAsync();
        var roboTipos = (await _roboTipoRepository.GetAllAsync()).ToDictionary(r => r.CodRoboTipo);
        return entities.Select(e => MapToResponse(e, roboTipos));
    }

    public async Task<RoboConfiguracaoResponse> CreateAsync(CreateRoboConfiguracaoRequest request)
    {
        var entity = new RoboConfiguracao
        {
            CodRoboTipo = request.CodRoboTipo,
            CodFilial = request.CodFilial,
            DsFilialSigla = request.DsFilialSigla,
            DsFilialNome = request.DsFilialNome,
            DsCnpjFilial = request.DsCnpjFilial,
            DsUsuarioPortal = request.DsUsuarioPortal,
            DsSenhaPortal = request.DsSenhaPortal,
            DsChaveVault = request.DsChaveVault,
            DsCdPadrao = request.DsCdPadrao,
            DsParametrosJson = request.DsParametrosJson,
            VlTimeoutSegundos = request.VlTimeoutSegundos,
            VlTentativasMax = request.VlTentativasMax,
            DsEmailNotificacao = request.DsEmailNotificacao,
            DsEmailCc = request.DsEmailCc,
            FlSempreRascunho = request.FlSempreRascunho,
            FlSalvaComErros = request.FlSalvaComErros
        };

        var id = await _repository.InsertAsync(entity);
        entity.CodRoboConfiguracao = id;

        var roboTipo = await _roboTipoRepository.GetByIdAsync(entity.CodRoboTipo);
        return MapToResponse(entity, roboTipo?.DsRoboTipo);
    }

    public async Task<bool> UpdateAsync(int id, CreateRoboConfiguracaoRequest request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;

        entity.CodRoboTipo = request.CodRoboTipo;
        entity.CodFilial = request.CodFilial;
        entity.DsFilialSigla = request.DsFilialSigla;
        entity.DsFilialNome = request.DsFilialNome;
        entity.DsCnpjFilial = request.DsCnpjFilial;
        entity.DsUsuarioPortal = request.DsUsuarioPortal;
        entity.DsSenhaPortal = request.DsSenhaPortal;
        entity.DsChaveVault = request.DsChaveVault;
        entity.DsCdPadrao = request.DsCdPadrao;
        entity.DsParametrosJson = request.DsParametrosJson;
        entity.VlTimeoutSegundos = request.VlTimeoutSegundos;
        entity.VlTentativasMax = request.VlTentativasMax;
        entity.DsEmailNotificacao = request.DsEmailNotificacao;
        entity.DsEmailCc = request.DsEmailCc;
        entity.FlSempreRascunho = request.FlSempreRascunho;
        entity.FlSalvaComErros = request.FlSalvaComErros;

        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> SetAtivoAsync(int id, bool ativo)
    {
        return await _repository.SetAtivoAsync(id, ativo);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.SoftDeleteAsync(id);
    }

    private static RoboConfiguracaoResponse MapToResponse(RoboConfiguracao entity, Dictionary<int, RoboTipo> roboTipos)
    {
        roboTipos.TryGetValue(entity.CodRoboTipo, out var roboTipo);
        return MapToResponse(entity, roboTipo?.DsRoboTipo);
    }

    private static RoboConfiguracaoResponse MapToResponse(RoboConfiguracao entity, string? dsRoboTipo)
    {
        return new RoboConfiguracaoResponse
        {
            CodRoboConfiguracao = entity.CodRoboConfiguracao,
            CodRoboTipo = entity.CodRoboTipo,
            DsRoboTipo = dsRoboTipo,
            CodFilial = entity.CodFilial,
            DsFilialSigla = entity.DsFilialSigla,
            DsFilialNome = entity.DsFilialNome,
            DsCnpjFilial = entity.DsCnpjFilial,
            DsUsuarioPortal = entity.DsUsuarioPortal,
            DsSenhaPortal = entity.DsSenhaPortal,
            DsChaveVault = entity.DsChaveVault,
            DsCdPadrao = entity.DsCdPadrao,
            DsParametrosJson = entity.DsParametrosJson,
            VlTimeoutSegundos = entity.VlTimeoutSegundos,
            VlTentativasMax = entity.VlTentativasMax,
            DsEmailNotificacao = entity.DsEmailNotificacao,
            DsEmailCc = entity.DsEmailCc,
            FlSempreRascunho = entity.FlSempreRascunho,
            FlSalvaComErros = entity.FlSalvaComErros,
            FlAtivo = entity.FlAtivo,
            DtCriacao = entity.DtCriacao,
            DtAlteracao = entity.DtAlteracao
        };
    }
}
