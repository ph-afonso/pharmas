using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class UsuarioNewsitexRepository : NewsitexBaseRepository, IUsuarioNewsitexRepository
{
    public UsuarioNewsitexRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<Dictionary<int, string>> GetLoginsByCodigosAsync(IEnumerable<int> codigos)
    {
        var lista = codigos?.Where(c => c > 0).Distinct().ToList();
        if (lista == null || lista.Count == 0)
            return new Dictionary<int, string>();

        const string sql = @"
            SELECT COD_USUARIOS AS CodUsuario, LOGIN_USUARIOS AS Login
            FROM TB_USUARIOS WITH (NOLOCK)
            WHERE COD_USUARIOS IN @Codigos";

        using var connection = CreateConnection();
        var rows = await connection.QueryAsync<UsuarioLoginDto>(sql, new { Codigos = lista });

        return rows.ToDictionary(r => r.CodUsuario, r => r.Login ?? string.Empty);
    }

    private class UsuarioLoginDto
    {
        public int CodUsuario { get; set; }
        public string? Login { get; set; }
    }
}
