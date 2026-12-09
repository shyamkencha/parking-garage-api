#!/usr/bin/env bash
set -euo pipefail

count=100000
inside=20
days=365
seed=0.42
reset=0

while [[ $# -gt 0 ]]; do
  case "$1" in
    --count)  count="$2"; shift 2 ;;
    --inside) inside="$2"; shift 2 ;;
    --days)   days="$2"; shift 2 ;;
    --seed)   seed="$2"; shift 2 ;;
    --reset)  reset=1; shift ;;
    *) echo "Unknown option: $1" >&2; exit 1 ;;
  esac
done

root="$(cd "$(dirname "$0")/.." && pwd)"

docker compose --project-directory "$root" exec -T db psql -U parking -d parking_garage \
  -v ON_ERROR_STOP=1 -v count="$count" -v inside="$inside" -v days="$days" -v reset="$reset" -v seed="$seed" \
  < "$root/scripts/seed-stays.sql"
