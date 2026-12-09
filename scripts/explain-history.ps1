$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

(Get-Content -Raw (Join-Path $PSScriptRoot 'explain-history.sql')) -replace "`r`n", "`n" |
    docker compose --project-directory $root exec -T db psql -U parking -d parking_garage -v ON_ERROR_STOP=1

if ($LASTEXITCODE -ne 0) { throw "The query plans could not be created." }
