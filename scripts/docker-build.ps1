$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    Write-Host "Construire imagine Docker Wellness Hub..." -ForegroundColor Cyan
    docker compose -f deploy/docker-compose.yml build
} finally {
    Pop-Location
}
