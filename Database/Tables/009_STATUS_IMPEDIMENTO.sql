-- =============================================
-- Adicionar status 9 - Impedimento
-- Usado quando existe ocorrencia aberta que impede o agendamento
-- =============================================
IF NOT EXISTS (SELECT 1 FROM TB_AGENDAMENTO_STATUS WHERE COD_AGENDAMENTO_STATUS = 9)
BEGIN
    INSERT INTO TB_AGENDAMENTO_STATUS (COD_AGENDAMENTO_STATUS, DS_AGENDAMENTO_STATUS, DS_DESCRICAO, DS_COR_HEX, FL_TERMINAL, FL_PERMITE_RETRY, NR_ORDEM)
    VALUES (9, 'Impedimento', 'Ocorrencia aberta impede o agendamento', '#FF6600', 0, 0, 9);
END
GO
