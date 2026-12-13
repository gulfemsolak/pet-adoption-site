#!/usr/bin/env bash
# PET-62 / OPS-08: reset the local data to the fake seed data.
#
#   scripts/reset-data.sh          Docker: remove the container and its data volume,
#                                  rebuild, start, wait for /health, print the seeded counts.
#   scripts/reset-data.sh --local  dotnet run: delete the local SQLite applications file;
#                                  restart `dotnet run` afterwards to reseed.
#
# Animals and placements are kept in memory, so they reset on every restart.
# Adoption applications are stored in SQLite (App_Data/applications.db) and
# are only reseeded when that store is empty.
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repo_root"

base_url="${BASE_URL:-http://localhost:8080}"

if [[ "${1:-}" == "--local" ]]; then
  db="src/PetAdoption.Api/App_Data/applications.db"
  if [[ -f "$db" ]]; then
    rm -- "$db"
    echo "Deleted $db"
  else
    echo "Nothing to delete: $db does not exist."
  fi
  echo "Now stop and restart 'dotnet run --project src/PetAdoption.Api' to load the fake seed data again."
  exit 0
elif [[ $# -gt 0 ]]; then
  echo "Usage: scripts/reset-data.sh [--local]" >&2
  exit 2
fi

if ! docker info >/dev/null 2>&1; then
  echo "Docker is not running. Start Docker Desktop, or use: scripts/reset-data.sh --local" >&2
  exit 1
fi

echo "Removing the container and the app-data volume..."
docker compose down -v
echo "Rebuilding and starting..."
docker compose up -d --build

echo "Waiting for $base_url/health ..."
for _ in $(seq 1 60); do
  if curl -fsS "$base_url/health" >/dev/null 2>&1; then
    break
  fi
  sleep 1
done
health="$(curl -fsS "$base_url/health")" || { echo "Health check failed." >&2; docker compose logs api | tail -20 >&2; exit 1; }
echo "Health: $health"

animals_json="$(curl -fsS "$base_url/api/animals")"
available=$(printf '%s' "$animals_json" | grep -o '"id":' | wc -l | tr -d ' ')
echo "Available animals listed by /api/animals: $available"
seed_line="$(docker compose logs api 2>/dev/null | grep -o 'Fake seed data loaded:.*' | tail -1 || true)"
echo "${seed_line:-Seed log line not found (is ASPNETCORE_ENVIRONMENT=Development?)}"
echo "Reset complete."
