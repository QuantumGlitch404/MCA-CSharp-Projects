@echo off
title Initialize InventoryDB Database
color 0A

echo =====================================================================
echo    INVENTORY AND STOCK MANAGEMENT SYSTEM
echo    SQL Server Database Setup Utility
echo =====================================================================
echo.

set "SCRIPT_FILE=%~dp0Database\InventoryDB.sql"
if not exist "%SCRIPT_FILE%" (
    set "SCRIPT_FILE=%~dp0..\Database\InventoryDB.sql"
)

if not exist "%SCRIPT_FILE%" (
    echo [ERROR] Could not find InventoryDB.sql!
    echo Looked in: %SCRIPT_FILE%
    pause
    exit /b 1
)

echo [*] Target SQL Script: %SCRIPT_FILE%
echo.

:: 1. Ensure LocalDB service is running
where sqllocaldb >nul 2>nul
if %ERRORLEVEL% equ 0 (
    echo [*] Starting SQL Server LocalDB (MSSQLLocalDB)...
    sqllocaldb start MSSQLLocalDB
    echo.
)

:: 2. Execute SQL Script via sqlcmd
where sqlcmd >nul 2>nul
if %ERRORLEVEL% equ 0 (
    echo [*] Executing database creation script via sqlcmd...
    sqlcmd -S "(localdb)\MSSQLLocalDB" -i "%SCRIPT_FILE%"
    if %ERRORLEVEL% equ 0 (
        echo.
        echo =====================================================================
        echo [SUCCESS] Database InventoryDB created and configured successfully!
        echo =====================================================================
        echo You can now run run.bat or open the solution in Visual Studio.
        echo Default Login: admin / Admin@123
        echo.
        pause
        exit /b 0
    ) else (
        echo.
        echo [*] Trying with localhost server instance...
        sqlcmd -S "." -i "%SCRIPT_FILE%"
        if %ERRORLEVEL% equ 0 (
            echo.
            echo =====================================================================
            echo [SUCCESS] Database InventoryDB created successfully on local SQL Server!
            echo =====================================================================
            pause
            exit /b 0
        )
    )
)

echo.
echo =====================================================================
echo [MANUAL SETUP INSTRUCTIONS]
echo If sqlcmd is not installed, follow these simple steps:
echo 1. Open SQL Server Management Studio (SSMS).
echo 2. Connect to: (localdb)\MSSQLLocalDB (or your SQL Server instance).
echo 3. Open file: "%SCRIPT_FILE%"
echo 4. Click Execute (F5).
echo =====================================================================
echo.
pause
