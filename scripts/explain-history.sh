#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"

docker compose --project-directory "$root" exec -T db psql -U parking -d parking_garage -v ON_ERROR_STOP=1 \
  < "$root/scripts/explain-history.sql"
