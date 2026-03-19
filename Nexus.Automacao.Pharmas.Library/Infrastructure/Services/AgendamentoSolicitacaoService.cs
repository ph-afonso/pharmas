using Microsoft.Extensions.Logging;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Services.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Services;

public class AgendamentoSolicitacaoService : IAgendamentoSolicitacaoService
{
    private readonly IAgendamentoSolicitacaoRepository _repository;
    private readonly IAgendamentoItemRepository _itemRepository;
    private readonly IAgendamentoStatusRepository _statusRepository;
    private readonly IRoboTipoRepository _roboTipoRepository;
    private readonly IRoboConfiguracaoRepository _configuracaoRepository;
    private readonly IUsuarioNewsitexRepository _usuarioRepository;
    private readonly ILogger<AgendamentoSolicitacaoService> _logger;

    public AgendamentoSolicitacaoService(
        IAgendamentoSolicitacaoRepository repository,
        IAgendamentoItemRepository itemRepository,
        IAgendamentoStatusRepository statusRepository,
        IRoboTipoRepository roboTipoRepository,
        IRoboConfiguracaoRepository configuracaoRepository,
        IUsuarioNewsitexRepository usuarioRepository,
        ILogger<AgendamentoSolicitacaoService> logger)
    {
        _repository = repository;
        _itemRepository = itemRepository;
        _statusRepository = statusRepository;
        _roboTipoRepository = roboTipoRepository;
        _configuracaoRepository = configuracaoRepository;
        _usuarioRepository = usuarioRepository;
        _logger = logger;
    }

    public async Task<AgendamentoSolicitacaoResponse?> GetByIdAsync(long id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return null;

        return await MapToResponseAsync(entity);
    }

    public async Task<AgendamentoSolicitacaoResponse?> GetByIdWithDetailsAsync(long id)
    {
        var entity = await _repository.GetByIdWithItemsAsync(id);
        if (entity == null) return null;

        return await MapToResponseAsync(entity, includeItems: true);
    }

    public async Task<PaginatedResponse<AgendamentoSolicitacaoResponse>> GetPaginatedAsync(AgendamentoSolicitacaoFiltro filtro)
    {
        var (entities, totalCount) = await _repository.GetPaginatedAsync(filtro);

        var statusDict = (await _statusRepository.GetAllAsync()).ToDictionary(s => s.CodAgendamentoStatus);
        var roboTipoDict = (await _roboTipoRepository.GetAllAsync()).ToDictionary(r => r.CodRoboTipo);
        var configuracaoDict = (await _configuracaoRepository.GetAllAsync()).ToDictionary(c => c.CodRoboConfiguracao);

        // Batch lookup de logins de usuário no NewSitex
        var codUsuarios = entities
            .Where(e => e.CodUsuarioCriacao.HasValue && e.CodUsuarioCriacao.Value > 0)
            .Select(e => e.CodUsuarioCriacao!.Value)
            .Distinct();
        var loginDict = await _usuarioRepository.GetLoginsByCodigosAsync(codUsuarios);

        var items = entities.Select(e =>
        {
            var resp = MapToResponse(e, statusDict, roboTipoDict, configuracaoDict);
            resp.CodUsuarioCriacao = e.CodUsuarioCriacao;
            if (e.CodUsuarioCriacao.HasValue && loginDict.TryGetValue(e.CodUsuarioCriacao.Value, out var login))
                resp.DsUsuarioCriacao = login;
            return resp;
        }).ToList();

        return new PaginatedResponse<AgendamentoSolicitacaoResponse>
        {
            Items = items,
            TotalItems = totalCount,
            Pagina = filtro.Pagina,
            TamanhoPagina = filtro.TamanhoPagina
        };
    }

