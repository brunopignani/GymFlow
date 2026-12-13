declare @rutaSeguridad varchar(1000)
declare @rutaAudSeguridad varchar(1000)

DECLARE @fileDate nvarchar(20), @fileTime nvarchar(20)
-- set date
SET @fileDate = CONVERT(VARCHAR(20),CURRENT_TIMESTAMP,112);
-- set time
SET @fileTime = CONVERT(VARCHAR(20),CURRENT_TIMESTAMP,108);
SET @fileTime = REPLACE(@fileTime, ':', '');


-- set Seguridad
set @rutaSeguridad = 'c:\backups\Seguridad' + '_' + @fileDate + '_' + @fileTime + '.bak'
backup database Seguridad to disk = @rutaSeguridad

-- set AudSeguridad
set @rutaAudSeguridad = 'c:\backups\AudSeguridad' + '_' + @fileDate + '_' + @fileTime + '.bak'
backup database AudSeguridad to disk = @rutaAudSeguridad


