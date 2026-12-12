#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"
echo "Oprire containere Wellness Hub..."
if [[ "${1:-}" == "--clean" ]]; then
  docker compose -f deploy/docker-compose.yml down -v --remove-orphans
else
  docker compose -f deploy/docker-compose.yml down --remove-orphans
fi
