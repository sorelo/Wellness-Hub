$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    Write-Host "Pornire containere Wellness Hub (PostgreSQL + Web)..." -ForegroundColor Green
    docker compose -f deploy/docker-compose.yml up -d --build
    Write-Host "Aplicația rulează la: http://localhost:8080" -ForegroundColor Yellow
} finally {
    Pop-Location
}
