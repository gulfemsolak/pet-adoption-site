# Operations guide

How to deploy the app to the test environment, check that it works, and
find its logs (PET-7 / OPS-02). Rollback is added by PET-43 and the
first-time setup by PET-63.

## Test environment

| Item | Value |
|---|---|
| Host | Local Docker host (your machine), or the CI runner in the `deploy-test` job |
| Image | `pet-adoption-api:<tag>`, where `<tag>` is the full commit SHA |
| Container | `pet-adoption-test` |
| URL | <http://localhost:8081> (`DEPLOY_PORT` changes the port) |
| Data volume | `pet-adoption-test-data` mounted at `/app/App_Data` (SQLite adoption applications) |
| Environment | `ASPNETCORE_ENVIRONMENT=Development` – the container serves plain HTTP, and outside Development the staff cookie is HTTPS-only (same reason as `compose.yaml`, see README "Run with Docker" → Notes). Development also loads the fake seed data. |
| Staff code | Optional fake code: `STAFF_ACCESS_CODE=demo-only-code scripts/deploy-test.sh` |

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
