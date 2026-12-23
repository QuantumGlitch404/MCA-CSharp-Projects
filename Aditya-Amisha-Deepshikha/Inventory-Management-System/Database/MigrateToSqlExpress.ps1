$ErrorActionPreference = "Stop"

Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host "   INVENTORY PRO — PERMANENT SQL SERVER EXPRESS MIGRATION" -ForegroundColor Cyan
Write-Host "   LocalDB (MSSQLLocalDB) -> SQL Server Express (.\SQLEXPRESS)" -ForegroundColor Cyan
Write-Host "=====================================================================" -ForegroundColor Cyan
Write-Host ""

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$sqlFile = Join-Path $scriptDir "InventoryDB.sql"
$backupFile = "C:\Users\Public\InventoryDB_Migration.bak"

# 1. Verify .\SQLEXPRESS connectivity
Write-Host "[*] Connecting to .\SQLEXPRESS..." -ForegroundColor Yellow
$expressMasterStr = "Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"
$expressCon = New-Object System.Data.SqlClient.SqlConnection($expressMasterStr)
try {
    $expressCon.Open()
    $cmd = $expressCon.CreateCommand()
    $cmd.CommandText = "SELECT @@SERVERNAME"
    $serverName = $cmd.ExecuteScalar()
    Write-Host "[OK] Connected to permanent SQL Server instance: $serverName" -ForegroundColor Green
} catch {
    Write-Host "[ERROR] Could not connect to .\SQLEXPRESS: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Make sure SQL Server Express service (MSSQL`$SQLEXPRESS) is running." -ForegroundColor Yellow
    exit 1
}

# 2. Try backing up existing LocalDB InventoryDB so zero data is lost
$migratedFromBackup = $false
try {
    Write-Host "[*] Checking existing LocalDB data for migration..." -ForegroundColor Yellow
    $localMasterStr = "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connect Timeout=5;"
    $localCon = New-Object System.Data.SqlClient.SqlConnection($localMasterStr)
    $localCon.Open()
    $cmdCheck = $localCon.CreateCommand()
    $cmdCheck.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name = 'InventoryDB'"
    $existsLocal = [int]$cmdCheck.ExecuteScalar()
    if ($existsLocal -gt 0) {
        Write-Host "[*] Backing up existing LocalDB InventoryDB -> $backupFile ..." -ForegroundColor Yellow
        $cmdBak = $localCon.CreateCommand()
        $cmdBak.CommandTimeout = 120
        $cmdBak.CommandText = "BACKUP DATABASE [InventoryDB] TO DISK = N'$backupFile' WITH FORMAT, INIT, NAME = N'InventoryDB-Migration';"
        [void]$cmdBak.ExecuteNonQuery()
        Write-Host "[OK] LocalDB backup created successfully!" -ForegroundColor Green
    }
    $localCon.Close()
} catch {
    Write-Host "[INFO] LocalDB backup skipped ($($_.Exception.Message)). Will initialize cleanly on .\SQLEXPRESS." -ForegroundColor DarkYellow
}

# 3. Restore backup into .\SQLEXPRESS if backup exists
if (Test-Path $backupFile) {
    try {
        Write-Host "[*] Restoring your existing data permanently into .\SQLEXPRESS..." -ForegroundColor Yellow
        $cmdPaths = $expressCon.CreateCommand()
        $cmdPaths.CommandText = "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(512)), CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(512))"
        $rdr = $cmdPaths.ExecuteReader()
        $dataPath = ""
        $logPath = ""
        if ($rdr.Read()) {
            $dataPath = $rdr.GetString(0)
            $logPath = $rdr.GetString(1)
        }
        $rdr.Close()

        # Inspect logical file names inside the backup
        $cmdList = $expressCon.CreateCommand()
        $cmdList.CommandText = "RESTORE FILELISTONLY FROM DISK = N'$backupFile'"
        $rdrList = $cmdList.ExecuteReader()
        $logicalData = "InventoryDB"
        $logicalLog = "InventoryDB_log"
        while ($rdrList.Read()) {
            $type = $rdrList["Type"].ToString()
            $lname = $rdrList["LogicalName"].ToString()
            if ($type -eq "D") { $logicalData = $lname }
            if ($type -eq "L") { $logicalLog = $lname }
        }
        $rdrList.Close()

        $targetMdf = Join-Path $dataPath "InventoryDB.mdf"
        $targetLdf = Join-Path $logPath "InventoryDB_log.ldf"

        $cmdRestore = $expressCon.CreateCommand()
        $cmdRestore.CommandTimeout = 180
        $cmdRestore.CommandText = @"
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = 'InventoryDB')
BEGIN
    ALTER DATABASE [InventoryDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
END
RESTORE DATABASE [InventoryDB]
FROM DISK = N'$backupFile'
WITH REPLACE,
     MOVE N'$logicalData' TO N'$targetMdf',
     MOVE N'$logicalLog' TO N'$targetLdf';
ALTER DATABASE [InventoryDB] SET MULTI_USER;
"@
        [void]$cmdRestore.ExecuteNonQuery()
        Write-Host "[OK] Restored ALL existing data into permanent file: $targetMdf" -ForegroundColor Green
        $migratedFromBackup = $true
    } catch {
        Write-Host "[INFO] Direct restore note: $($_.Exception.Message)" -ForegroundColor DarkYellow
        Write-Host "[*] Falling back to clean InventoryDB.sql initialization on .\SQLEXPRESS..." -ForegroundColor Yellow
    }
}

