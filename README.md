[![CI](https://github.com/gulfemsolak/pet-adoption-site/actions/workflows/ci.yml/badge.svg)](https://github.com/gulfemsolak/pet-adoption-site/actions/workflows/ci.yml)

# Online Pet Adoption Site

A web application for an animal shelter (simulated client) that connects the
shelter's animals with people looking to adopt a pet. This is a
university Software Engineering team project, built by a team of 5 using Kanban.

## Using the site

How applicants browse animals, apply and check their status, and how staff
sign in, manage animals, review applications and finalize placements:
[**Quick-start user guide**](docs/quick-start-user-guide.md). To install and
start the app, see the [Setup guide](#setup-guide) below.

**Release v1.1:** [release notes](docs/release-notes-v1.1.md) (pre-placement review, documentation updates, known issues).

**Release v1.0:** [release notes](docs/release-notes-v1.0.md) (tested commit, CI run, NFR and rollback results, setup trials, known issues).

## Repository structure

```
.
├── PetAdoption.sln
├── Dockerfile                      # Multi-stage image for the API (PET-41)
├── compose.yaml                    # Local run: docker compose up
├── global.json                     # Pins the .NET SDK version
├── scripts/                        # reset-data, deploy-test, smoke-test, rollback-test, check-fake-data
├── src/
│   ├── PetAdoption.Core/           # Domain model and business rules (no web dependencies)
│   └── PetAdoption.Api/            # ASP.NET Core Web API (references Core)
├── tests/
│   └── PetAdoption.Tests/          # xUnit tests (references Core)
├── docs/                           # SRS, Kanban/DoD policies, change/defect/TDD/AI logs
└── .github/
    ├── workflows/ci.yml            # build-test → docker-image (tagged with the commit SHA) → deploy-test
    └── pull_request_template.md
```

## Setup guide

This guide is for someone who has **never run the project**. Follow it from
top to bottom; every command is run from the repository root unless it says
otherwise. All data in the app is fake – never enter real names, emails or
phone numbers.

### 1. Prerequisites

| Tool | Version | Needed for | Check with |
|---|---|---|---|
| Git | any recent (2.30+) | getting the code | `git --version` |
| .NET SDK | **10.0.404** or a later 10.0 SDK (10.0.4xx, 10.0.5xx …; not 10.0.1xx) – pinned in `global.json` | building, testing, `dotnet run` | `dotnet --version` (run it inside the repository folder) |
| Docker Desktop (or Docker Engine + Compose v2) | Docker 24+ | optional: option B, reset in Docker, test deployment, rollback | `docker version` and `docker compose version` |
| curl | any | checking `/health`; used by the scripts | `curl --version` |

Install links: [Git](https://git-scm.com/downloads),
[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0),
[Docker Desktop](https://docs.docker.com/get-docker/).

- **Windows:** use PowerShell for `dotnet` and `docker` commands. The `.sh`
  scripts need **Git Bash** (installed with Git for Windows); the reset script
  also has a PowerShell version, `scripts\reset-data.ps1`. Docker Desktop needs
  WSL 2. `curl` is built in on Windows 10+ (in PowerShell type `curl.exe`,
  because `curl` alone is an alias for `Invoke-WebRequest`).
- **macOS:** Git and curl come with the Xcode command line tools
  (`xcode-select --install`). Start Docker Desktop before any `docker` command.
- **Linux:** install Git and curl with your package manager (Ubuntu/Debian:
  `sudo apt install git curl`). Install Docker Engine with the Compose and
  buildx plugins (Ubuntu: `sudo apt install docker.io docker-compose-v2 docker-buildx`,
  then `sudo systemctl start docker`); add your user to the `docker` group or
  use `sudo`. Without `docker-buildx` every build warns `Docker Compose is
  configured to build using Bake, but buildx isn't installed` or `The legacy
  builder is deprecated`; the build still works.
  **.NET on Linux:** do not use the distribution's own package (Ubuntu's
  `dotnet-sdk-10.0` is a 10.0.1xx SDK, for example 10.0.116, and `global.json`
  rejects it). Use Microsoft's install script instead, which installs the
  latest 10.0 SDK into `~/.dotnet`:

  ```bash
  curl -sSL -o dotnet-install.sh https://dot.net/v1/dotnet-install.sh
  bash dotnet-install.sh --channel 10.0
  export DOTNET_ROOT="$HOME/.dotnet"
  export PATH="$HOME/.dotnet:$PATH"   # add both export lines to ~/.bashrc
  ```

If `dotnet --version` prints an older SDK (for example 8.0.x or 9.0.x) or
`A compatible .NET SDK was not found`, install the .NET 10 SDK; see
[Troubleshooting](#7-troubleshooting).

### 2. Get the code

```bash
git clone https://github.com/gulfemsolak/pet-adoption-site.git
cd pet-adoption-site
dotnet --version          # must print 10.0.404 or a later 10.0 version
```

### 3. Configuration

Nothing has to be configured to start the app. The settings below are only
needed for the parts named in the table. Set them as environment variables
(the double underscore `__` stands for `:` in the setting name). There are no
real secrets in this project: every code below is made up by you.

| Setting (environment variable) | Default | What it does |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Development` for `dotnet run` (from `launchSettings.json`) and in `compose.yaml`; `Production` otherwise | Development loads the fake seed data and lets the staff sign-in cookie work over plain HTTP. |
| `ApplicationReview__AccessCode` | empty → staff sign-in is switched off | Fake access code for **Staff Review** sign-in, e.g. `demo-only-code`. |
| `STAFF_ACCESS_CODE` | empty | Same code for Docker: `compose.yaml` and `scripts/deploy-test.sh` pass it on as `ApplicationReview__AccessCode`. |
| `ApplicationStorage__Path` | `App_Data/applications.db` (inside `src/PetAdoption.Api/`, or `/app/App_Data` in Docker) | Where the SQLite file with adoption applications is stored. |
| `SeedData__Enabled` / `Animals__SeedFakeData` | `true` | Set either to `false` to start with no fake data. Seeding only ever runs in Development. |
| `APP_VERSION` | `dev` | Version shown by `/health`. Docker images built by CI and `scripts/deploy-test.sh` set it to the commit SHA. |

Examples:

```bash
# macOS / Linux / Git Bash
ApplicationReview__AccessCode=demo-only-code dotnet run --project src/PetAdoption.Api
```

```powershell
# Windows PowerShell
$env:ApplicationReview__AccessCode = "demo-only-code"
dotnet run --project src/PetAdoption.Api
```

### 4. Start the app

**Option A – `dotnet run` (no Docker needed)**

```bash
dotnet run --project src/PetAdoption.Api
```

Wait for `Now listening on: http://localhost:5195`, then open
<http://localhost:5195>. Stop with `Ctrl+C`.

**Option B – Docker Compose**

```bash
docker compose up --build -d
```

The first build downloads the .NET images and takes a few minutes. Open
<http://localhost:8080>. Stop with `docker compose down`. For staff sign-in
start it with a fake code: `STAFF_ACCESS_CODE=demo-only-code docker compose up --build -d`
(PowerShell: `$env:STAFF_ACCESS_CODE="demo-only-code"; docker compose up --build -d`).

**Sign in as staff:** open **Staff Review** in the menu (or `/Applications/StaffSignIn`)
and enter the fake code you set in `ApplicationReview__AccessCode` /
`STAFF_ACCESS_CODE`. Without a code the page says staff sign-in is unavailable.

### 5. Verify that it works

```bash
curl http://localhost:5195/health      # option A
curl http://localhost:8080/health      # option B
# {"status":"ok","version":"dev"}
```

Run the smoke test against the running app (Git Bash on Windows):

```bash
scripts/smoke-test.sh http://localhost:5195     # or http://localhost:8080 for Docker
# ... SMOKE TEST PASSED for http://localhost:5195
```

In the browser, `/` redirects to **/Animals**. You should see the
"Pet Adoption" header with the menu (Animals, Apply, Staff Review,
Placements, Dashboard) and four fake animals with a status badge:
**Test Cat Mia**, **Test Dog Zeytin** and **Test Rabbit Bulut** (Available)
and **Test Dog Karabas** (On Hold). The public API `/api/animals` returns
only the three Available ones. After staff sign-in, **Staff Review** lists
three application references (`5eed0000-0000-4000-8000-0000000000a1` to `…a3`,
the fake applications from Test Applicant Ada, Bora and Cem); click one to
see its status.

### 6. Everyday tasks

**Run the tests** (all must pass before you open a pull request):

```bash
dotnet test
dotnet test --filter Category=NFR --logger "console;verbosity=detailed"   # only the ANM-NFR-01 timing test, with its numbers
```

`dotnet test` may create `src/PetAdoption.Api/App_Data/applications.db` with
the fake seed data; that is expected (the folder is git-ignored).

**Reset the data** to the fake seed data (details in [Reset the data](#reset-the-data)):

- Docker (option B): `scripts/reset-data.sh` deletes the volume, rebuilds,
  starts and checks `/health`. It starts Compose again, so to keep staff
  sign-in pass the code again: `STAFF_ACCESS_CODE=demo-only-code scripts/reset-data.sh`.
- `dotnet run` (option A): stop the app first (`Ctrl+C`), run
  `scripts/reset-data.sh --local` (deletes only `App_Data/applications.db`),
  then start `dotnet run` again.

Windows PowerShell: `scripts\reset-data.ps1` or `scripts\reset-data.ps1 -Local`
(set `$env:STAFF_ACCESS_CODE` first to keep staff sign-in).

**Deploy to the test environment and roll back** (Docker, Git Bash on Windows):

```bash
scripts/deploy-test.sh           # build + run the checked-out commit on http://localhost:8081, ends with DEPLOYED <sha> OK
scripts/rollback-test.sh         # after a FAILED deploy: back to the last successful one, ends with ROLLED BACK to <sha> OK
scripts/rollback-test.sh <sha>   # back to a specific earlier image (it must still exist: docker image ls pet-adoption-api)
```

`rollback-test.sh` without a tag needs at least one successful
`deploy-test.sh` on your machine first (it remembers it in `.deploy/last-good-tag`);
otherwise it stops with `.deploy/last-good-tag is missing`.

Staff sign-in on the test environment needs the fake code on **every**
deploy and rollback, because each one starts a new container
(`rollback-test.sh` redeploys with `deploy-test.sh`). Without it the sign-in
page says `Staff access has not been configured.`:

```bash
STAFF_ACCESS_CODE=demo-only-code scripts/deploy-test.sh
STAFF_ACCESS_CODE=demo-only-code scripts/rollback-test.sh
```

Read [`docs/operations-guide.md`](docs/operations-guide.md) before using them
(what they check, logs, data compatibility, backups), and record every
deployment in [`docs/deployment-log.md`](docs/deployment-log.md).

**Check for real personal data** before committing sample data: `scripts/check-fake-data.sh`.

### 7. Troubleshooting

| Problem | What you see | Fix |
|---|---|---|
| Port already in use | `Failed to bind to address http://127.0.0.1:5195: address already in use`, or Docker `Bind for 0.0.0.0:8080 failed: port is already allocated` | Stop the other program (`lsof -i :5195` on macOS, `ss -ltnp \| grep 5195` on Linux – `lsof` is often not installed there, `netstat -ano \| findstr :5195` on Windows). Or use another port: `dotnet run --project src/PetAdoption.Api --urls http://localhost:5200`; for Docker change the left side of `"8080:8080"` in `compose.yaml` locally, or `DEPLOY_PORT=8082 scripts/deploy-test.sh`. |
| Wrong .NET SDK | `A compatible .NET SDK was not found` / `Requested SDK version: 10.0.404` | Install a .NET 10 SDK of version 10.0.404 or later (10.0.4xx, 10.0.5xx …; a 10.0.1xx SDK such as 10.0.116 is too old), open a new terminal, run `dotnet --version` inside the repository. On Linux, distribution packages give 10.0.1xx: use Microsoft's install script (see [Prerequisites](#1-prerequisites)) and check that `which dotnet` points to `~/.dotnet/dotnet`. |
| Docker not running | Docker Desktop: `failed to connect to the docker API … check if the path is correct and if the daemon is running` (older versions: `error during connect`). Docker Engine on Linux: `Cannot connect to the Docker daemon at unix:///var/run/docker.sock. Is the docker daemon running?`. `scripts/reset-data.sh` prints `Docker is not running. Start Docker Desktop, …` on every OS. | Docker Desktop (Windows/macOS): start it and wait until it says it is running. Linux: `sudo systemctl start docker`. Check with `docker info`. Or use option A. |
| Staff sign-in does not stick over HTTP | You enter the right code but are sent back to sign-in | The staff cookie is HTTPS-only outside Development. Run with `ASPNETCORE_ENVIRONMENT=Development` (default for `dotnet run` and Docker Compose here) or use HTTPS. |
| Staff sign-in "unavailable" | The sign-in page shows only `Staff access has not been configured.` (no code box), or after **Sign in** `Staff sign-in is unavailable or the access code is incorrect.` | First message: no access code is set. Set `ApplicationReview__AccessCode` (or `STAFF_ACCESS_CODE` for Docker Compose, `deploy-test.sh` and `rollback-test.sh`) and restart / redeploy. Second message: the code you typed does not match. |
| SQLite file locked | `SQLite Error 5: 'database is locked'`, or `--local` reset cannot delete the file | Another app instance uses `App_Data/applications.db`. Stop every `dotnet run` / test run (`Ctrl+C`), then try again. On Windows also close any DB viewer that has the file open. |
| `scripts/...sh: Permission denied` or `bad interpreter` | Script does not start | Run it with bash: `bash scripts/reset-data.sh`. On Windows use Git Bash (not PowerShell/cmd), or the `.ps1` reset script. |
| HTTPS redirect warning in the log | `Failed to determine the https port for redirect.` | Harmless when running over plain HTTP locally. |
| Other warnings at start-up or during tests | `No XML encryptor configured. Key {…} may be persisted to storage in unencrypted form.` (`dotnet run` on Linux), or `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found …` (`dotnet test` with SDK 10.0.405 or later) | Harmless for local use: the data-protection key only protects the fake staff and receipt cookies, and the test line is only a hint. All tests still run. |

## Docker reference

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

## Contributing (team members)

1. Create a branch for your card from an up-to-date `main`:
   ```bash
   git switch main && git pull
   git switch -c PET-<card>-short-description
   ```
2. Commit using `PET-<card>: message`, push your branch and open a pull request.
   Fill in every field of the PR template.
3. Ask the next person in the team's review order to review and approve the PR.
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

## Delivery & Evidence Index

- [Final Test & Delivery Evidence Index (PET-34 / TST-04)](docs/EVIDENCE-INDEX.md)
