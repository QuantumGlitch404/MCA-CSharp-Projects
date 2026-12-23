@echo off
title Migrate InventoryDB to Permanent SQL Server Express
color 0B
net start "MSSQL$SQLEXPRESS" >nul 2>nul
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Database\MigrateToSqlExpress.ps1"
echo.
pause
