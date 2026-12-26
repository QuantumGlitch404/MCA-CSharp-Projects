# Read-only smoke tests for Windows PowerShell 5.1+; run from any directory.
param([switch]$Database)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$expected = @('Web.config','Login.aspx','Signup.aspx','Profile.aspx','Tickets.aspx','Payments.aspx',
  'AiAssistant.aspx','ImportExport.aspx','PaymentReceipt.aspx','Database\upgrade_features.sql','App_Code\SecurePage.cs')
foreach ($file in $expected) {
  if (-not (Test-Path (Join-Path $root $file))) { throw "Missing project file: $file" }
}
[xml]$config = Get-Content (Join-Path $root 'Web.config') -Raw
if ($config.configuration.system.web.authentication.mode -ne 'Forms') { throw 'Forms authentication not configured' }
if ($config.configuration.connectionStrings.add.connectionString -notmatch 'CampusTransitDB') { throw 'Expected LocalDB connection not configured' }
Write-Host '[PASS] Web Forms files and Web.config'
if ($Database) {
  $db = New-Object System.Data.SqlClient.SqlConnection($config.configuration.connectionStrings.add.connectionString)
  try {
    $db.Open()
    $command = $db.CreateCommand()
    $command.CommandText = @'
SELECT COUNT(*) FROM sys.tables WHERE name IN
('Users','Buses','Routes','Stops','Students','TransportRequests','BusPasses',
'Notifications','SupportTickets','TicketReplies','GatewayOrders')
'@
    $count = [int]$command.ExecuteScalar()
    if ($count -ne 11) { throw "Expected 11 tables; found $count. Run Database/upgrade_features.sql." }
    Write-Host '[PASS] Existing and extended SQL tables (11 total)'
  }
  finally { $db.Dispose() }
}
Write-Host 'Smoke test complete; this test does not modify the database.'
