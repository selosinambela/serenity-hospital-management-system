param([string]$PostgresBin = 'C:\Program Files\PostgreSQL\18\bin')
$ErrorActionPreference = 'Stop'
# Uses a NEW loopback-only disposable cluster. Never accepts a remote connection string.
$testRoot = Join-Path $PSScriptRoot ('obj\' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $testRoot -Force | Out-Null
$listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
$listener.Start()
$port = $listener.LocalEndpoint.Port
$listener.Stop()
$pgData = Join-Path $testRoot 'data'
$psql = Join-Path $PostgresBin 'psql.exe'
$pgCtl = Join-Path $PostgresBin 'pg_ctl.exe'
& (Join-Path $PostgresBin 'initdb.exe') -D $pgData -U postgres -A trust --encoding=UTF8 --locale=C | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'Test cluster initialization failed.' }
$started = $false
try {
    $logPath = Join-Path $testRoot 'postgres.log'
    # Wait only for pg_ctl, not its persistent server process or inherited pipe handles.
    $start = Start-Process -FilePath $pgCtl -ArgumentList @('-D', "`"$pgData`"", '-l', "`"$logPath`"", '-o', "`"-h 127.0.0.1 -p $port`"", '-w', 'start') -WindowStyle Hidden -PassThru
    $start.WaitForExit()
    if ($start.ExitCode -ne 0) { throw 'Test cluster startup failed.' }
    $started = $true
    $connection = @('-h', '127.0.0.1', '-p', "$port", '-U', 'postgres', '-d', 'postgres', '-w', '-X', '-v', 'ON_ERROR_STOP=1')
    & $psql @connection -q -c 'CREATE ROLE anon NOLOGIN;' | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Test role initialization failed.' }
    $schema = Join-Path $PSScriptRoot '..\..\Database\schema_dan_seed.sql'
    # Suppress temporary generated credentials from the schema's final SELECT.
    & $psql @connection -q -f $schema | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Schema failed in isolated test cluster.' }
    $migration = Join-Path $PSScriptRoot '..\..\Database\migrations\20261127_workflow_hardening.sql'
    # Reapplying must be safe and must preserve users and the existing schema.
    1..2 | ForEach-Object {
        & $psql @connection -q -f $migration | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Additive workflow migration failed.' }
    }
    & $psql @connection -f (Join-Path $PSScriptRoot 'master_data.sql')
    if ($LASTEXITCODE -ne 0) { throw 'Master data regression failed.' }
    & $psql @connection -f (Join-Path $PSScriptRoot 'workflow.sql')
    if ($LASTEXITCODE -ne 0) { throw 'Database workflow regression failed.' }
    & $psql @connection -f (Join-Path $PSScriptRoot 'concurrency.sql')
    if ($LASTEXITCODE -ne 0) { throw 'Concurrent workflow regression failed.' }
} finally {
    if ($started) { & $pgCtl -D $pgData -m fast -w stop | Out-Null }
}
