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
            WHERE FL_EXCLUIDO = 0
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
            WHERE COD_ROBO_TIPO = @Id AND FL_EXCLUIDO = 0";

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
            WHERE DS_ROBO_TIPO = @Nome AND FL_EXCLUIDO = 0";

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
            WHERE FL_ATIVO = 1 AND FL_EXCLUIDO = 0
            ORDER BY DS_ROBO_TIPO";

        using var connection = CreateConnection();
        return await connection.QueryAsync<RoboTipo>(sql);
    }

    public async Task<int> InsertAsync(RoboTipo entity)
    {
        const string sql = @"
            INSERT INTO TB_ROBO_TIPO (
                DS_ROBO_TIPO, DS_PORTAL_URL, DS_PORTAL_NOME,
                NM_CLASSE_HANDLER, FL_ATIVO, FL_EXCLUIDO, DT_CRIACAO
            ) VALUES (
                @DsRoboTipo, @DsPortalUrl, @DsPortalNome,
                @NmClasseHandler, @FlAtivo, 0, GETDATE()
            );
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, entity);
    }

    public async Task<bool> UpdateAsync(RoboTipo entity)
    {
        const string sql = @"
            UPDATE TB_ROBO_TIPO SET
                DS_ROBO_TIPO = @DsRoboTipo,
                DS_PORTAL_URL = @DsPortalUrl,
                DS_PORTAL_NOME = @DsPortalNome,
                NM_CLASSE_HANDLER = @NmClasseHandler,
                FL_ATIVO = @FlAtivo,
                DT_ALTERACAO = GETDATE()
            WHERE COD_ROBO_TIPO = @CodRoboTipo AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, entity);
        return rowsAffected > 0;
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        const string sql = @"
            UPDATE TB_ROBO_TIPO SET
                FL_EXCLUIDO = 1,
                DT_ALTERACAO = GETDATE()
            WHERE COD_ROBO_TIPO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}
