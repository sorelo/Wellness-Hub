param(
    [switch]$CleanVolumes
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    Write-Host "Oprire containere Wellness Hub..." -ForegroundColor Yellow
    if ($CleanVolumes) {
        docker compose -f deploy/docker-compose.yml down -v --remove-orphans
    } else {
        docker compose -f deploy/docker-compose.yml down --remove-orphans
    }
} finally {
    Pop-Location
}
