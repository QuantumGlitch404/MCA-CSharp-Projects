@echo off
setlocal EnableExtensions
title Library Management System - One-Click Setup and Launcher

cd /d "%~dp0"

echo ================================================================
echo   Library Management System - Automatic Setup and Launcher
echo ================================================================
echo.

:: ----------------------------------------------------------------
:: [1/5] Check for .NET 8 SDK - auto-install if missing
:: ----------------------------------------------------------------
echo [1/5] Checking .NET 8 SDK...

set "DOTNET_EXE="
call :FIND_DOTNET8
if defined DOTNET_EXE goto DOTNET_READY

echo.
echo   .NET 8 SDK was not found on this computer.
echo   Installing .NET 8 SDK automatically to "%USERPROFILE%\.dotnet"
echo   No administrator password required. Internet required once.
echo.

powershell -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference='Stop'; [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; $s=Join-Path $env:TEMP 'dotnet-install.ps1'; Write-Host '  Downloading dotnet-install.ps1...'; Invoke-WebRequest -Uri 'https://dot.net/v1/dotnet-install.ps1' -OutFile $s -UseBasicParsing; Write-Host '  Installing .NET 8 SDK...'; & $s -Channel 8.0 -InstallDir (Join-Path $env:USERPROFILE '.dotnet')"
if errorlevel 1 goto INSTALL_FAIL

call :FIND_DOTNET8
if not defined DOTNET_EXE goto INSTALL_FAIL

:DOTNET_READY
for /f "delims=" %%d in ("%DOTNET_EXE%") do set "DOTNET_DIR=%%~dpd"
set "PATH=%DOTNET_DIR%;%USERPROFILE%\.dotnet\tools;%PATH%"
set "DOTNET_ROOT=%DOTNET_DIR%"
if "%DOTNET_ROOT:~-1%"=="\" set "DOTNET_ROOT=%DOTNET_ROOT:~0,-1%"

for /f "delims=" %%v in ('"%DOTNET_EXE%" --version') do set "DOTNET_VER=%%v"
echo   Found .NET SDK %DOTNET_VER% at "%DOTNET_EXE%"

:: ----------------------------------------------------------------
:: [2/5] Verify project files
:: ----------------------------------------------------------------
echo.
echo [2/5] Verifying project files...
if not exist "LibraryManagementSystem.sln" goto MISSING_SLN
if not exist "src\LibrarySystem.Web\LibrarySystem.Web.csproj" goto MISSING_WEB
echo   Project files look good.

:: ----------------------------------------------------------------
:: [3/5] Restore NuGet packages if needed
:: ----------------------------------------------------------------
echo.
if exist "src\LibrarySystem.Web\obj\project.assets.json" goto SKIP_RESTORE
echo [3/5] Restoring NuGet packages - first run requires internet...
"%DOTNET_EXE%" restore LibraryManagementSystem.sln
if errorlevel 1 goto RESTORE_FAIL
goto BUILD_STEP

:SKIP_RESTORE
echo [3/5] NuGet packages already restored - skipping restore.

:: ----------------------------------------------------------------
:: [4/5] Build Release binary
:: ----------------------------------------------------------------
:BUILD_STEP
echo.
echo [4/5] Building Library Management System...
"%DOTNET_EXE%" build src\LibrarySystem.Web\LibrarySystem.Web.csproj --configuration Release --no-restore
if not errorlevel 1 goto LAUNCH_STEP

echo.
echo   Build failed with cached packages. Retrying full restore...
"%DOTNET_EXE%" restore LibraryManagementSystem.sln
if errorlevel 1 goto RESTORE_FAIL
"%DOTNET_EXE%" build src\LibrarySystem.Web\LibrarySystem.Web.csproj --configuration Release --no-restore
if errorlevel 1 goto BUILD_FAIL

:: ----------------------------------------------------------------
:: [5/5] Find a free port, start server, wait until ready, open browser
:: ----------------------------------------------------------------
:LAUNCH_STEP
set "PORT=5000"
for /f "delims=" %%p in ('powershell -NoProfile -Command "foreach ($p in @(5000,5001,5050,5080,8085)) { try { $l=[System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback,$p); $l.Start(); $l.Stop(); Write-Output $p; exit 0 } catch {} }; Write-Output 5095"') do set "PORT=%%p"

set "APP_URL=http://localhost:%PORT%"
set "PROBE_URL=http://127.0.0.1:%PORT%/api/books"

echo.
echo [5/5] Launching Library Management System at %APP_URL% ...
echo.
echo   Demo Login Accounts - created automatically on first run:
echo     Admin     : admin@library.local     / Admin@Library123!
echo     Librarian : librarian@library.local / Librarian@Library123!
echo     Member    : member@library.local    / Member@Library123!
echo.
echo   The browser will open automatically once the server is ready.
echo   Keep this window open while using the app. Press Ctrl+C to stop.
echo ================================================================
echo.

if not defined NO_BROWSER (
    start "" /b powershell -NoProfile -ExecutionPolicy Bypass -Command "for ($i=0; $i -lt 60; $i++) { Start-Sleep -Seconds 1; try { $r=Invoke-WebRequest -Uri '%PROBE_URL%' -UseBasicParsing -TimeoutSec 2; if ($r.StatusCode -eq 200) { Start-Process '%APP_URL%'; exit 0 } } catch {} }"
)

"%DOTNET_EXE%" run --project src\LibrarySystem.Web --configuration Release --no-build --urls "http://127.0.0.1:%PORT%"

echo.
echo Server stopped.
pause
exit /b 0

:FIND_DOTNET8
call :CHECK_DOTNET "%ProgramFiles%\dotnet\dotnet.exe"
if defined DOTNET_EXE exit /b 0
call :CHECK_DOTNET "%USERPROFILE%\.dotnet\dotnet.exe"
if defined DOTNET_EXE exit /b 0
if defined ProgramFiles(x86) call :CHECK_DOTNET "%ProgramFiles(x86)%\dotnet\dotnet.exe"
if defined DOTNET_EXE exit /b 0
for /f "delims=" %%w in ('where dotnet 2^>nul') do call :CHECK_DOTNET "%%w" & if defined DOTNET_EXE exit /b 0
exit /b 1

:CHECK_DOTNET
if not exist "%~1" exit /b 1
"%~1" --list-sdks 2>nul | findstr /b "8." >nul
if errorlevel 1 exit /b 1
set "DOTNET_EXE=%~1"
exit /b 0

:INSTALL_FAIL
echo.
echo [ERROR] Automatic .NET 8 SDK installation failed.
echo Check your internet connection or install manually from:
echo   https://dotnet.microsoft.com/download/dotnet/8.0
pause
exit /b 1

:MISSING_SLN
echo [ERROR] LibraryManagementSystem.sln was not found in "%CD%".
echo Make sure you run this .bat file from the project root folder.
pause
exit /b 1

:MISSING_WEB
echo [ERROR] src\LibrarySystem.Web\LibrarySystem.Web.csproj is missing.
pause
exit /b 1

:RESTORE_FAIL
echo.
echo [ERROR] NuGet package restore failed. Check your internet connection.
pause
exit /b 1

:BUILD_FAIL
echo.
echo [ERROR] Build failed. Review the error messages above.
pause
exit /b 1