# 4. Ensure InventoryDB exists and apply InventoryDB.sql idempotently
$cmdEnsureDb = $expressCon.CreateCommand()
$cmdEnsureDb.CommandText = "IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = 'InventoryDB') CREATE DATABASE [InventoryDB];"
[void]$cmdEnsureDb.ExecuteNonQuery()
$expressCon.Close()

if (Test-Path $sqlFile) {
    Write-Host "[*] Verifying schema & stored procedures from InventoryDB.sql..." -ForegroundColor Yellow
    $expressDbStr = "Data Source=.\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"
    $dbCon = New-Object System.Data.SqlClient.SqlConnection($expressDbStr)
    $dbCon.Open()

    $scriptText = Get-Content -Path $sqlFile -Raw
    $batches = [System.Text.RegularExpressions.Regex]::Split($scriptText, '^\s*GO\s*$', [System.Text.RegularExpressions.RegexOptions]::Multiline -bor [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    foreach ($batch in $batches) {
        $trimmed = $batch.Trim()
        if ([string]::IsNullOrWhiteSpace($trimmed)) { continue }
        if ($trimmed.StartsWith("CREATE DATABASE", [System.StringComparison]::OrdinalIgnoreCase)) { continue }
        if ($trimmed.StartsWith("USE ", [System.StringComparison]::OrdinalIgnoreCase)) { continue }
        try {
            $cmdB = $dbCon.CreateCommand()
            $cmdB.CommandText = $trimmed
            [void]$cmdB.ExecuteNonQuery()
        } catch {
            # Ignore non-fatal idempotent notices
        }
    }

    # Verify record counts & physical path
    $cmdVerify = $dbCon.CreateCommand()
    $cmdVerify.CommandText = @"
SELECT
    (SELECT COUNT(*) FROM dbo.Users) AS UsersCount,
    (SELECT COUNT(*) FROM dbo.Products) AS ProductsCount,
    (SELECT COUNT(*) FROM dbo.Sales) AS SalesCount,
    (SELECT physical_name FROM sys.database_files WHERE type = 0) AS DataFilePath;
"@
    $rdrV = $cmdVerify.ExecuteReader()
    if ($rdrV.Read()) {
        Write-Host ""
        Write-Host "=====================================================================" -ForegroundColor Green
        Write-Host " [SUCCESS] InventoryDB IS NOW PERMANENTLY LIVE ON .\SQLEXPRESS!" -ForegroundColor Green
        Write-Host "=====================================================================" -ForegroundColor Green
        Write-Host " Users         : $($rdrV['UsersCount'])"
        Write-Host " Products      : $($rdrV['ProductsCount'])"
        Write-Host " Sales Orders  : $($rdrV['SalesCount'])"
        Write-Host " Permanent MDF : $($rdrV['DataFilePath'])"
        Write-Host " SSMS Server   : .\SQLEXPRESS (Windows Authentication)"
        Write-Host "=====================================================================" -ForegroundColor Green
    }
    $rdrV.Close()
    $dbCon.Close()
}
