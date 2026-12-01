@echo off
chcp 65001 >nul
title Seguimiento Educativo - Compilar y abrir
cd /d "%~dp0"
set "APPDIR=%~dp0bin\BentoAjustesVisuales6"

echo Construyendo Seguimiento Educativo con el nuevo diseno...
dotnet build SeguimientoEducativo.csproj -v minimal -p:UseAppHost=true -p:OutDir="%APPDIR%"
if errorlevel 1 (
    echo.
    echo Error: no se pudo construir la aplicacion.
    pause
    exit /b 1
)

echo Iniciando Seguimiento Educativo...
start "" "%APPDIR%\SeguimientoEducativo.exe"










