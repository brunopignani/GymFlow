USE [GymFlowDB];
GO

ALTER DATABASE [GymFlowDB]
SET RECOVERY SIMPLE;
GO

-- Reduce el archivo de log lógico real de GymFlowDB a 1 MB.
DBCC SHRINKFILE (N'GymFlowDB_log', 1);
GO
