#!/usr/bin/env bash
# PET-43 / OPS-05: roll the test environment back to an earlier image.
#
#   scripts/rollback-test.sh [previous-tag]
#
# Without an argument it uses .deploy/last-good-tag, the last tag that
# scripts/deploy-test.sh deployed successfully. The image must still exist
# locally (rollback never rebuilds). It redeploys that image with
# scripts/deploy-test.sh (same container, port and data volume), then
# confirms /health reports version == <previous-tag>.
#
# Rollback swaps the image only. The pet-adoption-test-data volume (SQLite
# applications) is kept; see docs/operations-guide.md "Rollback".
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repo_root"

port="${DEPLOY_PORT:-8081}"
base_url="http://localhost:$port"
tag="${1:-}"
if [[ -z "$tag" ]]; then
  if [[ ! -s .deploy/last-good-tag ]]; then
    echo "No tag given and .deploy/last-good-tag is missing. Usage: scripts/rollback-test.sh <previous-tag>" >&2
    exit 2
  fi
  tag="$(cat .deploy/last-good-tag)"
  echo "Using last good tag from .deploy/last-good-tag: $tag"
fi

image="pet-adoption-api:$tag"
if ! docker image inspect "$image" >/dev/null 2>&1; then
  echo "ROLLBACK FAILED: image $image does not exist locally (rollback never rebuilds)." >&2
  exit 1
fi

started_at="$(date -u +%s)"
echo "== Rollback to $image at $(date -u +%Y-%m-%dT%H:%M:%SZ)"
running="$(curl -fsS --max-time 2 "$base_url/health" 2>/dev/null | sed -n 's/.*"version":"\([^"]*\)".*/\1/p' || true)"
echo "Currently answering /health: ${running:-nothing (down or unhealthy)}"

scripts/deploy-test.sh "$tag"

version="$(curl -fsS "$base_url/health" | sed -n 's/.*"version":"\([^"]*\)".*/\1/p')"
if [[ "$version" != "$tag" ]]; then
  echo "ROLLBACK FAILED: /health reports '$version', expected '$tag'." >&2
  exit 1
fi
echo "Rollback time: $(( $(date -u +%s) - started_at )) s"
echo "ROLLED BACK to $tag OK"