    public async Task<AgendamentoSolicitacaoResponse> CreateAsync(CreateAgendamentoSolicitacaoRequest request)
    {
        _logger.LogInformation("Criando nova solicitacao de agendamento para RoboTipo={RoboTipo}, Configuracao={Configuracao}",
            request.CodRoboTipo, request.CodRoboConfiguracao);

        var entity = new AgendamentoSolicitacao
        {
            CodRoboTipo = request.CodRoboTipo,
            CodRoboConfiguracao = request.CodRoboConfiguracao,
            DsOrigem = request.DsOrigem,
            CodReferenciaExterna = request.CodReferenciaExterna,
            DtAgendamentoSolicitado = request.DtAgendamentoSolicitado,
            DsCdDestino = request.DsCdDestino,
            DsDoca = request.DsDoca,
            DsVeiculo = request.DsVeiculo,
            NrPaletes = request.NrPaletes,
            DsParametrosJson = request.DsParametrosJson,
            CodUsuarioCriacao = request.CodUsuarioCriacao
        };

        var solicitacaoId = await _repository.InsertAsync(entity);
        entity.CodAgendamentoSolicitacao = solicitacaoId;

        var items = request.Items.Select(i => new AgendamentoItem
        {
            CodAgendamentoSolicitacao = solicitacaoId,
            DsChaveNfe = i.DsChaveNfe,
            DsDanfe = i.DsDanfe,
            DsSerie = i.DsSerie,
            NrNumeroNfe = i.NrNumeroNfe,
            VlTotalNfe = i.VlTotalNfe,
            DtEmissaoNfe = i.DtEmissaoNfe,
            NrVolumes = i.NrVolumes,
            VlPesoBruto = i.VlPesoBruto,
            DsNaturezaOperacao = i.DsNaturezaOperacao,
            DsFornecedor = i.DsFornecedor,
            DsPedido = i.DsPedido
        }).ToList();

        await _itemRepository.InsertManyAsync(items);

        _logger.LogInformation("Solicitacao de agendamento criada com sucesso. Id={Id}, TotalItems={TotalItems}",
            solicitacaoId, items.Count);

        return await MapToResponseAsync(entity);
    }

    public async Task<bool> RetryAsync(long id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            _logger.LogWarning("Tentativa de retry em solicitacao inexistente. Id={Id}", id);
            return false;
        }

        // Permite retry apenas para status: Erro (4) ou Cancelado (5)
        if (entity.CodAgendamentoStatus != 4 && entity.CodAgendamentoStatus != 5)
        {
            _logger.LogWarning("Retry nao permitido para solicitacao com status={Status}. Id={Id}",
                entity.CodAgendamentoStatus, id);
            return false;
        }

