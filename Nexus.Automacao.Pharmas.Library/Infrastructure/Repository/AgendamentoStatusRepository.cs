using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class AgendamentoStatusRepository : BaseRepository, IAgendamentoStatusRepository
{
    public AgendamentoStatusRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<IEnumerable<AgendamentoStatus>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                COD_AGENDAMENTO_STATUS AS CodAgendamentoStatus,
                DS_AGENDAMENTO_STATUS AS DsAgendamentoStatus,
                DS_DESCRICAO AS DsDescricao,
                DS_COR_HEX AS DsCorHex,
                FL_TERMINAL AS FlTerminal,
                FL_PERMITE_RETRY AS FlPermiteRetry,
                NR_ORDEM AS NrOrdem
            FROM TB_AGENDAMENTO_STATUS
            WHERE FL_EXCLUIDO = 0
            ORDER BY NR_ORDEM";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoStatus>(sql);
    }

    public async Task<AgendamentoStatus?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                COD_AGENDAMENTO_STATUS AS CodAgendamentoStatus,
                DS_AGENDAMENTO_STATUS AS DsAgendamentoStatus,
                DS_DESCRICAO AS DsDescricao,
                DS_COR_HEX AS DsCorHex,
                FL_TERMINAL AS FlTerminal,
                FL_PERMITE_RETRY AS FlPermiteRetry,
                NR_ORDEM AS NrOrdem
            FROM TB_AGENDAMENTO_STATUS
            WHERE COD_AGENDAMENTO_STATUS = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoStatus>(sql, new { Id = id });
    }

    public async Task InsertAsync(AgendamentoStatus entity)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_STATUS (
                COD_AGENDAMENTO_STATUS, DS_AGENDAMENTO_STATUS, DS_DESCRICAO,
                DS_COR_HEX, FL_TERMINAL, FL_PERMITE_RETRY, NR_ORDEM, FL_EXCLUIDO
            ) VALUES (
                @CodAgendamentoStatus, @DsAgendamentoStatus, @DsDescricao,
                @DsCorHex, @FlTerminal, @FlPermiteRetry, @NrOrdem, 0
            )";

        using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, entity);
    }

    public async Task<bool> UpdateAsync(AgendamentoStatus entity)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_STATUS SET
                DS_AGENDAMENTO_STATUS = @DsAgendamentoStatus,
                DS_DESCRICAO = @DsDescricao,
                DS_COR_HEX = @DsCorHex,
                FL_TERMINAL = @FlTerminal,
                FL_PERMITE_RETRY = @FlPermiteRetry,
                NR_ORDEM = @NrOrdem
            WHERE COD_AGENDAMENTO_STATUS = @CodAgendamentoStatus AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, entity);
        return rowsAffected > 0;
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_STATUS SET
                FL_EXCLUIDO = 1
            WHERE COD_AGENDAMENTO_STATUS = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}
