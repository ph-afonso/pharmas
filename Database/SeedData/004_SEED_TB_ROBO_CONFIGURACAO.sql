-- =============================================
-- SEED DATA - TB_ROBO_CONFIGURACAO
-- Configuracoes de credenciais por filial
-- IMPORTANTE: Substituir credenciais de exemplo por valores reais
-- =============================================

-- Verifica se as tabelas existem
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'TB_ROBO_CONFIGURACAO')
   AND EXISTS (SELECT * FROM sys.tables WHERE name = 'TB_ROBO_TIPO')
BEGIN

    DECLARE @COD_EPM INT, @COD_PROFARMA INT, @COD_RAIA INT;

    -- Obter IDs dos tipos de robo
    SELECT @COD_EPM = COD_ROBO_TIPO FROM TB_ROBO_TIPO WHERE DS_ROBO_TIPO = 'EPM';
    SELECT @COD_PROFARMA = COD_ROBO_TIPO FROM TB_ROBO_TIPO WHERE DS_ROBO_TIPO = 'PROFARMA';
    SELECT @COD_RAIA = COD_ROBO_TIPO FROM TB_ROBO_TIPO WHERE DS_ROBO_TIPO = 'RAIA';
    SELECT @COD_DPSP = COD_ROBO_TIPO FROM TB_ROBO_TIPO WHERE DS_ROBO_TIPO = 'DPSP';

    -- =============================================
    -- EPM (Pague Menos) - Configuracoes por Filial
    -- =============================================
    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_EPM AND DS_FILIAL_SIGLA = 'SSA')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_EPM,
            1, -- COD_FILIAL
            'SSA',
            'Filial Salvador',
            '00.000.000/0001-00', -- SUBSTITUIR
            'usuario.epm@empresa.com.br', -- SUBSTITUIR
            'SENHA_PLACEHOLDER', -- SUBSTITUIR (considerar criptografia)
            'CD FORTALEZA', -- CD padrao para agendamento
            '{"diasAntecedencia": 30, "tentativasMaxCalendario": 10}',
            300,
            3,
            'logistica@empresa.com.br',
            0, -- FL_SEMPRE_RASCUNHO
            0, -- FL_SALVA_COM_ERROS
            1  -- FL_ATIVO
        );
        PRINT 'Inserido: EPM - SSA';
    END

    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_EPM AND DS_FILIAL_SIGLA = 'REC')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_EPM,
            2, -- COD_FILIAL
            'REC',
            'Filial Recife',
            '00.000.000/0002-00', -- SUBSTITUIR
            'usuario.epm@empresa.com.br', -- SUBSTITUIR
            'SENHA_PLACEHOLDER', -- SUBSTITUIR
            'CD RECIFE',
            '{"diasAntecedencia": 30, "tentativasMaxCalendario": 10}',
            300,
            3,
            'logistica@empresa.com.br',
            0,
            0,
            1
        );
        PRINT 'Inserido: EPM - REC';
    END

    -- =============================================
    -- PROFARMA (eSales) - Configuracoes por Filial
    -- =============================================
    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_PROFARMA AND DS_FILIAL_SIGLA = 'SSA')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_PROFARMA,
            1,
            'SSA',
            'Filial Salvador',
            '00.000.000/0001-00', -- SUBSTITUIR
            'usuario.profarma@empresa.com.br', -- SUBSTITUIR
            'SENHA_PLACEHOLDER', -- SUBSTITUIR
            'CD GOIANIA', -- CD padrao eSales
            '{"cnpjFornecedor": "00.000.000/0001-00", "depositoEntrega": "DEPOSITO PADRAO"}',
            300,
            3,
            'logistica@empresa.com.br',
            0,
            0,
            1
        );
        PRINT 'Inserido: PROFARMA - SSA';
    END

    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_PROFARMA AND DS_FILIAL_SIGLA = 'REC')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_PROFARMA,
            2,
            'REC',
            'Filial Recife',
            '00.000.000/0002-00', -- SUBSTITUIR
            'usuario.profarma@empresa.com.br', -- SUBSTITUIR
            'SENHA_PLACEHOLDER', -- SUBSTITUIR
            'CD GOIANIA',
            '{"cnpjFornecedor": "00.000.000/0002-00", "depositoEntrega": "DEPOSITO PADRAO"}',
            300,
            3,
            'logistica@empresa.com.br',
            0,
            0,
            1
        );
        PRINT 'Inserido: PROFARMA - REC';
    END

    -- =============================================
    -- RAIA (Portal Logistica RD) - Configuracoes por Filial
    -- =============================================
    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_RAIA AND DS_FILIAL_SIGLA = 'SSA')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_RAIA,
            1,
            'SSA',
            'Filial Salvador',
            '00.000.000/0001-00', -- SUBSTITUIR
            'usuario.raia@empresa.com.br', -- SUBSTITUIR
            'SENHA_PLACEHOLDER', -- SUBSTITUIR
            'CD EMBU', -- CD padrao RD
            '{"tipoVeiculo": "TRUCK", "qtdPaletes": 12}',
            300,
            3,
            'logistica@empresa.com.br',
            1, -- FL_SEMPRE_RASCUNHO = true (salvar primeiro como rascunho)
            0,
            1
        );
        PRINT 'Inserido: RAIA - SSA';
    END

    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_RAIA AND DS_FILIAL_SIGLA = 'REC')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_RAIA,
            2,
            'REC',
            'Filial Recife',
            '00.000.000/0002-00', -- SUBSTITUIR
            'usuario.raia@empresa.com.br', -- SUBSTITUIR
            'SENHA_PLACEHOLDER', -- SUBSTITUIR
            'CD EMBU',
            '{"tipoVeiculo": "TRUCK", "qtdPaletes": 12}',
            300,
            3,
            'logistica@empresa.com.br',
            1,
            0,
            1
        );
        PRINT 'Inserido: RAIA - REC';
    END

    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_RAIA AND DS_FILIAL_SIGLA = 'FOR')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_RAIA,
            3,
            'FOR',
            'Filial Fortaleza',
            '00.000.000/0003-00', -- SUBSTITUIR
            'usuario.raia@empresa.com.br', -- SUBSTITUIR
            'SENHA_PLACEHOLDER', -- SUBSTITUIR
            'CD EMBU',
            '{"tipoVeiculo": "CARRETA", "qtdPaletes": 24}',
            300,
            3,
            'logistica@empresa.com.br',
            1,
            0,
            1
        );
        PRINT 'Inserido: RAIA - FOR';
    END

    -- =============================================
    -- DPSP - Configuracoes por Filial
    -- =============================================
    IF NOT EXISTS (SELECT 1 FROM TB_ROBO_CONFIGURACAO WHERE COD_ROBO_TIPO = @COD_DPSP AND DS_FILIAL_SIGLA = 'SAO')
    BEGIN
        INSERT INTO TB_ROBO_CONFIGURACAO (
            COD_ROBO_TIPO,
            COD_FILIAL,
            DS_FILIAL_SIGLA,
            DS_FILIAL_NOME,
            DS_CNPJ_FILIAL,
            DS_USUARIO_PORTAL,
            DS_SENHA_PORTAL,
            DS_CD_PADRAO,
            DS_PARAMETROS_JSON,
            VL_TIMEOUT_SEGUNDOS,
            VL_TENTATIVAS_MAX,
            DS_EMAIL_NOTIFICACAO,
            FL_SEMPRE_RASCUNHO,
            FL_SALVA_COM_ERROS,
            FL_ATIVO
        )
        VALUES (
            @COD_DPSP,
            1,
            'SAO',
            'Filial Salvador',
            '00.000.000/0001-00', -- SUBSTITUIR COM CNPJ REAL
            'usuario.dpsp@empresa.com.br', -- SUBSTITUIR LOGIN
            'SENHA_PLACEHOLDER', -- SUBSTITUIR SENHA
            'CD DPSP PADRAO', -- SUBSTITUIR PELO NOME DO CD
            '{}', -- Parametros extras em JSON se precisar
            300,
            3,
            'logistica@empresa.com.br',
            0,
            0,
            1
        );
        PRINT 'Inserido: DPSP - SSA';
    END

    PRINT '';
    PRINT '=============================================';
    PRINT 'IMPORTANTE: Atualizar credenciais reais!';
    PRINT '- DS_USUARIO_PORTAL: Email/usuario do portal';
    PRINT '- DS_SENHA_PORTAL: Senha (considerar criptografia)';
    PRINT '- DS_CNPJ_FILIAL: CNPJ da filial';
    PRINT '- DS_CD_PADRAO: Centro de distribuicao padrao';
    PRINT '=============================================';

END
GO
