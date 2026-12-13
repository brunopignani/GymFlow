@echo off
setlocal

set "INSTANCIA=.\SQLEXPRESS"
set "CARPETA_BACKUPS=C:\Backups\GymFlow"
set "SCRIPT_DIR=%~dp0"

if not exist "%CARPETA_BACKUPS%" mkdir "%CARPETA_BACKUPS%"

echo [1/2] Ejecutando Limpialog.sql en %INSTANCIA% sobre GymFlowDB_Pruebas...
sqlcmd -S "%INSTANCIA%" -E -C -b -i "%SCRIPT_DIR%Limpialog.sql"
if errorlevel 1 (
    echo ERROR: Fallo la ejecucion de Limpialog.sql.
    exit /b 1
)

echo [2/2] Ejecutando backup.sql en %INSTANCIA% sobre GymFlowDB_Pruebas...
sqlcmd -S "%INSTANCIA%" -E -C -b -i "%SCRIPT_DIR%backup.sql"
if errorlevel 1 (
    echo ERROR: Fallo la ejecucion de backup.sql.
    exit /b 1
)

echo Backup y verificacion de GymFlowDB_Pruebas completados correctamente en %CARPETA_BACKUPS%.
endlocal
