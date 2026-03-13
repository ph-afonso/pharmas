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
            ORDER BY COD_AGENDAMENTO_STATUS";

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
            WHERE COD_AGENDAMENTO_STATUS = @Id";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoStatus>(sql, new { Id = id });
    }
}
