using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class AgendamentoLogRepository : BaseRepository, IAgendamentoLogRepository
{
    public AgendamentoLogRepository(IConfiguration configuration) : base(configuration)
    {
    }

    private const string BaseSelectSql = @"
        SELECT
            COD_AGENDAMENTO_LOG AS CodAgendamentoLog,
            COD_AGENDAMENTO_EXECUCAO AS CodAgendamentoExecucao,
            NR_SEQUENCIA AS NrSequencia,
            DT_TIMESTAMP AS DtTimestamp,
            DS_NIVEL AS DsNivel,
            DS_ETAPA AS DsEtapa,
            DS_ACAO AS DsAcao,
            DS_MENSAGEM AS DsMensagem,
            DS_DADOS_ENTRADA_JSON AS DsDadosEntradaJson,
            DS_DADOS_SAIDA_JSON AS DsDadosSaidaJson,
            DS_ELEMENTO_SELETOR AS DsElementoSeletor,
            DS_ELEMENTO_VALOR AS DsElementoValor,
            VL_DURACAO_MS AS VlDuracaoMs,
            DS_SCREENSHOT_PATH AS DsScreenshotPath,
            FL_SCREENSHOT_ERRO AS FlScreenshotErro,
            DS_ERRO_TIPO AS DsErroTipo,
            DS_ERRO_MENSAGEM AS DsErroMensagem
        FROM TB_AGENDAMENTO_LOG";

    public async Task<AgendamentoLog?> GetByIdAsync(long id)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_LOG = @Id";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoLog>(sql, new { Id = id });
    }

    public async Task<IEnumerable<AgendamentoLog>> GetByExecucaoIdAsync(long codExecucao)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_EXECUCAO = @CodExecucao
            ORDER BY NR_SEQUENCIA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoLog>(sql, new { CodExecucao = codExecucao });
    }

    public async Task<IEnumerable<AgendamentoLog>> GetByExecucaoIdAndEtapaAsync(long codExecucao, string etapa)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_EXECUCAO = @CodExecucao AND DS_ETAPA = @Etapa
            ORDER BY NR_SEQUENCIA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoLog>(sql, new { CodExecucao = codExecucao, Etapa = etapa });
    }

    public async Task<IEnumerable<AgendamentoLog>> GetErrosByExecucaoIdAsync(long codExecucao)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_EXECUCAO = @CodExecucao AND DS_NIVEL = 'ERROR'
            ORDER BY NR_SEQUENCIA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoLog>(sql, new { CodExecucao = codExecucao });
    }

    public async Task<int> GetProximaSequenciaAsync(long codExecucao)
    {
        const string sql = @"
            SELECT ISNULL(MAX(NR_SEQUENCIA), 0) + 1
            FROM TB_AGENDAMENTO_LOG
            WHERE COD_AGENDAMENTO_EXECUCAO = @CodExecucao";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { CodExecucao = codExecucao });
    }

    public async Task<long> InsertAsync(AgendamentoLog entity)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_LOG (
                COD_AGENDAMENTO_EXECUCAO, NR_SEQUENCIA, DT_TIMESTAMP, DS_NIVEL,
                DS_ETAPA, DS_ACAO, DS_MENSAGEM, DS_DADOS_ENTRADA_JSON,
                DS_DADOS_SAIDA_JSON, DS_ELEMENTO_SELETOR, DS_ELEMENTO_VALOR,
                VL_DURACAO_MS, DS_SCREENSHOT_PATH, FL_SCREENSHOT_ERRO,
                DS_ERRO_TIPO, DS_ERRO_MENSAGEM
            ) VALUES (
                @CodAgendamentoExecucao, @NrSequencia, GETDATE(), @DsNivel,
                @DsEtapa, @DsAcao, @DsMensagem, @DsDadosEntradaJson,
                @DsDadosSaidaJson, @DsElementoSeletor, @DsElementoValor,
                @VlDuracaoMs, @DsScreenshotPath, @FlScreenshotErro,
                @DsErroTipo, @DsErroMensagem
            );
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<long>(sql, entity);
    }

    public async Task<bool> InsertManyAsync(IEnumerable<AgendamentoLog> entities)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_LOG (
                COD_AGENDAMENTO_EXECUCAO, NR_SEQUENCIA, DT_TIMESTAMP, DS_NIVEL,
                DS_ETAPA, DS_ACAO, DS_MENSAGEM, DS_DADOS_ENTRADA_JSON,
                DS_DADOS_SAIDA_JSON, DS_ELEMENTO_SELETOR, DS_ELEMENTO_VALOR,
                VL_DURACAO_MS, DS_SCREENSHOT_PATH, FL_SCREENSHOT_ERRO,
                DS_ERRO_TIPO, DS_ERRO_MENSAGEM
            ) VALUES (
                @CodAgendamentoExecucao, @NrSequencia, GETDATE(), @DsNivel,
                @DsEtapa, @DsAcao, @DsMensagem, @DsDadosEntradaJson,
                @DsDadosSaidaJson, @DsElementoSeletor, @DsElementoValor,
                @VlDuracaoMs, @DsScreenshotPath, @FlScreenshotErro,
                @DsErroTipo, @DsErroMensagem
            )";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, entities);
        return rowsAffected > 0;
    }
}
