#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"
echo "Pornire containere Wellness Hub (PostgreSQL + Web)..."
docker compose -f deploy/docker-compose.yml up -d --build
echo "Aplicatia ruleaza la: http://localhost:8080"
