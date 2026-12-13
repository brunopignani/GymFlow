USE [GymFlowDB_Pruebas];
GO

ALTER DATABASE [GymFlowDB_Pruebas]
SET RECOVERY SIMPLE;
GO

DECLARE @logFileName sysname;
SELECT TOP (1) @logFileName = name
FROM sys.database_files
WHERE type = 1;

IF @logFileName IS NOT NULL
BEGIN
    DBCC SHRINKFILE (@logFileName, 1);
END
GO
