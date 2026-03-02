-- =============================================
-- TB_AGENDAMENTO_LOG - Logs detalhados step-by-step
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TB_AGENDAMENTO_LOG')
BEGIN
    CREATE TABLE TB_AGENDAMENTO_LOG (
        COD_AGENDAMENTO_LOG         BIGINT IDENTITY(1,1) NOT NULL,
        COD_AGENDAMENTO_EXECUCAO    BIGINT NOT NULL,

        -- Detalhes da entrada de log
        NR_SEQUENCIA                INT NOT NULL,
        DT_TIMESTAMP                DATETIME2(7) NOT NULL DEFAULT SYSDATETIME(),
        DS_NIVEL                    NVARCHAR(20) NOT NULL,
        DS_ETAPA                    NVARCHAR(100) NOT NULL,
        DS_ACAO                     NVARCHAR(200) NOT NULL,
        DS_MENSAGEM                 NVARCHAR(MAX) NULL,

        -- Captura de dados entrada/saida
        DS_DADOS_ENTRADA_JSON       NVARCHAR(MAX) NULL,
        DS_DADOS_SAIDA_JSON         NVARCHAR(MAX) NULL,

        -- Interacao com elemento
        DS_ELEMENTO_SELETOR         NVARCHAR(500) NULL,
        DS_ELEMENTO_VALOR           NVARCHAR(MAX) NULL,

        -- Timing
        VL_DURACAO_MS               INT NULL,

        -- Screenshot deste step
        DS_SCREENSHOT_PATH          NVARCHAR(500) NULL,
        FL_SCREENSHOT_ERRO          BIT NOT NULL DEFAULT 0,

        -- Detalhes de erro (se aplicavel)
        DS_ERRO_TIPO                NVARCHAR(200) NULL,
        DS_ERRO_MENSAGEM            NVARCHAR(MAX) NULL,

        CONSTRAINT PK_TB_AGENDAMENTO_LOG PRIMARY KEY (COD_AGENDAMENTO_LOG),
        CONSTRAINT FK_AGEND_LOG_EXEC FOREIGN KEY (COD_AGENDAMENTO_EXECUCAO)
            REFERENCES TB_AGENDAMENTO_EXECUCAO(COD_AGENDAMENTO_EXECUCAO)
    );

    -- Index para recuperacao de log por execucao
    CREATE NONCLUSTERED INDEX IDX_AGEND_LOG_EXEC
    ON TB_AGENDAMENTO_LOG (COD_AGENDAMENTO_EXECUCAO, NR_SEQUENCIA);
END
GO
