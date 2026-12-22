@echo off
setlocal
title Shelfwise Library Management System
cd /d "%~dp0"

echo =======================================================
echo   Shelfwise Library Management System - Startup
echo =======================================================
echo.

:: 1. Check .NET SDK availability
where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] .NET 10 SDK is not installed or not in PATH.
    echo Install the .NET 10 SDK and run this file again.
    pause
    exit /b 1
)

for /f "tokens=1 delims=." %%A in ('dotnet --version 2^>nul') do set "DOTNET_MAJOR=%%A"
if not "%DOTNET_MAJOR%"=="10" if not "%DOTNET_MAJOR%"=="11" (
    for /f "delims=" %%V in ('dotnet --version 2^>nul') do set "DOTNET_SDK_VERSION=%%V"
    echo [ERROR] This project requires the .NET 10 or 11 SDK. Selected: %DOTNET_SDK_VERSION%
    pause
    exit /b 1
)

:: 2. Target URL configuration
if not defined SHELFWISE_URL set "SHELFWISE_URL=http://localhost:5000"

:: 3. Reuse Shelfwise if already running on the configured URL
where curl >nul 2>nul
if not errorlevel 1 (
    curl -sSL --max-time 2 "%SHELFWISE_URL%/" 2>nul | findstr /i "Shelfwise" >nul 2>nul
    if not errorlevel 1 (
        echo [OK] Shelfwise is already running at %SHELFWISE_URL%
        echo Reusing existing instance.
        exit /b 0
    )
)

:: 4. Database provider and connection string resolution
if not defined DatabaseProvider (
    if not defined ConnectionStrings__DefaultConnection (
        set "DatabaseProvider=Sqlite"
        set "ConnectionStrings__DefaultConnection=Data Source=%CD%\library.db"
    ) else (
        echo %ConnectionStrings__DefaultConnection% | findstr /i "Server= Initial.Catalog= Trusted_Connection= Integrated.Security=" >nul 2>nul
        if not errorlevel 1 (
            set "DatabaseProvider=SqlServer"
        ) else (
            echo %ConnectionStrings__DefaultConnection% | findstr /i "\.db \.sqlite Data.Source=" >nul 2>nul
            if not errorlevel 1 (
                set "DatabaseProvider=Sqlite"
            ) else (
                echo [ERROR] Cannot infer database provider from ConnectionStrings__DefaultConnection.
                echo Set DatabaseProvider=SqlServer or DatabaseProvider=Sqlite.
                pause
                exit /b 1
            )
        )
    )
) else (
    if /i "%DatabaseProvider%"=="SqlServer" (
        if not defined ConnectionStrings__DefaultConnection (
            echo [ERROR] DatabaseProvider is SqlServer but ConnectionStrings__DefaultConnection is missing.
            pause
            exit /b 1
        )
    ) else if /i "%DatabaseProvider%"=="Sqlite" (
        if not defined ConnectionStrings__DefaultConnection (
            set "ConnectionStrings__DefaultConnection=Data Source=%CD%\library.db"
        )
    )
)

:: 5. Default development credentials (used on initial seed if not already configured)
if not defined LIBRARY_ADMIN_PASSWORD set "LIBRARY_ADMIN_PASSWORD=Admin@123456!"
if not defined LIBRARY_STAFF_PASSWORD set "LIBRARY_STAFF_PASSWORD=Staff@123456!"
if not defined LIBRARY_SAMPLE_MEMBER_PASSWORD set "LIBRARY_SAMPLE_MEMBER_PASSWORD=Member@123456!"

set "ASPNETCORE_ENVIRONMENT=Development"
set "ASPNETCORE_URLS=%SHELFWISE_URL%"

echo [CONFIG] Database Provider : %DatabaseProvider%
echo [CONFIG] Application URL   : %SHELFWISE_URL%
echo [CONFIG] Environment       : %ASPNETCORE_ENVIRONMENT%
echo.
echo Development Portal Accounts (Seeded automatically if fresh):
echo   Administrator : admin@shelfwise.local  / %LIBRARY_ADMIN_PASSWORD%
echo   Library Staff : staff@shelfwise.local  / %LIBRARY_STAFF_PASSWORD%
echo   Sample Member : member@shelfwise.local / %LIBRARY_SAMPLE_MEMBER_PASSWORD%
echo.
echo Starting Shelfwise at %SHELFWISE_URL%
echo Press Ctrl+C in this window to stop the server.
echo.

dotnet run --no-launch-profile --project "%~dp0LibraryManagementSystem.csproj" --urls "%SHELFWISE_URL%"
if errorlevel 1 (
    echo.
    echo [ERROR] Shelfwise stopped with an error. Review the messages above.
    pause
    exit /b 1
)

endlocal
