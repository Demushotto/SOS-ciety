@echo off
chcp 65001 >nul
title Seguimiento Educativo
                                              
                                                 
                                                       

cd /d "%~dp0"

echo Construyendo Seguimiento Educativo...
dotnet build SeguimientoEducativo.csproj -v minimal
if errorlevel 1 (
    echo.
    echo Error: no se pudo construir la aplicacion.
    pause
    exit /b 1
)

echo Iniciando Seguimiento Educativo...
dotnet run --no-build
