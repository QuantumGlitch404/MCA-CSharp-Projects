@echo off
setlocal
title Inventory and Stock Management System
color 0B

echo =====================================================================
echo    INVENTORY AND STOCK MANAGEMENT SYSTEM
echo    Business Stock and Inventory Solutions
echo =====================================================================
echo.

:: 1. Resolve Project Directory
set "PROJECT_DIR=%~dp0"
if exist "%PROJECT_DIR%InventoryManagementSystem\Web.config" set "PROJECT_DIR=%PROJECT_DIR%InventoryManagementSystem"
if "%PROJECT_DIR:~-1%"=="\" set "PROJECT_DIR=%PROJECT_DIR:~0,-1%"

echo [*] Project Directory: %PROJECT_DIR%

:: 2. Stop any existing IIS Express instance & clear stale ASP.NET compiled page cache
taskkill /F /IM iisexpress.exe >nul 2>nul
rd /s /q "%LOCALAPPDATA%\Temp\Temporary ASP.NET Files" >nul 2>nul
rd /s /q "%TEMP%\Temporary ASP.NET Files" >nul 2>nul

:: 3. Compile latest code with MSBuild
set "MSBUILD_EXE=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe"
if exist "%MSBUILD_EXE%" if exist "%~dp0..\InventoryManagementSystem.sln" (
    echo [*] Compiling latest application files with MSBuild...
    "%MSBUILD_EXE%" "%~dp0..\InventoryManagementSystem.sln" /p:Configuration=Debug /v:q /nologo >nul 2>nul
)

:: 4. Start SQL Server Express service if present
sc query "MSSQL$SQLEXPRESS" >nul 2>nul
if errorlevel 1 goto :SKIP_SQL_START
echo [*] Checking SQL Server Express service...
net start "MSSQL$SQLEXPRESS" >nul 2>nul
:SKIP_SQL_START

:: 5. Detect IIS Express executable
set "IISEXPRESS="
if exist "%ProgramFiles%\IIS Express\iisexpress.exe" set "IISEXPRESS=%ProgramFiles%\IIS Express\iisexpress.exe"
if "%IISEXPRESS%"=="" if exist "%ProgramFiles(x86)%\IIS Express\iisexpress.exe" set "IISEXPRESS=%ProgramFiles(x86)%\IIS Express\iisexpress.exe"

if "%IISEXPRESS%"=="" (
    echo [ERROR] IIS Express not found!
    echo Please install IIS Express or open the solution in Visual Studio.
    pause
    exit /b 1
)

:: 6. Launch Browser and Start IIS Express
set PORT=51234
echo [*] Starting IIS Express on http://localhost:%PORT%/ ...
echo [*] Database: .\SQLEXPRESS - InventoryDB
echo [*] Press Ctrl+C in this window to stop the server.
echo.

start "" cmd /c "timeout /t 2 /nobreak >nul && start http://localhost:%PORT%/Login.aspx?v=%RANDOM%"
"%IISEXPRESS%" /path:"%PROJECT_DIR%" /port:%PORT%

pause
