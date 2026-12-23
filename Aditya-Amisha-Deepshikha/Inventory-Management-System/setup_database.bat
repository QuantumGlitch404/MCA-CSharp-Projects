@echo off
setlocal
title Initialize InventoryDB on SQL Server Express
color 0A

net start "MSSQL$SQLEXPRESS" >nul 2>nul
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Database\MigrateToSqlExpress.ps1"
echo.
pause
