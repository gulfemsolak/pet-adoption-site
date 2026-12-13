[![CI](https://github.com/gulfemsolak/pet-adoption-site/actions/workflows/ci.yml/badge.svg)](https://github.com/gulfemsolak/pet-adoption-site/actions/workflows/ci.yml)

# Online Pet Adoption Site

A web application for an animal shelter (simulated client) that connects the
shelter's animals with people looking to adopt a pet. This is a
university Software Engineering team project, built by a team of 5 using Kanban.

## Repository structure

```
.
├── PetAdoption.sln
├── Dockerfile                      # Multi-stage image for the API (PET-41)
├── compose.yaml                    # Local run: docker compose up
├── global.json                     # Pins the .NET SDK version
├── src/
│   ├── PetAdoption.Core/           # Domain model and business rules (no web dependencies)
│   └── PetAdoption.Api/            # ASP.NET Core Web API (references Core)
├── tests/
│   └── PetAdoption.Tests/          # xUnit tests (references Core)
├── docs/                           # SRS, Kanban/DoD policies, change/defect/TDD/AI logs
└── .github/
    ├── workflows/ci.yml            # Build and test, then build the Docker image (tagged with the commit SHA)
    └── pull_request_template.md
```

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download) (the version is pinned in `global.json`)
- Git

## Build, test and run locally

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/PetAdoption.Api
```

With the API running, check it is up:

```bash
curl http://localhost:5195/health
# {"status":"ok","version":"dev"}
```

## Run with Docker

Needs [Docker](https://docs.docker.com/get-docker/) with Docker Compose. The
image is a multi-stage build: the .NET SDK image publishes the app, and the
smaller ASP.NET Core runtime image runs it as the non-root `app` user on port 8080.

### With Docker Compose (recommended)

```bash
docker compose up --build -d     # build the image and start the API in the background
curl http://localhost:8080/health
# {"status":"ok","version":"dev"}
docker compose logs -f api       # follow the logs (Ctrl+C to stop following)
docker compose down              # stop and remove the container (data volume is kept)
docker compose down -v           # also delete the data volume (fake applications)
```

Then open <http://localhost:8080>. `docker compose ps` shows `(healthy)` once
the container's `/health` check passes.

To try staff sign-in, pass a fake access code when you start the container:

```bash
STAFF_ACCESS_CODE=demo-only-code docker compose up --build -d
```

### With plain Docker

```bash
docker build -t pet-adoption-api .
docker volume create pet-adoption-data
docker run --rm -d --name pet-adoption-api -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  -v pet-adoption-data:/app/App_Data \
  pet-adoption-api
curl http://localhost:8080/health
docker stop pet-adoption-api
```

### Reset the data

The app loads obviously fake data at startup in the Development environment
(PET-62): four animals named `Test ...` (three Available, one On hold) and three
fake adoption applications from `Test Applicant Ada/Bora/Cem` with
`@example.com` emails. Animals have fixed ids and applications are only added
when the application store is empty, so restarting never duplicates them.

One command puts everything back to the seed data:

```bash
scripts/reset-data.sh           # Docker: down -v, rebuild, start, wait for /health, print the counts
scripts/reset-data.sh --local   # dotnet run: delete src/PetAdoption.Api/App_Data/applications.db only
```

On Windows PowerShell use `scripts\reset-data.ps1` (or `scripts\reset-data.ps1 -Local`).
After `--local`, stop and restart `dotnet run` to reseed. Expected Docker output ends with:

```text
Health: {"status":"ok"}
Available animals listed by /api/animals: 3
Fake seed data loaded: 4 animals and 3 applications added.
Reset complete.
```

A plain restart (`docker compose restart api`) logs `4 animals and 0 applications added`:
animals are in memory and come back, the stored applications are kept.

Switch seeding off with `SeedData__Enabled=false` (or the older
`Animals__SeedFakeData=false`). Seeding never runs outside Development.
`scripts/check-fake-data.sh` scans the repository for real-looking emails,
Turkish ID numbers and phone numbers; run it before adding any sample data.

### Notes

- **Development environment, for local use only.** `compose.yaml` sets
  `ASPNETCORE_ENVIRONMENT=Development`. Outside Development the staff cookie is
  marked `Secure` (HTTPS only), and the container serves plain HTTP on 8080, so
  staff sign-in would not work over `http://localhost:8080`. Development also
  loads the fake seed data (see "Reset the data"). The security settings in code are unchanged.
  A real deployment must put HTTPS in front of the container and use the
  Production environment.
- **Data.** Submitted applications are stored in SQLite at
  `/app/App_Data/applications.db` on the named volume `app-data`, so they
  survive `docker compose down`. Animals and placements are still in memory and
  reset when the container restarts.
- **Health check.** The runtime image has no `curl` or `wget`, and none are
  installed. The compose `healthcheck` uses bash's built-in `/dev/tcp` to call
  `/health`. From the host, use `curl http://localhost:8080/health`.
- **CI.** After the `build-test` job passes, the `docker-image` job builds
  `pet-adoption-api:<commit SHA>` (with `APP_VERSION=<commit SHA>`), and the
  `deploy-test` job deploys that image on the runner and smoke tests it. The
  image is not pushed to a registry.

### Deploy to the test environment

```bash
scripts/deploy-test.sh      # build/run pet-adoption-api:<HEAD sha> on http://localhost:8081, check /health and smoke test
```

The last line is `DEPLOYED <sha> OK`. See [`docs/operations-guide.md`](docs/operations-guide.md)
for verifying a deployment, logs and what is (not) logged, and record each
deployment in [`docs/deployment-log.md`](docs/deployment-log.md).

## Getting started for team members

1. Install the .NET SDK version listed in `global.json` (currently 10.0.404; any
   later 10.0.x feature band also works). Check with `dotnet --version`.
2. Clone the repository:
   ```bash
   git clone https://github.com/gulfemsolak/pet-adoption-site.git
   cd pet-adoption-site
   ```
3. Build and test, both must pass:
   ```bash
   dotnet build
   dotnet test
   ```
4. Create a branch for your card from an up-to-date `main`:
   ```bash
   git switch main && git pull
   git switch -c PET-<card>-short-description
   ```
5. Commit using `PET-<card>: message`, push your branch and open a pull request.
   Fill in every field of the PR template.
6. Ask the next person in the team's review order to review and approve the PR.
   It can be merged once it has one approval and the `build-test` check is green.

## Workflow

### Branch naming

```
PET-<card>-short-description
```

Example: `PET-12-add-pet-listing`

### Commit message format

```
PET-<card>: message
```

Example: `PET-12: add pet listing endpoint`

### Rules

- **No direct pushes to `main`.**
- Every change goes through a pull request.
- A pull request needs **one approving review** and a **green CI run** (`build-test`) before it can be merged.
- Domain logic is developed with TDD (Red-Green-Refactor); record evidence in `docs/tdd-evidence.md`.
- Board policies and Definition of Done: `docs/board-policies.md`.
- Do **not** add Cursor (or any AI agent) as a git co-author, PR contributor, or reviewer. See `docs/git-commit-attribution.md`.
