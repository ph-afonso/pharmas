-- =============================================
-- TB_ROBO_TIPO - Tipos de robo disponiveis
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TB_ROBO_TIPO')
BEGIN
    CREATE TABLE TB_ROBO_TIPO (
        COD_ROBO_TIPO           INT IDENTITY(1,1) NOT NULL,
        DS_ROBO_TIPO            NVARCHAR(100) NOT NULL,
        DS_PORTAL_URL           NVARCHAR(500) NOT NULL,
        DS_PORTAL_NOME          NVARCHAR(200) NOT NULL,
        NM_CLASSE_HANDLER       NVARCHAR(200) NOT NULL,
        FL_ATIVO                BIT NOT NULL DEFAULT 1,
        FL_EXCLUIDO             BIT NOT NULL DEFAULT 0,
        DT_CRIACAO              DATETIME2 NOT NULL DEFAULT GETDATE(),
        DT_ALTERACAO            DATETIME2 NULL,
        COD_USUARIO_CRIACAO     INT NULL,
        COD_USUARIO_ALTERACAO   INT NULL,

        CONSTRAINT PK_TB_ROBO_TIPO PRIMARY KEY (COD_ROBO_TIPO),
        CONSTRAINT UQ_TB_ROBO_TIPO_DS UNIQUE (DS_ROBO_TIPO)
    );

    -- Seed data
    INSERT INTO TB_ROBO_TIPO (DS_ROBO_TIPO, DS_PORTAL_URL, DS_PORTAL_NOME, NM_CLASSE_HANDLER)
    VALUES
        ('EPM', 'https://agendamentofornecedor.pmenos.com.br', 'Pague Menos', 'EpmRobo'),
        ('PROFARMA', 'https://accounts.esales.com.br', 'eSales PROFARMA', 'ProfarmaRobo'),
        ('RAIA', 'https://portallogistica.rd.com.br', 'Portal Logistica RD', 'RaiaRobo'),
        ('DPSP', 'https://fiori.sap.dpsp.com.br/sap/bc/ui2/flp', 'Portal DPSP', 'DpspRobo');
END
GO
