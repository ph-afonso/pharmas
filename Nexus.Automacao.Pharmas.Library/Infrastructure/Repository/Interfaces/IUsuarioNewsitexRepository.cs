namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

public interface IUsuarioNewsitexRepository
{
    Task<Dictionary<int, string>> GetLoginsByCodigosAsync(IEnumerable<int> codigos);
}
