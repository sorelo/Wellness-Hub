$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    docker compose -f deploy/docker-compose.yml logs -f --tail=100
} finally {
    Pop-Location
}
