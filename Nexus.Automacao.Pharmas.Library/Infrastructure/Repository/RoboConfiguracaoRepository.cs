using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class RoboConfiguracaoRepository : BaseRepository, IRoboConfiguracaoRepository
{
    public RoboConfiguracaoRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<IEnumerable<RoboConfiguracao>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                COD_ROBO_CONFIGURACAO AS CodRoboConfiguracao,
                COD_ROBO_TIPO AS CodRoboTipo,
                COD_FILIAL AS CodFilial,
                DS_FILIAL_SIGLA AS DsFilialSigla,
                DS_FILIAL_NOME AS DsFilialNome,
                DS_CNPJ_FILIAL AS DsCnpjFilial,
                DS_USUARIO_PORTAL AS DsUsuarioPortal,
                DS_SENHA_PORTAL AS DsSenhaPortal,
                DS_CHAVE_VAULT AS DsChaveVault,
                DS_CD_PADRAO AS DsCdPadrao,
                DS_PARAMETROS_JSON AS DsParametrosJson,
                VL_TIMEOUT_SEGUNDOS AS VlTimeoutSegundos,
                VL_TENTATIVAS_MAX AS VlTentativasMax,
                DS_EMAIL_NOTIFICACAO AS DsEmailNotificacao,
                DS_EMAIL_CC AS DsEmailCc,
                FL_SEMPRE_RASCUNHO AS FlSempreRascunho,
                FL_SALVA_COM_ERROS AS FlSalvaComErros,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao,
                DT_ALTERACAO AS DtAlteracao
            FROM TB_ROBO_CONFIGURACAO
            WHERE FL_EXCLUIDO = 0
            ORDER BY DS_FILIAL_SIGLA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<RoboConfiguracao>(sql);
    }

    public async Task<RoboConfiguracao?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                COD_ROBO_CONFIGURACAO AS CodRoboConfiguracao,
                COD_ROBO_TIPO AS CodRoboTipo,
                COD_FILIAL AS CodFilial,
                DS_FILIAL_SIGLA AS DsFilialSigla,
                DS_FILIAL_NOME AS DsFilialNome,
                DS_CNPJ_FILIAL AS DsCnpjFilial,
                DS_USUARIO_PORTAL AS DsUsuarioPortal,
                DS_SENHA_PORTAL AS DsSenhaPortal,
                DS_CHAVE_VAULT AS DsChaveVault,
                DS_CD_PADRAO AS DsCdPadrao,
                DS_PARAMETROS_JSON AS DsParametrosJson,
                VL_TIMEOUT_SEGUNDOS AS VlTimeoutSegundos,
                VL_TENTATIVAS_MAX AS VlTentativasMax,
                DS_EMAIL_NOTIFICACAO AS DsEmailNotificacao,
                DS_EMAIL_CC AS DsEmailCc,
                FL_SEMPRE_RASCUNHO AS FlSempreRascunho,
                FL_SALVA_COM_ERROS AS FlSalvaComErros,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao,
                DT_ALTERACAO AS DtAlteracao
            FROM TB_ROBO_CONFIGURACAO
            WHERE COD_ROBO_CONFIGURACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<RoboConfiguracao>(sql, new { Id = id });
    }

    public async Task<IEnumerable<RoboConfiguracao>> GetByRoboTipoAsync(int codRoboTipo)
    {
        const string sql = @"
            SELECT
                COD_ROBO_CONFIGURACAO AS CodRoboConfiguracao,
                COD_ROBO_TIPO AS CodRoboTipo,
                COD_FILIAL AS CodFilial,
                DS_FILIAL_SIGLA AS DsFilialSigla,
                DS_FILIAL_NOME AS DsFilialNome,
                DS_CNPJ_FILIAL AS DsCnpjFilial,
                DS_USUARIO_PORTAL AS DsUsuarioPortal,
                DS_SENHA_PORTAL AS DsSenhaPortal,
                DS_CHAVE_VAULT AS DsChaveVault,
                DS_CD_PADRAO AS DsCdPadrao,
                DS_PARAMETROS_JSON AS DsParametrosJson,
                VL_TIMEOUT_SEGUNDOS AS VlTimeoutSegundos,
                VL_TENTATIVAS_MAX AS VlTentativasMax,
                DS_EMAIL_NOTIFICACAO AS DsEmailNotificacao,
                DS_EMAIL_CC AS DsEmailCc,
                FL_SEMPRE_RASCUNHO AS FlSempreRascunho,
                FL_SALVA_COM_ERROS AS FlSalvaComErros,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao,
                DT_ALTERACAO AS DtAlteracao
            FROM TB_ROBO_CONFIGURACAO
            WHERE COD_ROBO_TIPO = @CodRoboTipo AND FL_EXCLUIDO = 0
            ORDER BY DS_FILIAL_SIGLA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<RoboConfiguracao>(sql, new { CodRoboTipo = codRoboTipo });
    }

    public async Task<RoboConfiguracao?> GetByRoboTipoAndFilialAsync(int codRoboTipo, int codFilial)
    {
        const string sql = @"
            SELECT
                COD_ROBO_CONFIGURACAO AS CodRoboConfiguracao,
                COD_ROBO_TIPO AS CodRoboTipo,
                COD_FILIAL AS CodFilial,
                DS_FILIAL_SIGLA AS DsFilialSigla,
                DS_FILIAL_NOME AS DsFilialNome,
                DS_CNPJ_FILIAL AS DsCnpjFilial,
                DS_USUARIO_PORTAL AS DsUsuarioPortal,
                DS_SENHA_PORTAL AS DsSenhaPortal,
                DS_CHAVE_VAULT AS DsChaveVault,
                DS_CD_PADRAO AS DsCdPadrao,
                DS_PARAMETROS_JSON AS DsParametrosJson,
                VL_TIMEOUT_SEGUNDOS AS VlTimeoutSegundos,
                VL_TENTATIVAS_MAX AS VlTentativasMax,
                DS_EMAIL_NOTIFICACAO AS DsEmailNotificacao,
                DS_EMAIL_CC AS DsEmailCc,
                FL_SEMPRE_RASCUNHO AS FlSempreRascunho,
                FL_SALVA_COM_ERROS AS FlSalvaComErros,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao,
                DT_ALTERACAO AS DtAlteracao
            FROM TB_ROBO_CONFIGURACAO
            WHERE COD_ROBO_TIPO = @CodRoboTipo
              AND COD_FILIAL = @CodFilial
              AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<RoboConfiguracao>(sql, new { CodRoboTipo = codRoboTipo, CodFilial = codFilial });
    }

    public async Task<IEnumerable<RoboConfiguracao>> GetAtivosAsync()
    {
        const string sql = @"
            SELECT
                COD_ROBO_CONFIGURACAO AS CodRoboConfiguracao,
                COD_ROBO_TIPO AS CodRoboTipo,
                COD_FILIAL AS CodFilial,
                DS_FILIAL_SIGLA AS DsFilialSigla,
                DS_FILIAL_NOME AS DsFilialNome,
                DS_CNPJ_FILIAL AS DsCnpjFilial,
                DS_USUARIO_PORTAL AS DsUsuarioPortal,
                DS_SENHA_PORTAL AS DsSenhaPortal,
                DS_CHAVE_VAULT AS DsChaveVault,
                DS_CD_PADRAO AS DsCdPadrao,
                DS_PARAMETROS_JSON AS DsParametrosJson,
                VL_TIMEOUT_SEGUNDOS AS VlTimeoutSegundos,
                VL_TENTATIVAS_MAX AS VlTentativasMax,
                DS_EMAIL_NOTIFICACAO AS DsEmailNotificacao,
                DS_EMAIL_CC AS DsEmailCc,
                FL_SEMPRE_RASCUNHO AS FlSempreRascunho,
                FL_SALVA_COM_ERROS AS FlSalvaComErros,
                FL_ATIVO AS FlAtivo,
                DT_CRIACAO AS DtCriacao,
                DT_ALTERACAO AS DtAlteracao
            FROM TB_ROBO_CONFIGURACAO
            WHERE FL_ATIVO = 1 AND FL_EXCLUIDO = 0
            ORDER BY DS_FILIAL_SIGLA";

        using var connection = CreateConnection();
        return await connection.QueryAsync<RoboConfiguracao>(sql);
    }

    public async Task<int> InsertAsync(RoboConfiguracao entity)
    {
        const string sql = @"
            INSERT INTO TB_ROBO_CONFIGURACAO (
                COD_ROBO_TIPO, COD_FILIAL, DS_FILIAL_SIGLA, DS_FILIAL_NOME,
                DS_CNPJ_FILIAL, DS_USUARIO_PORTAL, DS_SENHA_PORTAL, DS_CHAVE_VAULT,
                DS_CD_PADRAO, DS_PARAMETROS_JSON, VL_TIMEOUT_SEGUNDOS, VL_TENTATIVAS_MAX,
                DS_EMAIL_NOTIFICACAO, DS_EMAIL_CC, FL_SEMPRE_RASCUNHO, FL_SALVA_COM_ERROS,
                FL_ATIVO, FL_EXCLUIDO, DT_CRIACAO
            ) VALUES (
                @CodRoboTipo, @CodFilial, @DsFilialSigla, @DsFilialNome,
                @DsCnpjFilial, @DsUsuarioPortal, @DsSenhaPortal, @DsChaveVault,
                @DsCdPadrao, @DsParametrosJson, @VlTimeoutSegundos, @VlTentativasMax,
                @DsEmailNotificacao, @DsEmailCc, @FlSempreRascunho, @FlSalvaComErros,
                1, 0, GETDATE()
            );
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, entity);
    }

    public async Task<bool> UpdateAsync(RoboConfiguracao entity)
    {
        const string sql = @"
            UPDATE TB_ROBO_CONFIGURACAO SET
                COD_ROBO_TIPO = @CodRoboTipo,
                COD_FILIAL = @CodFilial,
                DS_FILIAL_SIGLA = @DsFilialSigla,
                DS_FILIAL_NOME = @DsFilialNome,
                DS_CNPJ_FILIAL = @DsCnpjFilial,
                DS_USUARIO_PORTAL = @DsUsuarioPortal,
                DS_SENHA_PORTAL = @DsSenhaPortal,
                DS_CHAVE_VAULT = @DsChaveVault,
                DS_CD_PADRAO = @DsCdPadrao,
                DS_PARAMETROS_JSON = @DsParametrosJson,
                VL_TIMEOUT_SEGUNDOS = @VlTimeoutSegundos,
                VL_TENTATIVAS_MAX = @VlTentativasMax,
                DS_EMAIL_NOTIFICACAO = @DsEmailNotificacao,
                DS_EMAIL_CC = @DsEmailCc,
                FL_SEMPRE_RASCUNHO = @FlSempreRascunho,
                FL_SALVA_COM_ERROS = @FlSalvaComErros,
                DT_ALTERACAO = GETDATE()
            WHERE COD_ROBO_CONFIGURACAO = @CodRoboConfiguracao AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, entity);
        return rowsAffected > 0;
    }

    public async Task<bool> SetAtivoAsync(int id, bool ativo)
    {
        const string sql = @"
            UPDATE TB_ROBO_CONFIGURACAO SET
                FL_ATIVO = @Ativo,
                DT_ALTERACAO = GETDATE()
            WHERE COD_ROBO_CONFIGURACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, Ativo = ativo });
        return rowsAffected > 0;
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        const string sql = @"
            UPDATE TB_ROBO_CONFIGURACAO SET
                FL_EXCLUIDO = 1,
                DT_ALTERACAO = GETDATE()
            WHERE COD_ROBO_CONFIGURACAO = @Id AND FL_EXCLUIDO = 0";

        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}
