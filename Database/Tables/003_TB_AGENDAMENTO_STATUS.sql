-- =============================================
-- TB_AGENDAMENTO_STATUS - Status da solicitacao
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TB_AGENDAMENTO_STATUS')
BEGIN
    CREATE TABLE TB_AGENDAMENTO_STATUS (
        COD_AGENDAMENTO_STATUS  INT NOT NULL,
        DS_AGENDAMENTO_STATUS   NVARCHAR(50) NOT NULL,
        DS_DESCRICAO            NVARCHAR(200) NULL,
        DS_COR_HEX              NVARCHAR(10) NULL,
        FL_TERMINAL             BIT NOT NULL DEFAULT 0,
        FL_PERMITE_RETRY        BIT NOT NULL DEFAULT 0,
        NR_ORDEM                INT NOT NULL DEFAULT 0,
        FL_EXCLUIDO             BIT NOT NULL DEFAULT 0,

        CONSTRAINT PK_TB_AGENDAMENTO_STATUS PRIMARY KEY (COD_AGENDAMENTO_STATUS)
    );

    -- Seed data
    INSERT INTO TB_AGENDAMENTO_STATUS (COD_AGENDAMENTO_STATUS, DS_AGENDAMENTO_STATUS, DS_DESCRICAO, DS_COR_HEX, FL_TERMINAL, FL_PERMITE_RETRY, NR_ORDEM)
    VALUES
        (1, 'Pendente', 'Aguardando processamento na fila', '#FFA500', 0, 0, 1),
        (2, 'EmProcessamento', 'Worker pegou o item e esta processando', '#007BFF', 0, 0, 2),
        (3, 'AguardandoPortal', 'Aguardando resposta do portal', '#17A2B8', 0, 0, 3),
        (4, 'Sucesso', 'Concluido com sucesso', '#28A745', 1, 0, 4),
        (5, 'Erro', 'Falhou, pode tentar novamente', '#DC3545', 0, 1, 5),
        (6, 'ErroFatal', 'Falhou, nao tentar novamente', '#6C757D', 1, 0, 6),
        (7, 'Cancelado', 'Cancelado manualmente', '#6C757D', 1, 0, 7),
        (8, 'Expirado', 'Expirou por timeout', '#6C757D', 1, 0, 8);
END
GO
