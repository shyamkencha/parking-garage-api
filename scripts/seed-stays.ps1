[CmdletBinding()]
param(
    [int]$Count = 100000,
    [int]$Inside = 20,
    [int]$Days = 365,
    [double]$Seed = 0.42,
    [switch]$Reset
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$resetValue = if ($Reset) { 1 } else { 0 }

(Get-Content -Raw (Join-Path $PSScriptRoot 'seed-stays.sql')) -replace "`r`n", "`n" |
    docker compose --project-directory $root exec -T db psql -U parking -d parking_garage `
        -v ON_ERROR_STOP=1 `
        -v count=$Count -v inside=$Inside -v days=$Days -v reset=$resetValue `
        -v seed=$($Seed.ToString([cultureinfo]::InvariantCulture))

if ($LASTEXITCODE -ne 0) { throw "Seeding failed." }
