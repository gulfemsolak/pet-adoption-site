# Rollback rehearsal (PET-43 / OPS-05)

| Item | Value |
|---|---|
| Date | 2026-12-13 (15:54–15:56 UTC) |
| Who | Gülfem Solak (run with Claude Code) |
| Environment | Local Docker test environment: Docker 29.8.1 on macOS (Apple M2), container `pet-adoption-test`, <http://localhost:8081>, volume `pet-adoption-test-data`, `ASPNETCORE_ENVIRONMENT=Development`, fake staff code `rehearsal-only-fake-code` |
| Good version A | `abc91e771842fca06b6367b99e8703b583bf5320` – head of `PET-7-test-deployment` (PR #59). `origin/main` (`429d671`) could not be used because it does not have the versioned `/health` yet; after PET-7 is merged, A will normally be `git rev-parse origin/main`. |
| Broken version | `pet-adoption-api:broken-exercise` (`APP_VERSION=broken-exercise`), built from a throwaway local branch `PET-43-broken-exercise` (commit `e1fdfb3` on top of A) whose `/health` returns **503** `{"status":"broken"}`. The branch was never pushed and was deleted after the build; no broken code is in this PR. |
| Scripts | `scripts/deploy-test.sh`, `scripts/rollback-test.sh` from this branch (`aff75c1`) |
| Outcome | **Pass** – the health gate stopped the broken deploy, the rollback restored A, `/health` confirmed version A, the smoke test passed and the fake application survived. |

## Steps, timings and outcome

| # | Step | Command | Start (UTC) | End (UTC) | Time | Outcome |
|---|---|---|---|---|---|---|
| 0a | Build image A | `docker build --build-arg APP_VERSION=<A> -t pet-adoption-api:<A> .` (clean worktree at A) | – | – | 4.7 s | Built (layers cached) |
| 0b | Build broken image | `docker build --build-arg APP_VERSION=broken-exercise -t pet-adoption-api:broken-exercise .` (throwaway branch) | – | – | 5.7 s | Built |
| 1 | Deploy good version A | `scripts/deploy-test.sh <A>` | 15:54:22 | 15:54:24 | 2 s | `DEPLOYED <A> OK`; health 200, version A; smoke test passed; `.deploy/last-good-tag` = A |
| 1b | Submit one fake application to A | `curl` POST `/Applications/Submit` (`rehearsal.ada@example.com`, "Test Applicant Ada…") | 15:54:24 | 15:54:24 | <1 s | Application `c5e44fdd-f00d-47f0-8d77-7bc69a09250c` created; staff review page lists it |
| 3 | Deploy broken version | `scripts/deploy-test.sh broken-exercise` | 15:54:24 | 15:55:27 | 63 s | **`DEPLOY FAILED: /health did not return 200 within 60 s.`**, exit 1; container answers `503 {"status":"broken","version":"broken-exercise"}`; last-good-tag still A |
| 4 | Roll back | `scripts/rollback-test.sh` (no argument → last good tag A) | 15:55:27 | 15:55:30 | 3 s | `ROLLED BACK to <A> OK`; health 200 with **version A**; smoke test passed |
| 5 | Check data after rollback | Staff sign-in + `GET /Applications/Review` | 15:55:30 | 15:55:30 | <1 s | Application `c5e44fdd-…` still listed (volume kept) |

**Time to restore:** 3 s from starting the rollback to a healthy version A.
**Total outage:** 66 s (15:54:24 → 15:55:30): the old container is removed before the new one is checked, so the 60 s health wait of the broken deploy is downtime.

`.deploy/history.log` after the rehearsal:

```text
2026-12-13T15:54:24Z abc91e771842fca06b6367b99e8703b583bf5320 OK
2026-12-13T15:55:27Z broken-exercise FAILED
2026-12-13T15:55:30Z abc91e771842fca06b6367b99e8703b583bf5320 OK
```

## Problems seen and what we changed

| Problem | Change |
|---|---|
| After `DEPLOY FAILED` the script did not say how to recover; you had to know about `rollback-test.sh`. | `deploy-test.sh` now prints `To restore the last good version run: scripts/rollback-test.sh (last good: <tag>)` on any failure (this PR). |
| `origin/main` had no versioned `/health`, so it could not be the good version. | Used the PET-7 head as A; recorded above. Not a problem once PET-7 is merged. |
| A failing deploy takes the full 60 s and the old container is already gone, so users see 66 s of outage. | Accepted for the course test environment (single container, fake data). Recorded as a known limitation; a blue/green switch (start the new container on another port, swap only after `/health` passes) would remove it. |
| A broken version that still answers `/health` 200 would be marked "last good". | The smoke test catches broken pages/API; for anything else, roll back with an explicit tag from `docs/deployment-log.md` or `.deploy/history.log`: `scripts/rollback-test.sh <tag>`. |

## Data compatibility: what rollback does and does not undo

- **Rollback swaps the image only.** `rollback-test.sh` runs the older image in
  a new `pet-adoption-test` container; nothing else changes.
- **Kept:** the `pet-adoption-test-data` volume (`/app/App_Data/applications.db`,
  the SQLite adoption applications). Applications submitted on the newer
  version are still there after the rollback (shown in the rehearsal).
- **Reset:** animals and placements are held in memory, so every deploy and
  every rollback starts them again from the fake seed data. Placements
  confirmed on the newer version are lost.
- **Not undone:** anything the newer version wrote to the volume (new rows,
  changed statuses, new tables or columns) stays. The older version must be
  able to read it.
- **Rule for schema changes:** keep them backward compatible for at least one
  release – add tables or nullable columns, never drop or rename a column (or
  change its meaning) in the same release that starts using the new shape.
  Today `SqliteApplicationStore` only runs `CREATE TABLE IF NOT EXISTS` and
  reads named columns, so an older version ignores added columns.
- **Back up the volume before a deploy** that changes stored data (from the
  folder where the backup should go):

  ```bash
  docker run --rm -v pet-adoption-test-data:/data -v "$PWD":/backup busybox \
    tar czf /backup/app-data-$(date -u +%Y%m%d-%H%M%S).tgz -C /data .
  ```

- **Restore a backup** (only if the newer version damaged the data; this
  replaces everything on the volume):

  ```bash
  docker stop pet-adoption-test
  docker run --rm -v pet-adoption-test-data:/data -v "$PWD":/backup busybox \
    sh -c 'rm -rf /data/* && tar xzf /backup/app-data-<date>.tgz -C /data'
  scripts/rollback-test.sh <previous-tag>
  ```

  Both commands were tried on 2026-12-13: the archive contained
  `applications.db`, and a restore into a new volume kept the owner
  (uid 1654, the non-root `app` user).

## How to repeat the rehearsal

1. `scripts/deploy-test.sh <A>` with an image for A (normally `git checkout main && git pull && scripts/deploy-test.sh`).
2. Submit one fake application at <http://localhost:8081/Applications/Submit> (email `@example.com`) and note its reference.
3. Make a broken image **locally only**: `git switch -c PET-43-broken-exercise`, make `/health` return 503 in `src/PetAdoption.Api/Operations/HealthEndpoint.cs`, `docker build --build-arg APP_VERSION=broken-exercise -t pet-adoption-api:broken-exercise .`, then `git switch -` and `git branch -D PET-43-broken-exercise` (do not push).
4. `scripts/deploy-test.sh broken-exercise` → must end with `DEPLOY FAILED` and exit 1.
5. `scripts/rollback-test.sh` → must end with `ROLLED BACK to <A> OK`.
6. Sign in as staff (`STAFF_ACCESS_CODE` used at deploy time) and check that the application from step 2 is still on the review page.
7. Add the rows to `docs/deployment-log.md`.

## Raw output

```text
### Step 1 – deploy good version A (abc91e771842fca06b6367b99e8703b583bf5320)   start 15:54:22
== Deploy pet-adoption-api:abc91e771842fca06b6367b99e8703b583bf5320 to pet-adoption-test (http://localhost:8081) at 2026-12-13T15:54:22Z
== Replacing container pet-adoption-test
== Waiting up to 60 s for http://localhost:8081/health
Health: {"status":"ok","version":"abc91e771842fca06b6367b99e8703b583bf5320"}
== Smoke test
ok   /health 200 version=abc91e771842fca06b6367b99e8703b583bf5320
ok   /api/animals 200 (3 available animals)
ok   /Animals 200 with shared layout header
SMOKE TEST PASSED for http://localhost:8081
Duration: 2 s
DEPLOYED abc91e771842fca06b6367b99e8703b583bf5320 OK
exit=0   end 15:54:24
### Step 1b – submit one fake application to A   start 15:54:24
Submitted application id: c5e44fdd-f00d-47f0-8d77-7bc69a09250c
Staff review page lists it (count): 1   end 15:54:24
last-good-tag: abc91e771842fca06b6367b99e8703b583bf5320
### Step 3 – deploy broken version (broken-exercise)   start 15:54:24
== Deploy pet-adoption-api:broken-exercise to pet-adoption-test (http://localhost:8081) at 2026-12-13T15:54:24Z
== Replacing container pet-adoption-test
== Waiting up to 60 s for http://localhost:8081/health
DEPLOY FAILED: /health did not return 200 within 60 s.
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.4 ms (trace 00-7c75f8f80e8e2f2b5af352d760dde8f5-2766e25278adcc63-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.3 ms (trace 00-5d2c98f878d54e1aac90cd0245583167-39406c118ca12f92-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.3 ms (trace 00-f80c96a4226d25fc3b30a490877e115e-fa7df166084995ce-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.4 ms (trace 00-a4df3246dfa1d14a4cfbb5fb780ceae0-702aa80f4ca93df1-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.4 ms (trace 00-131d3f3d350868e3b42c7d27e5fde092-c3fd0b4e77a44a15-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.4 ms (trace 00-39295eada235d8c7b14af4f2b64af6e4-68e690757b665c9a-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.4 ms (trace 00-4308ead977da3a016df65059f6361b11-cd3ad3350ca20929-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.5 ms (trace 00-7dc0b073318e170ba7568efa8ef41579-64f3847c7d42b82a-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.9 ms (trace 00-aa5c32b6d6b346098669d68763b737bc-22f84dd3af65fd68-00)
info: PetAdoption.Api.Operations.RequestLoggingMiddleware[0]
      HTTP GET /health responded 503 in 0.4 ms (trace 00-346dc5136220e7d469b9b079b573b43c-bfd2c7abea8a0dc0-00)
exit=1   end 15:55:27
Broken container /health: {"status":"broken","version":"broken-exercise"} HTTP 503
last-good-tag still: abc91e771842fca06b6367b99e8703b583bf5320
### Step 4 – roll back to last good tag   start 15:55:27
Using last good tag from .deploy/last-good-tag: abc91e771842fca06b6367b99e8703b583bf5320
== Rollback to pet-adoption-api:abc91e771842fca06b6367b99e8703b583bf5320 at 2026-12-13T15:55:28Z
Currently answering /health: nothing (down or unhealthy)
== Deploy pet-adoption-api:abc91e771842fca06b6367b99e8703b583bf5320 to pet-adoption-test (http://localhost:8081) at 2026-12-13T15:55:28Z
== Replacing container pet-adoption-test
== Waiting up to 60 s for http://localhost:8081/health
Health: {"status":"ok","version":"abc91e771842fca06b6367b99e8703b583bf5320"}
== Smoke test
ok   /health 200 version=abc91e771842fca06b6367b99e8703b583bf5320
ok   /api/animals 200 (3 available animals)
ok   /Animals 200 with shared layout header
SMOKE TEST PASSED for http://localhost:8081
Duration: 2 s
DEPLOYED abc91e771842fca06b6367b99e8703b583bf5320 OK
Rollback time: 2 s
ROLLED BACK to abc91e771842fca06b6367b99e8703b583bf5320 OK
exit=0   end 15:55:30
### Step 5 – application from step 1b still there?   start 15:55:30
Staff review page lists c5e44fdd-f00d-47f0-8d77-7bc69a09250c (count): 1   end 15:55:30
### history.log
2026-12-13T15:54:24Z abc91e771842fca06b6367b99e8703b583bf5320 OK
2026-12-13T15:55:27Z broken-exercise FAILED
2026-12-13T15:55:30Z abc91e771842fca06b6367b99e8703b583bf5320 OK
```
