#requires -Version 7.0
param([Parameter(Mandatory)][scriptblock] $Run)

$ErrorActionPreference = 'Stop'
$bin = $env:TOURCORE_POSTGRES_BIN
if (!$bin -and $IsWindows -and (Test-Path "$env:ProgramFiles/PostgreSQL/18/bin/initdb.exe")) {
    $bin = "$env:ProgramFiles/PostgreSQL/18/bin"
}
if (!$bin) {
    $bin = & pg_config --bindir
    if ($LASTEXITCODE -ne 0) {
        throw 'Set TOURCORE_POSTGRES_BIN to the PostgreSQL server bin directory.'
    }
}
foreach ($tool in 'initdb', 'pg_ctl', 'psql') {
    Get-Command (Join-Path $bin $tool) -CommandType Application -ErrorAction Stop | Out-Null
}

$listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
try {
    $listener.Start()
    $port = $listener.LocalEndpoint.Port
}
finally {
    $listener.Stop()
}

$previousPassword = $env:PGPASSWORD
$previousConnection = $env:TOURCORE_TEST_POSTGRES
$parent = (Resolve-Path -LiteralPath ([IO.Path]::GetTempPath())).Path
$name = 'tourcore-pg-' + [guid]::NewGuid().ToString('N')
$directory = Join-Path $parent $name
$data = Join-Path $directory 'data'
$passwordFile = Join-Path $directory 'password'
$started = $false
New-Item -ItemType Directory -Path $directory -ErrorAction Stop | Out-Null
try {
    if (!$IsWindows) {
        & chmod 700 $directory
        if ($LASTEXITCODE -ne 0) {
            throw 'Cannot restrict temporary directory access.'
        }
    }
    $env:PGPASSWORD = [guid]::NewGuid().ToString('N')
    Set-Content -LiteralPath $passwordFile -Value $env:PGPASSWORD -Encoding ascii
    & "$bin/initdb" -D $data -U postgres --auth=scram-sha-256 --pwfile="$passwordFile" -E UTF8 --locale=C | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw 'PostgreSQL initialization failed.'
    }
    Remove-Item -LiteralPath $passwordFile
    Write-Host "Starting temporary PostgreSQL on 127.0.0.1 port $port"
    & "$bin/pg_ctl" -D $data -l "$directory/server.log" -o "-h 127.0.0.1 -p $port -c unix_socket_directories=" -w start
    if ($LASTEXITCODE -ne 0) {
        Get-Content -LiteralPath "$directory/server.log" -Tail 10
        throw 'Temporary PostgreSQL startup failed.'
    }
    $started = $true
    $key = [guid]::NewGuid().ToString('N')
    @(
        "CREATE ROLE tourcore_test LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE PASSWORD '$key';"
        'CREATE DATABASE tourcore_catalog_test OWNER tourcore_test;'
    ) | & "$bin/psql" -X -w -h 127.0.0.1 -p $port -U postgres -d postgres -v ON_ERROR_STOP=1
    if ($LASTEXITCODE -ne 0) {
        throw 'Temporary database creation failed.'
    }
    $env:PGPASSWORD = $null
    $env:TOURCORE_TEST_POSTGRES = "Host=127.0.0.1;Port=$port;Database=tourcore_catalog_test;Username=tourcore_test;Password=$key"
    & $Run
}
finally {
    $env:PGPASSWORD = $previousPassword
    $env:TOURCORE_TEST_POSTGRES = $previousConnection
    if ($started -or (Test-Path -LiteralPath "$data/postmaster.pid")) {
        & "$bin/pg_ctl" -D $data -m fast -w stop
        if ($LASTEXITCODE -ne 0) {
            throw "Could not stop PostgreSQL. Preserved $directory."
        }
    }
    $folder = Get-Item -LiteralPath $directory
    if ($folder.LinkType -or $folder.FullName -ne (Join-Path $parent $name)) {
        throw 'Unexpected temporary database path.'
    }
    Remove-Item -LiteralPath $folder.FullName -Recurse -Force
}
