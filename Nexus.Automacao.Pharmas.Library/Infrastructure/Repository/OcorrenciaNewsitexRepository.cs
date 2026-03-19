using Dapper;
using Microsoft.Data.SqlClient;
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
    private readonly IConfiguration _configuration;

    public OcorrenciaNewsitexRepository(IConfiguration configuration, ILogger<OcorrenciaNewsitexRepository> logger)
        : base(configuration)
    {
        _logger = logger;
        _configuration = configuration;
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
                @T_OBSERVACAO = 'Encerramento Automatico via Portal CSPAF';";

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

    public async Task<int?> GetCodOcorrencia140AbertaAsync(int nrImpressoConhecimentos, int codFilial)
    {
        const string sql = @"
            SELECT TOP 1 OCO.COD_OCORRENCIAS
            FROM TB_OCORRENCIAS OCO WITH (NOLOCK)
            INNER JOIN TB_OCORRENCIAS_NOTAS_FISCAIS ONF WITH (NOLOCK) ON ONF.COD_OCORRENCIAS = OCO.COD_OCORRENCIAS
            INNER JOIN TB_NOTAS_FISCAIS NF WITH (NOLOCK) ON NF.ID = ONF.ID_NOTA
            INNER JOIN TB_CONHECIMENTOS_NOTAS_FISCAIS CNF WITH (NOLOCK) ON CNF.ID_NOTA = NF.ID
            INNER JOIN TB_CONHECIMENTOS CTE WITH (NOLOCK) ON CTE.COD_CONHECIMENTOS = CNF.COD_CONHECIMENTOS
            WHERE CTE.NR_IMPRESSO_CONHECIMENTOS = @NrImpressoConhecimentos
              AND OCO.COD_FILIAIS = @CodFilial
              AND ONF.COD_OCORRENCIAS_TIPO_EJ = 140
              AND ONF.DT_SOLUCAO_OCORRENCIAS_NOTAS_FISCAIS IS NULL
            ORDER BY OCO.COD_OCORRENCIAS DESC";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<int?>(sql, new { NrImpressoConhecimentos = nrImpressoConhecimentos, CodFilial = codFilial });
    }

    public async Task VincularAnexoOcorrenciaAsync(int codOcorrencia, string nomeArquivo, byte[] arquivoBytes)
    {
        var caminhoRedeWindows = _configuration["Tratativas:CaminhoRedeWindows"]
                                 ?? @"\\arquivos.tragetta.com.br\PRODUCAO$\Repository\TratativasOcorrencias";

        const string DS_TRATATIVA = "PRINT AGENDAMENTO PORTAL CSPAF";
        const short COD_TIPO_ANEXOS_VOUCHER = 12;
        const int COD_INCLUSAO_USUARIOS = 2;

        using var connection = (SqlConnection)CreateConnection();
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        try
        {
            // 1. Caminho fisico (onde o codigo vai escrever)
            var physicalBasePath = Environment.GetEnvironmentVariable("TRATATIVAS_BASE_PATH_REPO")
                                  ?? caminhoRedeWindows;

            if (!Directory.Exists(physicalBasePath) && !physicalBasePath.StartsWith(@"\\"))
                Directory.CreateDirectory(physicalBasePath);

            var bucket = Guid.NewGuid().ToString("N");
            var dir = Path.Combine(physicalBasePath, bucket);

            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            var safeName = Path.GetFileName(nomeArquivo);
            var diskPath = Path.Combine(dir, safeName);

            // 2. Gravacao no disco
            await File.WriteAllBytesAsync(diskPath, arquivoBytes);

            _logger.LogInformation("Anexo salvo em disco: {Path} ({Bytes} bytes)", diskPath, arquivoBytes.Length);

            // 3. Caminho logico (como o banco salva para o legado ler via UNC Windows)
            var dbPath = $@"{caminhoRedeWindows}\{bucket}\{safeName}";

            const string sqlScript = @"
                DECLARE @TabelaData TABLE (DataGravada DATETIME);
                DECLARE @DataFinal DATETIME;

                -- Insert no Pai (Tratativa)
                INSERT INTO TB_OCORRENCIAS_TRATATIVAS
                    (COD_OCORRENCIAS, DT_INCLUSAO_OCORRENCIAS_TRATATIVAS, DT_OCORRENCIAS_TRATATIVAS,
                     DS_OCORRENCIAS_TRATATIVAS, COD_INCLUSAO_USUARIOS, FL_VOUCHER, COD_TIPO_ANEXOS)
                OUTPUT INSERTED.DT_INCLUSAO_OCORRENCIAS_TRATATIVAS INTO @TabelaData
                VALUES
                    (@COD_OCORRENCIAS, GETDATE(), GETDATE(),
                     @DS, @USU, 1, @COD_TIPO);

                SELECT TOP 1 @DataFinal = DataGravada FROM @TabelaData;

                -- Insert no Filho (Arquivo)
                INSERT INTO TB_OCORRENCIAS_TRATATIVAS_ARQUIVOS
                    (COD_OCORRENCIAS, DT_INCLUSAO_OCORRENCIAS_TRATATIVAS, CAMINHO_OCORRENCIAS_TRATATIVAS_ARQUIVOS)
                VALUES
                    (@COD_OCORRENCIAS, @DataFinal, @CAMINHO);";

            await connection.ExecuteAsync(sqlScript, new
            {
                COD_OCORRENCIAS = codOcorrencia,
                DS = DS_TRATATIVA,
                USU = COD_INCLUSAO_USUARIOS,
                COD_TIPO = COD_TIPO_ANEXOS_VOUCHER,
                CAMINHO = dbPath
            }, transaction: (SqlTransaction)tx);

            await tx.CommitAsync();

            _logger.LogInformation("Anexo vinculado a ocorrencia {Cod} via tratativas. DB Path: {Path}", codOcorrencia, dbPath);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            _logger.LogError(ex, "Falha ao vincular anexo na ocorrencia {Cod}", codOcorrencia);
            throw;
        }
    }
}
