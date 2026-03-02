using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class AgendamentoItemRepository : BaseRepository, IAgendamentoItemRepository
{
    public AgendamentoItemRepository(IConfiguration configuration) : base(configuration)
    {
    }

    private const string BaseSelectSql = @"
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
        FROM TB_AGENDAMENTO_ITEM";

    public async Task<AgendamentoItem?> GetByIdAsync(long id)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_ITEM = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoItem>(sql, new { Id = id });
    }

    public async Task<IEnumerable<AgendamentoItem>> GetBySolicitacaoIdAsync(long codSolicitacao)
    {
        var sql = $@"{BaseSelectSql}
            WHERE COD_AGENDAMENTO_SOLICITACAO = @CodSolicitacao AND FL_EXCLUIDO = 0
            ORDER BY COD_AGENDAMENTO_ITEM";

        using var connection = CreateConnection();
        return await connection.QueryAsync<AgendamentoItem>(sql, new { CodSolicitacao = codSolicitacao });
    }

    public async Task<AgendamentoItem?> GetByChaveNfeAsync(string chaveNfe)
    {
        var sql = $@"{BaseSelectSql}
            WHERE DS_CHAVE_NFE = @ChaveNfe AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AgendamentoItem>(sql, new { ChaveNfe = chaveNfe });
    }

    public async Task<long> InsertAsync(AgendamentoItem entity)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_ITEM (
                COD_AGENDAMENTO_SOLICITACAO, DS_CHAVE_NFE, DS_DANFE, DS_SERIE,
                NR_NUMERO_NFE, VL_TOTAL_NFE, DT_EMISSAO_NFE, NR_VOLUMES,
                VL_PESO_BRUTO, DS_NATUREZA_OPERACAO, DS_FORNECEDOR, DS_PEDIDO,
                FL_PROCESSADO, FL_EXCLUIDO, DT_CRIACAO
            ) VALUES (
                @CodAgendamentoSolicitacao, @DsChaveNfe, @DsDanfe, @DsSerie,
                @NrNumeroNfe, @VlTotalNfe, @DtEmissaoNfe, @NrVolumes,
                @VlPesoBruto, @DsNaturezaOperacao, @DsFornecedor, @DsPedido,
                0, 0, GETDATE()
            );
            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<long>(sql, entity);
    }

    public async Task<bool> InsertManyAsync(IEnumerable<AgendamentoItem> entities)
    {
        const string sql = @"
            INSERT INTO TB_AGENDAMENTO_ITEM (
                COD_AGENDAMENTO_SOLICITACAO, DS_CHAVE_NFE, DS_DANFE, DS_SERIE,
                NR_NUMERO_NFE, VL_TOTAL_NFE, DT_EMISSAO_NFE, NR_VOLUMES,
                VL_PESO_BRUTO, DS_NATUREZA_OPERACAO, DS_FORNECEDOR, DS_PEDIDO,
                FL_PROCESSADO, FL_EXCLUIDO, DT_CRIACAO
            ) VALUES (
                @CodAgendamentoSolicitacao, @DsChaveNfe, @DsDanfe, @DsSerie,
                @NrNumeroNfe, @VlTotalNfe, @DtEmissaoNfe, @NrVolumes,
                @VlPesoBruto, @DsNaturezaOperacao, @DsFornecedor, @DsPedido,
                0, 0, GETDATE()
            )";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, entities);
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateResultadoAsync(long id, bool processado, string? resultado)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_ITEM SET
                FL_PROCESSADO = @Processado,
                DS_RESULTADO = @Resultado
            WHERE COD_AGENDAMENTO_ITEM = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, Processado = processado, Resultado = resultado });
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateResultadosByChaveNfeAsync(long codSolicitacao, string chaveNfe, bool processado, string? resultado)
    {
        const string sql = @"
            UPDATE TB_AGENDAMENTO_ITEM SET
                FL_PROCESSADO = @Processado,
                DS_RESULTADO = @Resultado
            WHERE COD_AGENDAMENTO_SOLICITACAO = @CodSolicitacao
              AND DS_CHAVE_NFE = @ChaveNfe
              AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { CodSolicitacao = codSolicitacao, ChaveNfe = chaveNfe, Processado = processado, Resultado = resultado });
        return rowsAffected > 0;
    }
}
