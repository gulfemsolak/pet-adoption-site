#!/usr/bin/env bash
# PET-7 / OPS-02: deploy one image to the local Docker test environment.
#
#   scripts/deploy-test.sh [tag]     (default tag: git rev-parse HEAD)
#
# Uses image pet-adoption-api:<tag> (builds it from the current checkout with
# APP_VERSION=<tag> if it does not exist), replaces container
# pet-adoption-test on port 8081 (DEPLOY_PORT), keeps the named volume
# pet-adoption-test-data, waits up to 60 s for /health, checks that /health
# reports version <tag>, runs scripts/smoke-test.sh and prints
# "DEPLOYED <tag> OK". Any failure exits non-zero.
#
# Every result is appended to .deploy/history.log, and a successful tag is
# written to .deploy/last-good-tag (git-ignored) so scripts/rollback-test.sh
# knows what to return to (PET-43).
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repo_root"

tag="${1:-$(git rev-parse HEAD)}"
image="pet-adoption-api:$tag"
container="pet-adoption-test"
volume="pet-adoption-test-data"
port="${DEPLOY_PORT:-8081}"
base_url="http://localhost:$port"
started_at="$(date -u +%s)"
state_dir="$repo_root/.deploy"
mkdir -p "$state_dir"

record() {
  # record <result>: one line per deployment attempt.
  printf '%s %s %s\n' "$(date -u +%Y-%m-%dT%H:%M:%SZ)" "$tag" "$1" >> "$state_dir/history.log"
}
on_exit() {
  local status=$?
  if [[ $status -ne 0 ]]; then
    record FAILED
    if [[ -s "$state_dir/last-good-tag" ]]; then
      echo "To restore the last good version run: scripts/rollback-test.sh   (last good: $(cat "$state_dir/last-good-tag"))" >&2
    fi
  fi
}
trap on_exit EXIT

echo "== Deploy $image to $container ($base_url) at $(date -u +%Y-%m-%dT%H:%M:%SZ)"

if ! docker image inspect "$image" >/dev/null 2>&1; then
  head_sha="$(git rev-parse HEAD)"
  if [[ "$tag" != "$head_sha" ]]; then
    echo "Image $image not found, and tag is not the checked-out commit ($head_sha)." >&2
    echo "Check out that commit first, or build the image yourself." >&2
    exit 1
  fi
  if [[ -n "$(git status --porcelain --untracked-files=no)" ]]; then
    echo "Warning: the working tree has uncommitted changes; the image will include them." >&2
  fi
  echo "== Building $image"
  docker build --build-arg "APP_VERSION=$tag" -t "$image" .
fi

echo "== Replacing container $container"
docker rm -f "$container" >/dev/null 2>&1 || true
docker run -d --name "$container" \
  -p "$port:8080" \
  -e ASPNETCORE_ENVIRONMENT=Development \
  -e "ApplicationReview__AccessCode=${STAFF_ACCESS_CODE:-}" \
  -v "$volume:/app/App_Data" \
  "$image" >/dev/null

echo "== Waiting up to 60 s for $base_url/health"
health=""
for _ in $(seq 1 60); do
  if health="$(curl -fsS --max-time 2 "$base_url/health" 2>/dev/null)"; then
    break
  fi
  health=""
  sleep 1
done

if [[ -z "$health" ]]; then
  echo "DEPLOY FAILED: /health did not return 200 within 60 s." >&2
  docker logs --tail 20 "$container" >&2 || true
  exit 1
fi
echo "Health: $health"

version="$(printf '%s' "$health" | sed -n 's/.*"version":"\([^"]*\)".*/\1/p')"
if [[ "$version" != "$tag" ]]; then
  echo "DEPLOY FAILED: /health reports version '$version', expected '$tag'." >&2
  exit 1
fi

echo "== Smoke test"
if ! scripts/smoke-test.sh "$base_url" "$tag"; then
  echo "DEPLOY FAILED: smoke test failed." >&2
  exit 1
fi

echo "Duration: $(( $(date -u +%s) - started_at )) s"
printf '%s\n' "$tag" > "$state_dir/last-good-tag"
record OK
echo "DEPLOYED $tag OK"
