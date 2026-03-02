using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class RoboTipoRepository : BaseRepository, IRoboTipoRepository
{
    public RoboTipoRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<IEnumerable<RoboTipo>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                COD_ROBO_TIPO AS CodRoboTipo,
                DS_ROBO_TIPO AS DsRoboTipo,
                DS_PORTAL_URL AS DsPortalUrl,
                DS_PORTAL_NOME AS DsPortalNome,
                NM_CLASSE_HANDLER AS NmClasseHandler,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao
            FROM TB_ROBO_TIPO
            ORDER BY DS_ROBO_TIPO";

        using var connection = CreateConnection();
        return await connection.QueryAsync<RoboTipo>(sql);
    }

    public async Task<RoboTipo?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                COD_ROBO_TIPO AS CodRoboTipo,
                DS_ROBO_TIPO AS DsRoboTipo,
                DS_PORTAL_URL AS DsPortalUrl,
                DS_PORTAL_NOME AS DsPortalNome,
                NM_CLASSE_HANDLER AS NmClasseHandler,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao
            FROM TB_ROBO_TIPO
            WHERE COD_ROBO_TIPO = @Id";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<RoboTipo>(sql, new { Id = id });
    }

    public async Task<RoboTipo?> GetByNomeAsync(string nome)
    {
        const string sql = @"
            SELECT
                COD_ROBO_TIPO AS CodRoboTipo,
                DS_ROBO_TIPO AS DsRoboTipo,
                DS_PORTAL_URL AS DsPortalUrl,
                DS_PORTAL_NOME AS DsPortalNome,
                NM_CLASSE_HANDLER AS NmClasseHandler,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao
            FROM TB_ROBO_TIPO
            WHERE DS_ROBO_TIPO = @Nome";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<RoboTipo>(sql, new { Nome = nome });
    }

    public async Task<IEnumerable<RoboTipo>> GetAtivosAsync()
    {
        const string sql = @"
            SELECT
                COD_ROBO_TIPO AS CodRoboTipo,
                DS_ROBO_TIPO AS DsRoboTipo,
                DS_PORTAL_URL AS DsPortalUrl,
                DS_PORTAL_NOME AS DsPortalNome,
                NM_CLASSE_HANDLER AS NmClasseHandler,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao
            FROM TB_ROBO_TIPO
            WHERE FL_ATIVO = 1
            ORDER BY DS_ROBO_TIPO";

        using var connection = CreateConnection();
        return await connection.QueryAsync<RoboTipo>(sql);
    }
}