        _logger.LogInformation("Reprocessando solicitacao. Id={Id}", id);
        return await _repository.UpdateStatusAsync(id, 1, null, null);
    }

    public async Task<bool> CancelAsync(long id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            _logger.LogWarning("Tentativa de cancelamento em solicitacao inexistente. Id={Id}", id);
            return false;
        }

        _logger.LogInformation("Cancelando solicitacao. Id={Id}", id);
        return await _repository.CancelarAsync(id);
    }

    private async Task<AgendamentoSolicitacaoResponse> MapToResponseAsync(AgendamentoSolicitacao entity, bool includeItems = false)
    {
        var status = await _statusRepository.GetByIdAsync(entity.CodAgendamentoStatus);
        var roboTipo = await _roboTipoRepository.GetByIdAsync(entity.CodRoboTipo);
        var configuracao = await _configuracaoRepository.GetByIdAsync(entity.CodRoboConfiguracao);

        var response = new AgendamentoSolicitacaoResponse
        {
            CodAgendamentoSolicitacao = entity.CodAgendamentoSolicitacao,
            CodRoboTipo = entity.CodRoboTipo,
            DsRoboTipo = roboTipo?.DsRoboTipo,
            CodRoboConfiguracao = entity.CodRoboConfiguracao,
            DsFilialSigla = configuracao?.DsFilialSigla,
            CodAgendamentoStatus = entity.CodAgendamentoStatus,
            DsAgendamentoStatus = status?.DsAgendamentoStatus,
            DsCorStatus = status?.DsCorHex,
            DsOrigem = entity.DsOrigem,
            CodReferenciaExterna = entity.CodReferenciaExterna,
            DtAgendamentoSolicitado = entity.DtAgendamentoSolicitado,
            DsCdDestino = entity.DsCdDestino,
            DsDoca = entity.DsDoca,
            DsVeiculo = entity.DsVeiculo,
            NrPaletes = entity.NrPaletes,
            DsProtocoloPortal = entity.DsProtocoloPortal,
            DsVoucher = entity.DsVoucher,
            DtAgendamentoConfirmado = entity.DtAgendamentoConfirmado,
            NrTentativaAtual = entity.NrTentativaAtual,
            DtProximaTentativa = entity.DtProximaTentativa,
            DsUltimoErro = entity.DsUltimoErro,
            DtCriacao = entity.DtCriacao,
            DtInicioProcessamento = entity.DtInicioProcessamento,
            DtFimProcessamento = entity.DtFimProcessamento,
            TotalItems = entity.Items?.Count ?? entity.TotalItems
        };

        if (includeItems && entity.Items != null)
        {
            response.Items = entity.Items.Select(MapItemToResponse).ToList();
        }

        return response;
    }

    private static AgendamentoSolicitacaoResponse MapToResponse(
        AgendamentoSolicitacao entity,
        Dictionary<int, AgendamentoStatus> statusDict,
        Dictionary<int, RoboTipo> roboTipoDict,
        Dictionary<int, RoboConfiguracao> configuracaoDict)
    {
        statusDict.TryGetValue(entity.CodAgendamentoStatus, out var status);
        roboTipoDict.TryGetValue(entity.CodRoboTipo, out var roboTipo);
        configuracaoDict.TryGetValue(entity.CodRoboConfiguracao, out var configuracao);

        return new AgendamentoSolicitacaoResponse
        {
            CodAgendamentoSolicitacao = entity.CodAgendamentoSolicitacao,
            CodRoboTipo = entity.CodRoboTipo,
            DsRoboTipo = roboTipo?.DsRoboTipo,
            CodRoboConfiguracao = entity.CodRoboConfiguracao,
            DsFilialSigla = configuracao?.DsFilialSigla,
            CodAgendamentoStatus = entity.CodAgendamentoStatus,
            DsAgendamentoStatus = status?.DsAgendamentoStatus,
            DsCorStatus = status?.DsCorHex,
            DsOrigem = entity.DsOrigem,
            CodReferenciaExterna = entity.CodReferenciaExterna,
            DtAgendamentoSolicitado = entity.DtAgendamentoSolicitado,
            DsCdDestino = entity.DsCdDestino,
            DsDoca = entity.DsDoca,
            DsVeiculo = entity.DsVeiculo,
            NrPaletes = entity.NrPaletes,
            DsProtocoloPortal = entity.DsProtocoloPortal,
            DsVoucher = entity.DsVoucher,
            DtAgendamentoConfirmado = entity.DtAgendamentoConfirmado,
            NrTentativaAtual = entity.NrTentativaAtual,
            DtProximaTentativa = entity.DtProximaTentativa,
            DsUltimoErro = entity.DsUltimoErro,
            DtCriacao = entity.DtCriacao,
            DtInicioProcessamento = entity.DtInicioProcessamento,
            DtFimProcessamento = entity.DtFimProcessamento,
            TotalItems = entity.Items?.Count ?? entity.TotalItems
        };
    }

    private static AgendamentoItemResponse MapItemToResponse(AgendamentoItem item)
    {
        return new AgendamentoItemResponse
        {
            CodAgendamentoItem = item.CodAgendamentoItem,
            DsChaveNfe = item.DsChaveNfe,
            DsDanfe = item.DsDanfe,
            DsSerie = item.DsSerie,
            NrNumeroNfe = item.NrNumeroNfe,
            VlTotalNfe = item.VlTotalNfe,
            DtEmissaoNfe = item.DtEmissaoNfe,
            NrVolumes = item.NrVolumes,
            VlPesoBruto = item.VlPesoBruto,
            DsFornecedor = item.DsFornecedor,
            DsPedido = item.DsPedido,
            FlProcessado = item.FlProcessado,
            DsResultado = item.DsResultado
        };
    }
}
