# Operations guide

How to deploy the app to the test environment, check that it works, and
find its logs (PET-7 / OPS-02), and how to roll back (PET-43 / OPS-05).
The first-time setup is in the README (PET-63).

## Test environment

| Item | Value |
|---|---|
| Host | Local Docker host (your machine), or the CI runner in the `deploy-test` job |
| Image | `pet-adoption-api:<tag>`, where `<tag>` is the full commit SHA |
| Container | `pet-adoption-test` |
| URL | <http://localhost:8081> (`DEPLOY_PORT` changes the port) |
| Data volume | `pet-adoption-test-data` mounted at `/app/App_Data` (SQLite adoption applications) |
| Environment | `ASPNETCORE_ENVIRONMENT=Development` – the container serves plain HTTP, and outside Development the staff cookie is HTTPS-only (same reason as `compose.yaml`, see README "Run with Docker" → Notes). Development also loads the fake seed data. |
| Staff code | Optional fake code: `STAFF_ACCESS_CODE=demo-only-code scripts/deploy-test.sh`. Pass it again to every deploy **and** `rollback-test.sh`: each starts a new container, and without the code staff sign-in shows `Staff access has not been configured.` |

The test environment is separate from `docker compose` (port 8080, volume
`app-data`), so both can run at the same time.

## Deploy to the test environment

Needs Docker and `curl`. From the repository root:

```bash
scripts/deploy-test.sh                 # deploy the checked-out commit (tag = git rev-parse HEAD)
scripts/deploy-test.sh <commit-sha>    # deploy an image that already exists for that SHA
```

What the script does:

1. Uses image `pet-adoption-api:<tag>`. If it does not exist and `<tag>` is the
   checked-out commit, it builds it with `--build-arg APP_VERSION=<tag>`. It
   refuses to build any other tag, so an image is never labelled with the wrong commit.
2. Stops and removes the old `pet-adoption-test` container (the volume is kept).
3. Starts the new container on port 8081 with the `pet-adoption-test-data` volume.
4. Waits up to 60 s for `GET /health` to return 200.
5. Checks that `/health` reports `version` = `<tag>`.
6. Runs `scripts/smoke-test.sh http://localhost:8081 <tag>`.
7. Prints `DEPLOYED <tag> OK`, or `DEPLOY FAILED: ...` and exits non-zero.

Then add a row to [`deployment-log.md`](deployment-log.md).

In CI, every pull request and every push to `main` runs the same script in
the `deploy-test` job, using the exact image the `docker-image` job built
(saved with `docker save`, passed as an artifact, `docker load`ed). If
`build-test` fails, `docker-image` and `deploy-test` are skipped. The job
summary shows `Deployed <sha> to CI test environment, smoke test passed`.

## Verify a deployment

```bash
curl http://localhost:8081/health
# {"status":"ok","version":"<commit sha>"}
scripts/smoke-test.sh http://localhost:8081 <commit sha>
```

The smoke test checks:

| Check | Pass condition |
|---|---|
| `GET /health` | 200, `"status":"ok"`, `version` equals the expected SHA (if given) |
| `GET /api/animals` | 200 and a JSON array (3 seeded Available animals in Development) |
| `GET /Animals` | 200 and the shared layout header (`class="site-header"`) |

You can also open <http://localhost:8081/Animals> in a browser: you should see
the "Pet Adoption" header with the main menu and the fake animals
(`Test Cat Mia`, `Test Dog Zeytin`, `Test Rabbit Bulut`).

`version` is `dev` when the app runs with `dotnet run` or an image built
without `APP_VERSION` (for example `docker compose up --build`).

## Rollback

If a deploy fails (`DEPLOY FAILED`, non-zero exit) or the new version
misbehaves, go back to the previous image:

```bash
scripts/rollback-test.sh                 # back to .deploy/last-good-tag (last successful deploy)
scripts/rollback-test.sh <previous-sha>  # back to a specific earlier image
```

`deploy-test.sh` appends every attempt to `.deploy/history.log` and writes
each successful tag to `.deploy/last-good-tag` (both git-ignored, local to
your machine). `rollback-test.sh` never rebuilds: the image
`pet-adoption-api:<tag>` must still exist (`docker image ls pet-adoption-api`).
It redeploys it with `deploy-test.sh` and confirms `/health` reports that
version, ending with `ROLLED BACK to <tag> OK`. Record the rollback in
[`deployment-log.md`](deployment-log.md).

The rehearsal (broken `/health` → rollback in 3 s) is recorded in
[`rollback-rehearsal.md`](rollback-rehearsal.md).

### Data compatibility: what rollback does and does not undo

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

## Logs

```bash
docker logs pet-adoption-test            # everything since the container started
docker logs -f --tail 50 pet-adoption-test
```

In CI, the `deploy-test` job prints the last 50 log lines in its
"Container logs" step.

### What is logged

- One line per request: `HTTP <method> <path> responded <status> in <ms> ms (trace <trace id>)`.
- Unhandled errors (outside Development): `Unhandled error on <method> <path> (trace <trace id>)`
  with the exception type and stack trace. The user gets a ProblemDetails
  response (`application/problem+json`, status 500) with the same `traceId`,
  so a reported error can be found in the log.
- Startup lines, including how much fake seed data was loaded.

### What is not logged

- Request or response bodies, form fields (applicant email, reason), query
  strings, cookies and headers. The path is logged without the query string.
- Applicant names or emails: no application code writes them to a log.
  `tests/PetAdoption.Tests/Operations/ErrorLoggingTests.cs` submits a fake
  application, triggers an error with the email in the query string, and
  fails if the email or name appears in any log line.

Keep `Logging:LogLevel:Microsoft.AspNetCore` at `Warning` (as in
`appsettings.json`): at `Information` ASP.NET Core's own request logs include
the query string.

In Development the developer exception page is used instead of the
ProblemDetails handler; error details are then shown in the browser, which
is acceptable only because the test environment holds fake data.
