using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class AgendamentoExecucaoRepository : BaseRepository, IAgendamentoExecucaoRepository
{
    public AgendamentoExecucaoRepository(IConfiguration configuration) : base(configuration)
    {
    }

    private const string BaseSelectSql = @"
        SELECT
            COD_AGENDAMENTO_EXECUCAO AS CodAgendamentoExecucao,
            COD_AGENDAMENTO_SOLICITACAO AS CodAgendamentoSolicitacao,
            NR_TENTATIVA AS NrTentativa,
            DS_WORKER_ID AS DsWorkerId,
            DS_MAQUINA AS DsMaquina,
            DS_CORRELATION_ID AS DsCorrelationId,
            DT_INICIO AS DtInicio,
            DT_FIM AS DtFim,
            VL_DURACAO_MS AS VlDuracaoMs,
            FL_SUCESSO AS FlSucesso,
            DS_RESULTADO AS DsResultado,
            DS_ERRO_MENSAGEM AS DsErroMensagem,
            DS_ERRO_STACK_TRACE AS DsErroStackTrace,
            DS_ERRO_TIPO AS DsErroTipo,
            DS_SCREENSHOT_PATH AS DsScreenshotPath,
            NR_SCREENSHOTS_TOTAL AS NrScreenshotsTotal,
            VL_MEMORIA_MB_INICIO AS VlMemoriaMbInicio,
            VL_MEMORIA_MB_FIM AS VlMemoriaMbFim,
            NR_PAGINAS_NAVEGADAS AS NrPaginasNavegadas,
            FL_EXCLUIDO AS FlExcluido
        FROM TB_AGENDAMENTO_EXECUCAO";

    public async Task<AgendamentoExecucao?> GetByIdAsync(long id)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_EXECUCAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoExecucao>(sql, new { Id = id });
    }

    public async Task<AgendamentoExecucao?> GetByIdWithLogsAsync(long id)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_EXECUCAO = @Id AND FL_EXCLUIDO = 0;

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
            FROM TB_AGENDAMENTO_LOG
            WHERE COD_AGENDAMENTO_EXECUCAO = @Id
            ORDER BY NR_SEQUENCIA";

        using var connection = CreateConnection();
        using var multi = await connection.QueryMultipleAsync(sql, new { Id = id });

        var execucao = await multi.ReadFirstOrDefaultAsync<AgendamentoExecucao>();
        if (execucao != null)
        {
            execucao.Logs = (await multi.ReadAsync<AgendamentoLog>()).ToList();
        }

        return execucao;
    }

    public async Task<IEnumerable<AgendamentoExecucao>> GetBySolicitacaoIdAsync(long codSolicitacao)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_SOLICITACAO = @CodSolicitacao AND FL_EXCLUIDO = 0
            ORDER BY NR_TENTATIVA DESC";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoExecucao>(sql, new { CodSolicitacao = codSolicitacao });
    }

    public async Task<AgendamentoExecucao?> GetUltimaExecucaoAsync(long codSolicitacao)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_SOLICITACAO = @CodSolicitacao AND FL_EXCLUIDO = 0
            ORDER BY NR_TENTATIVA DESC
            OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoExecucao>(sql, new { CodSolicitacao = codSolicitacao });
    }

    public async Task<long> InsertAsync(AgendamentoExecucao entity)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_EXECUCAO (
                COD_AGENDAMENTO_SOLICITACAO, NR_TENTATIVA, DS_WORKER_ID, DS_MAQUINA,
                DS_CORRELATION_ID, DT_INICIO, VL_MEMORIA_MB_INICIO, NR_SCREENSHOTS_TOTAL,
                NR_PAGINAS_NAVEGADAS, FL_EXCLUIDO
            ) VALUES (
                @CodAgendamentoSolicitacao, @NrTentativa, @DsWorkerId, @DsMaquina,
                @DsCorrelationId, GETDATE(), @VlMemoriaMbInicio, 0, 0, 0
            );
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<long>(sql, entity);
    }

    public async Task<bool> UpdateResultadoAsync(long id, bool sucesso, string? resultado, string? erroMensagem, string? erroStackTrace, string? erroTipo)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_EXECUCAO SET
                FL_SUCESSO = @Sucesso,
                DS_RESULTADO = @Resultado,
                DS_ERRO_MENSAGEM = @ErroMensagem,
                DS_ERRO_STACK_TRACE = @ErroStackTrace,
                DS_ERRO_TIPO = @ErroTipo
            WHERE COD_AGENDAMENTO_EXECUCAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, Sucesso = sucesso, Resultado = resultado, ErroMensagem = erroMensagem, ErroStackTrace = erroStackTrace, ErroTipo = erroTipo });
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateFinalizacaoAsync(long id, DateTime dtFim, long duracaoMs, int paginasNavegadas)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_EXECUCAO SET
                DT_FIM = @DtFim,
                VL_DURACAO_MS = @DuracaoMs,
                NR_PAGINAS_NAVEGADAS = @PaginasNavegadas
            WHERE COD_AGENDAMENTO_EXECUCAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, DtFim = dtFim, DuracaoMs = duracaoMs, PaginasNavegadas = paginasNavegadas });
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateScreenshotPathAsync(long id, string screenshotPath, int totalScreenshots)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_EXECUCAO SET
                DS_SCREENSHOT_PATH = @ScreenshotPath,
                NR_SCREENSHOTS_TOTAL = @TotalScreenshots
            WHERE COD_AGENDAMENTO_EXECUCAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, ScreenshotPath = screenshotPath, TotalScreenshots = totalScreenshots });
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateMemoriaFimAsync(long id, int memoriaMb)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_EXECUCAO SET
                VL_MEMORIA_MB_FIM = @MemoriaMb
            WHERE COD_AGENDAMENTO_EXECUCAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, MemoriaMb = memoriaMb });
        return rowsAffected > 0;
    }
}
