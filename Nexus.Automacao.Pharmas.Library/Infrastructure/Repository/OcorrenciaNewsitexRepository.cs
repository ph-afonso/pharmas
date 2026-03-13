using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

/// <summary>
/// Repositorio para operacoes de ocorrencias no banco Newsitex (FemsaZeus).
/// Usa a NewsitexConnection para acessar as tabelas de ocorrencias, conhecimentos e notas fiscais.
/// </summary>
public class OcorrenciaNewsitexRepository : NewsitexBaseRepository, IOcorrenciaNewsitexRepository
{
    private readonly ILogger<OcorrenciaNewsitexRepository> _logger;

    public OcorrenciaNewsitexRepository(IConfiguration configuration, ILogger<OcorrenciaNewsitexRepository> logger)
        : base(configuration)
    {
        _logger = logger;
    }

    public async Task<OcorrenciaAbertaDto?> GetOcorrenciaAbertaAsync(string chaveNfe)
    {
        const string sql = @"
            SELECT TOP 1
                ONF.COD_OCORRENCIAS_TIPO_EJ AS CodOcorrenciaTipo,
                FIL.IDENT_FILIAIS AS IdentFilial,
                OCO.NR_OCORRENCIAS AS NrOcorrencia,
                OCO.OBS_OCORRENCIAS AS Observacao,
                ONF.DT_AGENDAMENTO_ENTREGA_OCORRENCIAS_NOTAS_FISCAIS AS DataAgendamento,
                ONF.HR_AGENDAMENTO_INICIAL_OCORRENCIAS_NOTAS_FISCAIS AS HoraAgendamento
            FROM TB_NOTAS_FISCAIS NF WITH (NOLOCK)
            INNER JOIN TB_OCORRENCIAS_NOTAS_FISCAIS ONF WITH (NOLOCK) ON ONF.ID_NOTA = NF.ID
            INNER JOIN TB_OCORRENCIAS OCO WITH (NOLOCK) ON OCO.COD_OCORRENCIAS = ONF.COD_OCORRENCIAS
            INNER JOIN TB_FILIAIS FIL WITH (NOLOCK) ON FIL.COD_FILIAIS = OCO.COD_FILIAIS
            WHERE ONF.DT_SOLUCAO_OCORRENCIAS_NOTAS_FISCAIS IS NULL
              AND NF.DT_ENTREGA_NOTAS_FISCAIS IS NULL
              AND NF.CHAVE_NFE = @ChaveNfe
            ORDER BY OCO.COD_OCORRENCIAS DESC";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<OcorrenciaAbertaDto>(sql, new { ChaveNfe = chaveNfe });
    }

    public async Task<DadosConhecimentoDto?> GetDadosConhecimentoAsync(string chaveNfe)
    {
        const string sql = @"
            SELECT TOP 1
                CTE.COD_CONHECIMENTOS AS CodConhecimentos,
                FIL.IDENT_FILIAIS AS IdentFilial,
                CTE.NR_IMPRESSO_CONHECIMENTOS AS NrImpressoConhecimentos,
                FIL.COD_FILIAIS AS CodFilial
            FROM TB_CONHECIMENTOS CTE WITH (NOLOCK)
            INNER JOIN TB_CONHECIMENTOS_NOTAS_FISCAIS CNF WITH (NOLOCK) ON CNF.COD_CONHECIMENTOS = CTE.COD_CONHECIMENTOS
            INNER JOIN TB_FILIAIS FIL WITH (NOLOCK) ON FIL.COD_FILIAIS = CTE.COD_FILIAIS
            INNER JOIN TB_NOTAS_FISCAIS NF WITH (NOLOCK) ON NF.ID = CNF.ID_NOTA
            WHERE NF.CHAVE_NFE = @ChaveNfe
              AND CTE.DT_ENTREGA_CONHECIMENTOS IS NULL";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<DadosConhecimentoDto>(sql, new { ChaveNfe = chaveNfe });
    }

    public async Task EncerrarOcorrenciaAsync(int codConhecimentos, int codUsuario, int codFilial, int codOcorrenciaTipo)
    {
        const string sql = @"
            DECLARE @DATETIME DATETIME = GETDATE();

            EXEC PR_ENCERRA_OCORRENCIAS_MASSA
                @COD_CONHECIMENTOS = @CodConhecimentos,
                @COD_USUARIOS = @CodUsuario,
                @DT_FUSO_HORARIO = @DATETIME,
                @SESSION_ID = 'RPA',
                @COD_FILIAIS = @CodFilial,
                @COD_OCORRENCIAS_TIPO = @CodOcorrenciaTipo,
                @T_DT_AGENDAMENTO = NULL,
                @T_HR_AGENDAMENTO_INICIAL = NULL,
                @T_HR_AGENDAMENTO_FINAL = NULL,
                @T_COD_AGENDAMENTOS_PERIODO = NULL,
                @T_COD_AGENDAMENTOS_TIPO = NULL,
                @T_OBSERVACAO = 'Encerramento automatico via RPA DPSP';";

        _logger.LogInformation("Encerrando ocorrencia tipo {Tipo} do conhecimento {Cod}", codOcorrenciaTipo, codConhecimentos);

        using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, new
        {
            CodConhecimentos = codConhecimentos,
            CodUsuario = codUsuario,
            CodFilial = codFilial,
            CodOcorrenciaTipo = codOcorrenciaTipo
        });
    }

    public async Task AbrirOcorrencia140Async(int identFilial, int nrImpressoConhecimentos, int codUsuario, int codFilial, string observacao)
    {
        const string sql = @"
            DECLARE @DATETIME DATETIME = GETDATE();

            EXEC PR_I_TB_OCORRENCIAS_MASSA
                @IDENT_FILIAIS = @IdentFilial,
                @NR_IMPRESSO_CONHECIMENTOS = @NrImpressoConhecimentos,
                @CODIGO_OCORRENCIA = 140,
                @DATA_OCORRENCIA = @DATETIME,
                @DATA_RECUSA = @DATETIME,
                @IDR = 0,
                @OCORRENCIA_INTERNA = 0,
                @OBSERVACAO = @Observacao,
                @TIPO_AGENDAMENTO = NULL,
                @DATA_AGENDAMENTO = NULL,
                @PERIODO_AGENDAMENTO = NULL,
                @HORARIO_INICIO_AGENDAMENTO = NULL,
                @HORARIO_FIM_AGENDAMENTO = NULL,
                @OBSERVACAO_AGENDAMENTO = NULL,
                @COD_INCLUSAO_USUARIOS = @CodUsuario,
                @COD_FILIAIS_USUARIOS = @CodFilial,
                @ID_OCORRENCIA_MASSA = NULL,
                @CODIGO_OCORRENCIA_EJ = 140,
                @ID_OCORRENCIA_ATLAS = NULL,
                @ID_TIPO_COMPLEMENTO_OCORRENCIA = NULL,
                @AUTORIZACAO_COMPLEMENTO = NULL,
                @VL_COMPLEMENTO = 0.00;";

        _logger.LogInformation("Abrindo ocorrencia 140 para conhecimento {Nr} na filial {Filial}", nrImpressoConhecimentos, identFilial);

        using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, new
        {
            IdentFilial = identFilial,
            NrImpressoConhecimentos = nrImpressoConhecimentos,
            CodUsuario = codUsuario,
            CodFilial = codFilial,
            Observacao = observacao
        });
    }
}
