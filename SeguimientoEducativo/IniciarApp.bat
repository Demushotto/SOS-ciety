@echo off
REM === Iniciador de Seguiminrio Educativo ===
REM Cada clic reconstruye y ejecuta la aplicación
REM (login del docente -> página principal).

cd /d "%~dp0"

echo Construyendo Seguiminrio Educativo...
dotnet build SeguimientoEducativo.csproj -v minimal
if errorlevel 1 (
    echo.
    echo Error: no se pudo construir la aplicación.
    pause
    exit /b 1
)

echo Iniciando Seguiminrio Educativo...
start "" "SeguimientoEducativo.exe"
