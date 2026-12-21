#requires -Version 7.0
[CmdletBinding()]
param(
    [ValidateSet('All', 'TourCore', 'Identity', 'Pricing', 'Search', 'BackOffice', 'SearchUI')]
    [string] $Target = 'All',
    [switch] $WithPostgres,
    [switch] $TemporaryPostgres
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$solutions = [ordered]@{
    TourCore = 'TourCore/TourCore.sln'
    Identity = 'TourCoreIdentity/TourCoreIdentity.sln'
    Pricing = 'TourCorePricing/TourCorePricing.sln'
    Search = 'TourCoreSearch/TourCoreSearch.slnx'
}
$apps = [ordered]@{
    BackOffice = 'Frontend/apps/backoffice'
    SearchUI = 'Frontend/apps/search'
}
$databases = @{
    TourCore = 'TOURCORE_TEST_POSTGRES'
    Pricing = 'PRICING_TEST_POSTGRES'
}

function Invoke-VerificationCommand {
    param([string] $Tool, [string[]] $Arguments)

    Write-Host "> $Tool $Arguments"
    & $Tool @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Tool $Arguments failed with exit code $LASTEXITCODE."
    }
}

function Test-BackendSolution {
    param([string] $Name)

    $path = Join-Path $root $solutions[$Name]
    $solution = Split-Path $path -Leaf
    # SDK and test runner selection depend on the working directory (TourCore/global.json).
    Push-Location -LiteralPath (Split-Path $path -Parent)
    try {
        Invoke-VerificationCommand dotnet @('build', $solution, '-c', 'Release', '-m:1')
        if ($Name -eq 'TourCore') {
            # Microsoft.Testing.Platform includes the workspace architecture tests.
            Invoke-VerificationCommand dotnet @('test', '--solution', $solution, '--configuration', 'Release', '--no-build')
        }
        else {
            Invoke-VerificationCommand dotnet @('test', $solution, '-c', 'Release', '--no-build', '-m:1')
        }
    }
    finally {
        Pop-Location
    }
}

function Test-FrontendApp {
    param([string] $Name)

    Push-Location -LiteralPath (Join-Path $root $apps[$Name])
    try {
        Invoke-VerificationCommand npm @('ci', '--no-fund', '--no-audit')
        Invoke-VerificationCommand node @('--test', '../../tests/architecture.test.mjs')
        Invoke-VerificationCommand npm @('run', 'build')
    }
    finally {
        Pop-Location
    }
}

$targets = if ($Target -eq 'All') {
    @($solutions.Keys) + @($apps.Keys)
}
else {
    @($Target)
}

if ($TemporaryPostgres) {
    if ($WithPostgres -or $Target -ne 'TourCore') {
        throw 'Use -TemporaryPostgres only with -Target TourCore and without -WithPostgres.'
    }
    & "$PSScriptRoot/temporary-postgres.ps1" -Run {
        Test-BackendSolution TourCore
    }
    return
}

$originalSettings = @{}
try {
    if ($WithPostgres -and $Target -notin 'All', 'TourCore', 'Pricing') {
        throw 'Use -WithPostgres with TourCore, Pricing or All.'
    }
    foreach ($name in $targets) {
        if (!$databases.ContainsKey($name)) {
            continue
        }
        $variable = $databases[$name]
        $value = [Environment]::GetEnvironmentVariable($variable)
        if ($WithPostgres) {
            if ([string]::IsNullOrWhiteSpace($value)) {
                throw "Set $variable to a dedicated test database for $name."
            }
        }
        else {
            Write-Host "$name PostgreSQL tests disabled. Use -WithPostgres to include them."
            $originalSettings[$variable] = $value
            [Environment]::SetEnvironmentVariable($variable, $null)
        }
    }
    foreach ($name in $targets) {
        Write-Host "=== $name ==="
        if ($solutions.Contains($name)) {
            Test-BackendSolution $name
        }
        else {
            Test-FrontendApp $name
        }
    }
}
finally {
    foreach ($variable in $originalSettings.Keys) {
        [Environment]::SetEnvironmentVariable($variable, $originalSettings[$variable])
    }
}
