#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"
echo "Construire imagine Docker Wellness Hub..."
docker compose -f deploy/docker-compose.yml build
