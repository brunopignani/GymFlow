use Seguridad
go
ALTER DATABASE Seguridad
SET RECOVERY SIMPLE;
GO
 -- Deja el log en 1 MB.
DBCC SHRINKFILE(Seguridad_Log, 1);
GO

---------------------------
---------------------------
use AudSeguridad
go
ALTER DATABASE AudSeguridad
SET RECOVERY SIMPLE;
GO
 -- Deja el log en 1 MB.
DBCC SHRINKFILE(AudSeguridad_Log, 1);
GO

