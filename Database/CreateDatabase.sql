-- =============================================
-- Script para criar banco de dados NexusRPA
-- Execute este script primeiro
-- =============================================

USE master;
GO

-- Criar banco se nao existir
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'NexusRPA')
BEGIN
    CREATE DATABASE NexusRPA;
    PRINT 'Database NexusRPA criado com sucesso.';
END
ELSE
BEGIN
    PRINT 'Database NexusRPA ja existe.';
END
GO

USE NexusRPA;
GO

PRINT 'Conectado ao banco NexusRPA.';
PRINT 'Execute os scripts de tabelas na ordem: 001 a 008';
GO
