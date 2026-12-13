DECLARE @carpetaBackups NVARCHAR(500) = N'C:\Backups\GymFlow';
DECLARE @rutaGymFlow NVARCHAR(1000);
DECLARE @fileDate NVARCHAR(20);
DECLARE @fileTime NVARCHAR(20);

EXEC master.dbo.xp_create_subdir @carpetaBackups;

SET @fileDate = CONVERT(NVARCHAR(20), CURRENT_TIMESTAMP, 112);
SET @fileTime = REPLACE(CONVERT(NVARCHAR(20), CURRENT_TIMESTAMP, 108), N':', N'');

SET @rutaGymFlow = @carpetaBackups + N'\GymFlowDB_Pruebas_' + @fileDate + N'_' + @fileTime + N'.bak';

BACKUP DATABASE [GymFlowDB_Pruebas]
TO DISK = @rutaGymFlow
WITH INIT,
     CHECKSUM,
     NAME = N'GymFlowDB_Pruebas - Backup Completo',
     STATS = 10;

RESTORE VERIFYONLY
FROM DISK = @rutaGymFlow
WITH CHECKSUM;
GO
