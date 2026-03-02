using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class AgendamentoScreenshotRepository : BaseRepository, IAgendamentoScreenshotRepository
{
    public AgendamentoScreenshotRepository(IConfiguration configuration) : base(configuration)
    {
    }

    private const string BaseSelectSql = @"
        SELECT
            COD_AGENDAMENTO_SCREENSHOT AS CodAgendamentoScreenshot,
            COD_AGENDAMENTO_EXECUCAO AS CodAgendamentoExecucao,
            COD_AGENDAMENTO_LOG AS CodAgendamentoLog,
            NR_SEQUENCIA AS NrSequencia,
            DT_CAPTURA AS DtCaptura,
            DS_DESCRICAO AS DsDescricao,
            DS_CAMINHO_ARQUIVO AS DsCaminhoArquivo,
            DS_CAMINHO_RELATIVO AS DsCaminhoRelativo,
            VL_TAMANHO_BYTES AS VlTamanhoBytes,
            DS_URL_PAGINA AS DsUrlPagina,
            DS_ETAPA AS DsEtapa,
            FL_ERRO AS FlErro
        FROM TB_AGENDAMENTO_SCREENSHOT";

    public async Task<AgendamentoScreenshot?> GetByIdAsync(long id)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_SCREENSHOT = @Id";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoScreenshot>(sql, new { Id = id });
    }

    public async Task<IEnumerable<AgendamentoScreenshot>> GetByExecucaoIdAsync(long codExecucao)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_EXECUCAO = @CodExecucao
            ORDER BY NR_SEQUENCIA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoScreenshot>(sql, new { CodExecucao = codExecucao });
    }

    public async Task<IEnumerable<AgendamentoScreenshot>> GetErrosByExecucaoIdAsync(long codExecucao)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_EXECUCAO = @CodExecucao AND FL_ERRO = 1
            ORDER BY NR_SEQUENCIA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoScreenshot>(sql, new { CodExecucao = codExecucao });
    }

    public async Task<int> GetProximaSequenciaAsync(long codExecucao)
    {
        const string sql = @"
            SELECT ISNULL(MAX(NR_SEQUENCIA), 0) + 1
            FROM TB_AGENDAMENTO_SCREENSHOT
            WHERE COD_AGENDAMENTO_EXECUCAO = @CodExecucao";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { CodExecucao = codExecucao });
    }

    public async Task<long> InsertAsync(AgendamentoScreenshot entity)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_SCREENSHOT (
                COD_AGENDAMENTO_EXECUCAO, COD_AGENDAMENTO_LOG, NR_SEQUENCIA,
                DT_CAPTURA, DS_DESCRICAO, DS_CAMINHO_ARQUIVO, DS_CAMINHO_RELATIVO,
                VL_TAMANHO_BYTES, DS_URL_PAGINA, DS_ETAPA, FL_ERRO
            ) VALUES (
                @CodAgendamentoExecucao, @CodAgendamentoLog, @NrSequencia,
                GETDATE(), @DsDescricao, @DsCaminhoArquivo, @DsCaminhoRelativo,
                @VlTamanhoBytes, @DsUrlPagina, @DsEtapa, @FlErro
            );
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<long>(sql, entity);
    }
}
