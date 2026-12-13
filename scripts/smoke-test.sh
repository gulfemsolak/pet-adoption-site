#!/usr/bin/env bash
# PET-7 / OPS-02: smoke test a running deployment.
#
#   scripts/smoke-test.sh <base-url> [expected-version]
#   scripts/smoke-test.sh http://localhost:8081 "$(git rev-parse HEAD)"
#
# Checks: /health is 200 with status "ok" (and the expected version),
# GET /api/animals is 200 with a JSON array, GET /Animals is 200 and shows
# the shared layout header. Exits non-zero on the first failure.
set -euo pipefail

base_url="${1:?Usage: scripts/smoke-test.sh <base-url> [expected-version]}"
base_url="${base_url%/}"
expected_version="${2:-}"
body_file="$(mktemp)"
trap 'rm -f "$body_file"' EXIT

fail() {
  echo "SMOKE FAIL: $*" >&2
  exit 1
}

get() {
  # Prints the HTTP status code; the body goes to $body_file.
  curl -sS -o "$body_file" -w '%{http_code}' --max-time 10 "$base_url$1" || echo "000"
}

status="$(get /health)"
[[ "$status" == "200" ]] || fail "/health returned HTTP $status"
grep -q '"status":"ok"' "$body_file" || fail "/health body has no \"status\":\"ok\": $(cat "$body_file")"
version="$(sed -n 's/.*"version":"\([^"]*\)".*/\1/p' "$body_file")"
if [[ -n "$expected_version" && "$version" != "$expected_version" ]]; then
  fail "/health version is '$version', expected '$expected_version'"
fi
echo "ok   /health 200 version=$version"

status="$(get /api/animals)"
[[ "$status" == "200" ]] || fail "/api/animals returned HTTP $status"
[[ "$(head -c 1 "$body_file")" == "[" ]] || fail "/api/animals did not return a JSON array"
echo "ok   /api/animals 200 ($(grep -o '"id":' "$body_file" | wc -l | tr -d ' ') available animals)"

status="$(get /Animals)"
[[ "$status" == "200" ]] || fail "/Animals returned HTTP $status"
grep -q 'class="site-header"' "$body_file" || fail "/Animals does not show the shared layout header"
echo "ok   /Animals 200 with shared layout header"

echo "SMOKE TEST PASSED for $base_url"
