using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IAgendamentoSolicitacaoRepository
{
    Task<AgendamentoSolicitacao?> GetByIdAsync(long id);
    Task<AgendamentoSolicitacao?> GetByIdWithItemsAsync(long id);
    Task<IEnumerable<AgendamentoSolicitacao>> GetByReferenciaExternaAsync(string referenciaExterna);
    Task<(IEnumerable<AgendamentoSolicitacao> Items, int TotalCount)> GetPaginatedAsync(AgendamentoSolicitacaoFiltro filtro);
    Task<IEnumerable<AgendamentoSolicitacao>> GetFilaPendenteAsync(int limit = 10);
    Task<long> InsertAsync(AgendamentoSolicitacao entity);
    Task<bool> UpdateStatusAsync(long id, int codStatus, string? ultimoErro = null, DateTime? proximaTentativa = null);
    Task<bool> UpdateProtocoloAsync(long id, string protocolo, string? voucher, DateTime? dataConfirmada);
    Task<bool> IncrementTentativaAsync(long id);
    Task<bool> SetProcessamentoIniciadoAsync(long id);
    Task<bool> SetProcessamentoFinalizadoAsync(long id);
    Task<bool> CancelarAsync(long id);
    Task<bool> UpdateOcorrenciaAsync(long id, int codOcorrencia);
}
