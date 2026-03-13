using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface INfeProdutoRepository
{
    Task<IEnumerable<NfeProduto>> GetProdutosByChaveNfeAsync(string chaveNfe);
    Task<IEnumerable<NfeProduto>> GetProdutosByChavesNfeAsync(IEnumerable<string> chavesNfe);
}
