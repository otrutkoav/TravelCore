[CmdletBinding()]
param(
    [string]$PostgresBin = 'C:\Program Files\PostgreSQL\18\bin',
    [int]$Port = 5432,
    [string]$Administrator = 'postgres',
    [switch]$InitializeManagement
)

$ErrorActionPreference = 'Stop'
$api = Join-Path $PSScriptRoot 'src/TourCore.Identity.Api'
$infra = Join-Path $PSScriptRoot 'src/TourCore.Identity.Infrastructure'
$psql = Join-Path $PostgresBin 'psql.exe'
$previousPassword = $env:PGPASSWORD
$previousEnvironment = $env:ASPNETCORE_ENVIRONMENT
$previousConnection = $env:ConnectionStrings__IdentityDb
Push-Location (Join-Path $PSScriptRoot '../TourCore')
try {
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $secret = dotnet user-secrets list --project $api | Where-Object { $_ -like 'ConnectionStrings:IdentityDb = *' }
    if ($LASTEXITCODE) { throw 'Cannot read Identity user secrets.' }
    if (!$secret) {
        $password = Read-Host "Local PostgreSQL password for $Administrator" -AsSecureString
        $env:PGPASSWORD = [System.Net.NetworkCredential]::new('', $password).Password
        $bytes = New-Object byte[] 32
        $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
        $rng.GetBytes($bytes)
        $rng.Dispose()
        $key = [Convert]::ToBase64String($bytes)
        $parameters = @('-X', '-w', '-h', 'localhost', '-p', $Port, '-U', $Administrator, '-d', 'postgres', '-v', 'ON_ERROR_STOP=1')
        $existing = & $psql @parameters -Atc "SELECT 1 FROM pg_roles WHERE rolname='tourcore_identity' UNION SELECT 1 FROM pg_database WHERE datname='TourCoreIdentityDb'"
        if ($LASTEXITCODE -or $existing) { throw 'Cannot provision. Check privileges or configure the existing dedicated database in user secrets.' }
        "CREATE ROLE tourcore_identity LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE PASSWORD '$key';" | & $psql @parameters
        if ($LASTEXITCODE) { throw 'Cannot create Identity role.' }
        'CREATE DATABASE "TourCoreIdentityDb" OWNER tourcore_identity;' | & $psql @parameters
        if ($LASTEXITCODE) { throw 'Cannot create Identity database.' }
        'REVOKE ALL ON DATABASE "TourCoreIdentityDb" FROM PUBLIC;' | & $psql @parameters
        if ($LASTEXITCODE) { throw 'Cannot restrict database access.' }
        $connection = "Host=localhost;Port=$Port;Database=TourCoreIdentityDb;Username=tourcore_identity;Password=$key"
        @{ConnectionStrings = @{IdentityDb = $connection}} | ConvertTo-Json | dotnet user-secrets set --project $api
        if ($LASTEXITCODE) { throw 'Cannot save Identity user secrets.' }
    } else {
        $connection = ($secret -split ' = ', 2)[1]
    }
    $env:PGPASSWORD = $previousPassword
    $parsed = New-Object System.Data.Common.DbConnectionStringBuilder
    $parsed.psbase.ConnectionString = $connection
    if ($parsed['Database'] -cne 'TourCoreIdentityDb' -or $parsed['Username'] -cne 'tourcore_identity' -or
        $parsed['Host'] -ne 'localhost' -or $parsed['Port'] -ne "$Port") {
        throw 'Expected local TourCoreIdentityDb with dedicated role and matching port.'
    }
    $env:ConnectionStrings__IdentityDb = $connection
    dotnet tool restore
    if ($LASTEXITCODE) { throw 'Cannot restore local tools.' }
    dotnet build $api -m:1
    if ($LASTEXITCODE) { throw 'Cannot build Identity.' }
    dotnet ef database update --project $infra --startup-project $api --no-build
    if ($LASTEXITCODE) { throw 'Identity migration failed.' }
    $bootstrap = @('--bootstrap')
    if ($InitializeManagement) {
        $bootstrap += '--initialize-management'
    }
    dotnet run --project $api --no-build --no-launch-profile -- @bootstrap
    if ($LASTEXITCODE) { throw 'Identity bootstrap failed.' }
} finally {
    $env:PGPASSWORD = $previousPassword
    $env:ASPNETCORE_ENVIRONMENT = $previousEnvironment
    $env:ConnectionStrings__IdentityDb = $previousConnection
    Pop-Location
}
