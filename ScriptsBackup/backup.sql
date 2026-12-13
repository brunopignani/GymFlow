DECLARE @carpetaBackups NVARCHAR(500) = N'C:\Backups\GymFlow';
DECLARE @rutaGymFlow NVARCHAR(1000);
DECLARE @fileDate NVARCHAR(20);
DECLARE @fileTime NVARCHAR(20);

-- Asegura que exista la carpeta local de backups
EXEC master.dbo.xp_create_subdir @carpetaBackups;

-- Fecha (YYYYMMDD) y hora (HHMMSS)
SET @fileDate = CONVERT(NVARCHAR(20), CURRENT_TIMESTAMP, 112);
SET @fileTime = REPLACE(CONVERT(NVARCHAR(20), CURRENT_TIMESTAMP, 108), N':', N'');

-- Ruta completa del archivo .bak
SET @rutaGymFlow = @carpetaBackups + N'\GymFlowDB_' + @fileDate + N'_' + @fileTime + N'.bak';

-- Backup completo con verificación CHECKSUM
BACKUP DATABASE [GymFlowDB]
TO DISK = @rutaGymFlow
WITH INIT,
     CHECKSUM,
     NAME = N'GymFlowDB - Backup Completo',
     STATS = 10;
GO
