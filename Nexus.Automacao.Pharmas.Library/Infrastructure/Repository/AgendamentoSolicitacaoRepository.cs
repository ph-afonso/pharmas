using System.Text;
using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class AgendamentoSolicitacaoRepository : BaseRepository, IAgendamentoSolicitacaoRepository
{
    public AgendamentoSolicitacaoRepository(IConfiguration configuration) : base(configuration)
    {
    }

    private const string BaseSelectSql = @"
        SELECT
            s.COD_AGENDAMENTO_SOLICITACAO AS CodAgendamentoSolicitacao,
            s.COD_ROBO_TIPO AS CodRoboTipo,
            s.COD_ROBO_CONFIGURACAO AS CodRoboConfiguracao,
            s.COD_AGENDAMENTO_STATUS AS CodAgendamentoStatus,
            s.DS_ORIGEM AS DsOrigem,
            s.COD_REFERENCIA_EXTERNA AS CodReferenciaExterna,
            s.DT_AGENDAMENTO_SOLICITADO AS DtAgendamentoSolicitado,
            s.DS_CD_DESTINO AS DsCdDestino,
            s.DS_DOCA AS DsDoca,
            s.DS_VEICULO AS DsVeiculo,
            s.NR_PALETES AS NrPaletes,
            s.DS_PARAMETROS_JSON AS DsParametrosJson,
            s.DS_PROTOCOLO_PORTAL AS DsProtocoloPortal,
            s.DS_VOUCHER AS DsVoucher,
            s.DT_AGENDAMENTO_CONFIRMADO AS DtAgendamentoConfirmado,
            s.NR_TENTATIVA_ATUAL AS NrTentativaAtual,
            s.DT_PROXIMA_TENTATIVA AS DtProximaTentativa,
            s.DS_ULTIMO_ERRO AS DsUltimoErro,
            s.FL_EXCLUIDO AS FlExcluido,
            s.DT_CRIACAO AS DtCriacao,
            s.DT_INICIO_PROCESSAMENTO AS DtInicioProcessamento,
            s.DT_FIM_PROCESSAMENTO AS DtFimProcessamento,
            s.COD_USUARIO_CRIACAO AS CodUsuarioCriacao,
            (SELECT COUNT(*) FROM TB_AGENDAMENTO_ITEM i WHERE i.COD_AGENDAMENTO_SOLICITACAO = s.COD_AGENDAMENTO_SOLICITACAO AND i.FL_EXCLUIDO = 0) AS TotalItems
        FROM TB_AGENDAMENTO_SOLICITACAO s";

    public async Task<AgendamentoSolicitacao?> GetByIdAsync(long id)
    {
        var sql = $@"{BaseSelectSql}
            WHERE s.COD_AGENDAMENTO_SOLICITACAO = @Id AND s.FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoSolicitacao>(sql, new { Id = id });
    }

    public async Task<AgendamentoSolicitacao?> GetByIdWithItemsAsync(long id)
    {
        var sql = $@"{BaseSelectSql}
            WHERE s.COD_AGENDAMENTO_SOLICITACAO = @Id AND s.FL_EXCLUIDO = 0;

            SELECT
                COD_AGENDAMENTO_ITEM AS CodAgendamentoItem,
                COD_AGENDAMENTO_SOLICITACAO AS CodAgendamentoSolicitacao,
                DS_CHAVE_NFE AS DsChaveNfe,
                DS_DANFE AS DsDanfe,
                DS_SERIE AS DsSerie,
                NR_NUMERO_NFE AS NrNumeroNfe,
                VL_TOTAL_NFE AS VlTotalNfe,
                DT_EMISSAO_NFE AS DtEmissaoNfe,
                NR_VOLUMES AS NrVolumes,
                VL_PESO_BRUTO AS VlPesoBruto,
                DS_NATUREZA_OPERACAO AS DsNaturezaOperacao,
                DS_FORNECEDOR AS DsFornecedor,
                DS_PEDIDO AS DsPedido,
                FL_PROCESSADO AS FlProcessado,
                DS_RESULTADO AS DsResultado,
                FL_EXCLUIDO AS FlExcluido,
                DT_CRIACAO AS DtCriacao
            FROM TB_AGENDAMENTO_ITEM
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id AND FL_EXCLUIDO = 0
            ORDER BY COD_AGENDAMENTO_ITEM";

        using var connection = CreateConnection();
        using var multi = await connection.QueryMultipleAsync(sql, new { Id = id });

        var solicitacao = await multi.ReadFirstOrDefaultAsync<AgendamentoSolicitacao>();
        if (solicitacao != null)
        {
            solicitacao.Items = (await multi.ReadAsync<AgendamentoItem>()).ToList();
        }

        return solicitacao;
    }

    public async Task<IEnumerable<AgendamentoSolicitacao>> GetByReferenciaExternaAsync(string referenciaExterna)
    {
        var sql = $@"{BaseSelectSql}
            WHERE s.COD_REFERENCIA_EXTERNA = @ReferenciaExterna AND s.FL_EXCLUIDO = 0
            ORDER BY s.DT_CRIACAO DESC";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoSolicitacao>(sql, new { ReferenciaExterna = referenciaExterna });
    }

    public async Task<(IEnumerable<AgendamentoSolicitacao> Items, int TotalCount)> GetPaginatedAsync(AgendamentoSolicitacaoFiltro filtro)
    {
        var whereBuilder = new StringBuilder("WHERE s.FL_EXCLUIDO = 0");
        var parameters = new DynamicParameters();

        if (filtro.CodRoboTipo.HasValue)
        {
            whereBuilder.Append(" AND s.COD_ROBO_TIPO = @CodRoboTipo");
            parameters.Add("CodRoboTipo", filtro.CodRoboTipo.Value);
        }

        if (filtro.CodRoboConfiguracao.HasValue)
        {
            whereBuilder.Append(" AND s.COD_ROBO_CONFIGURACAO = @CodRoboConfiguracao");
            parameters.Add("CodRoboConfiguracao", filtro.CodRoboConfiguracao.Value);
        }

        if (filtro.CodAgendamentoStatus.HasValue)
        {
            whereBuilder.Append(" AND s.COD_AGENDAMENTO_STATUS = @CodAgendamentoStatus");
            parameters.Add("CodAgendamentoStatus", filtro.CodAgendamentoStatus.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtro.CodReferenciaExterna))
        {
            whereBuilder.Append(" AND s.COD_REFERENCIA_EXTERNA = @CodReferenciaExterna");
            parameters.Add("CodReferenciaExterna", filtro.CodReferenciaExterna);
        }

        if (filtro.DtCriacaoInicio.HasValue)
        {
            whereBuilder.Append(" AND s.DT_CRIACAO >= @DtCriacaoInicio");
            parameters.Add("DtCriacaoInicio", filtro.DtCriacaoInicio.Value);
        }

        if (filtro.DtCriacaoFim.HasValue)
        {
            whereBuilder.Append(" AND s.DT_CRIACAO <= @DtCriacaoFim");
            parameters.Add("DtCriacaoFim", filtro.DtCriacaoFim.Value);
        }

        var offset = (filtro.Pagina - 1) * filtro.TamanhoPagina;
        parameters.Add("Offset", offset);
        parameters.Add("TamanhoPagina", filtro.TamanhoPagina);

        var countSql = $"SELECT COUNT(*) FROM TB_AGENDAMENTO_SOLICITACAO s {whereBuilder}";

        var dataSql = $@"{BaseSelectSql}
            {whereBuilder}
            ORDER BY s.DT_CRIACAO DESC
            OFFSET @Offset ROWS FETCH NEXT @TamanhoPagina ROWS ONLY";

        using var connection = CreateConnection();
        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
        var items = await connection.QueryAsync<AgendamentoSolicitacao>(dataSql, parameters);

        return (items, totalCount);
    }

    public async Task<IEnumerable<AgendamentoSolicitacao>> GetFilaPendenteAsync(int limit = 10)
    {
        var sql = $@"{BaseSelectSql}
            WHERE s.COD_AGENDAMENTO_STATUS = 1
              AND s.FL_EXCLUIDO = 0
              AND (s.DT_PROXIMA_TENTATIVA IS NULL OR s.DT_PROXIMA_TENTATIVA <= GETDATE())
            ORDER BY s.DT_CRIACAO
            OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoSolicitacao>(sql, new { Limit = limit });
    }

    public async Task<long> InsertAsync(AgendamentoSolicitacao entity)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_SOLICITACAO (
                COD_ROBO_TIPO, COD_ROBO_CONFIGURACAO, COD_AGENDAMENTO_STATUS,
                DS_ORIGEM, COD_REFERENCIA_EXTERNA, DT_AGENDAMENTO_SOLICITADO,
                DS_CD_DESTINO, DS_DOCA, DS_VEICULO, NR_PALETES,
                DS_PARAMETROS_JSON, NR_TENTATIVA_ATUAL, FL_EXCLUIDO, DT_CRIACAO,
                COD_USUARIO_CRIACAO
            ) VALUES (
                @CodRoboTipo, @CodRoboConfiguracao, 1,
                @DsOrigem, @CodReferenciaExterna, @DtAgendamentoSolicitado,
                @DsCdDestino, @DsDoca, @DsVeiculo, @NrPaletes,
                @DsParametrosJson, 0, 0, GETDATE(),
                @CodUsuarioCriacao
            );
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<long>(sql, entity);
    }

    public async Task<bool> UpdateStatusAsync(long id, int codStatus, string? ultimoErro = null, DateTime? proximaTentativa = null)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_SOLICITACAO SET
                COD_AGENDAMENTO_STATUS = @CodStatus,
                DS_ULTIMO_ERRO = @UltimoErro,
                DT_PROXIMA_TENTATIVA = @ProximaTentativa
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, CodStatus = codStatus, UltimoErro = ultimoErro, ProximaTentativa = proximaTentativa });
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateProtocoloAsync(long id, string protocolo, string? voucher, DateTime? dataConfirmada)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_SOLICITACAO SET
                DS_PROTOCOLO_PORTAL = @Protocolo,
                DS_VOUCHER = @Voucher,
                DT_AGENDAMENTO_CONFIRMADO = @DataConfirmada
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, Protocolo = protocolo, Voucher = voucher, DataConfirmada = dataConfirmada });
        return rowsAffected > 0;
    }

    public async Task<bool> IncrementTentativaAsync(long id)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_SOLICITACAO SET
                NR_TENTATIVA_ATUAL = NR_TENTATIVA_ATUAL + 1
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<bool> SetProcessamentoIniciadoAsync(long id)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_SOLICITACAO SET
                COD_AGENDAMENTO_STATUS = 2,
                DT_INICIO_PROCESSAMENTO = GETDATE()
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<bool> SetProcessamentoFinalizadoAsync(long id)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_SOLICITACAO SET
                DT_FIM_PROCESSAMENTO = GETDATE()
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<bool> CancelarAsync(long id)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_SOLICITACAO SET
                COD_AGENDAMENTO_STATUS = 7,
                DT_FIM_PROCESSAMENTO = GETDATE()
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id
              AND COD_AGENDAMENTO_STATUS IN (1, 4)
              AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateOcorrenciaAsync(long id, int codOcorrencia)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_SOLICITACAO SET
                COD_OCORRENCIA_NEWSITEX = @CodOcorrencia,
                FL_OCORRENCIA_REGISTRADA = 1,
                DT_ALTERACAO = GETDATE()
            WHERE COD_AGENDAMENTO_SOLICITACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, CodOcorrencia = codOcorrencia });
        return rowsAffected > 0;
    }
}
