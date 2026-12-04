@echo off
setlocal
set "MYSQL=C:\laragon\bin\mysql\mysql-8.4.3-winx64\bin\mysqld.exe"
set "MYINI=C:\laragon\bin\mysql\mysql-8.4.3-winx64\my.ini"
set "APP=%~dp0bin\Debug\net11.0-windows\SeguimientoEducativo.exe"

                                                            
netstat -an | findstr ":3306" | findstr "LISTENING" >nul
if errorlevel 1 (
    echo Iniciando MySQL...
    start "MySQL - Seguimiento Educativo" /min "%MYSQL%" --defaults-file="%MYINI%"
    timeout /t 4 /nobreak >nul
)

if not exist "%APP%" (
    echo No se encontro la aplicacion.
    echo Compila primero con:
    echo   dotnet build SeguimientoEducativo.csproj -v minimal
    pause
    exit /b 1
)

start "" "%APP%"
endlocal
