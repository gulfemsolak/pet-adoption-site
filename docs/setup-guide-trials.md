# Setup guide trials (PET-63 / OPS-09, PET-81 / NEW-13)

Each trial follows **only the README "Setup guide"** on a machine or folder
that has never run the project. Problems found are fixed in the guide and
listed here with the fixing commit.

## Trial 1 – dry run

| Item | Value |
|---|---|
| Date | 2026-12-13 (15:58–16:03 UTC) |
| Who | Gülfem Solak (dry run with Claude Code) |
| OS | macOS 26.7.3 (Apple M2) |
| Tools | Git 2.50.1, .NET SDK 10.0.404, Docker 29.8.1 with Compose v5.5.1, curl 8.7.1 |
| Starting point | Fresh `git clone` into an empty temporary folder, branch `PET-63-setup-guide` at `c7afe6a` (the guide is not on `main` yet) |
| Time taken | About 5 minutes (Docker image layers were already cached on this machine; a first Docker build downloads the .NET images) |
| Result | All steps worked after the fixes below |

### Steps followed

| Guide step | Command(s) | Result |
|---|---|---|
| 1. Prerequisites | `git --version`, `dotnet --version`, `docker version`, `docker compose version`, `curl --version` | OK – `dotnet --version` inside the clone prints `10.0.404` |
| 2. Get the code | `git clone …`, `cd pet-adoption-site` | OK |
| 4A. Start with `dotnet run` | `ApplicationReview__AccessCode=demo-only-code dotnet run --project src/PetAdoption.Api` | OK – listening on <http://localhost:5195> after ~5 s, log says `Fake seed data loaded: 4 animals and 3 applications added.` |
| 5. Verify | `curl …/health`, `scripts/smoke-test.sh http://localhost:5195`, open `/Animals` | Health `{"status":"ok","version":"dev"}`, smoke test passed. **Gap 1:** `/Animals` shows four animals, the guide said three. |
| 4. Staff sign-in | Sign in with `demo-only-code`, open Staff Review | Sign-in OK, 3 seeded applications listed. **Gap 2:** the page lists references, not applicant names as the guide said. |
| 6. Reset (local) | `Ctrl+C`, `scripts/reset-data.sh --local` | OK – `applications.db` deleted. **Gap 3:** guide did not say to stop the app first. |
| 6. Tests | `dotnet test` | 135 passed. Noticed the run recreates `App_Data/applications.db` – now mentioned in the guide. |
| 4B. Start with Docker Compose | `STAFF_ACCESS_CODE=demo-only-code docker compose up --build -d` | OK – healthy on <http://localhost:8080> after 8 s, smoke test passed |
| 6. Reset (Docker) | `scripts/reset-data.sh` | OK – 3 available animals, `4 animals and 3 applications added`. **Gap 4:** the restart drops the staff code unless `STAFF_ACCESS_CODE` is passed again. |
| 6. Deploy | `scripts/deploy-test.sh` | `DEPLOYED c7afe6a… OK` in 4 s (image built) |
| 6. Roll back | `scripts/rollback-test.sh` | **Gap 5:** before any deploy it stops with `.deploy/last-good-tag is missing` (exit 2); after a deploy it rolls back to the last successful one (`ROLLED BACK … OK`). The guide did not explain either. |
| 7. Troubleshooting | Port 5195 taken by another process; `global.json` set to a missing SDK; Docker unreachable | Port and SDK messages matched the table. **Gap 6:** current Docker prints `failed to connect to the docker API … daemon is running`, not the older text. |

### Problems found and fixes

| # | Problem | Fixed in |
|---|---|---|
| 1 | Expected animals on `/Animals` were wrong (four are shown, one On Hold; only `/api/animals` filters to three). | `4f81290` |
| 2 | Staff Review shows application references, not applicant names. | `4f81290` |
| 3 | Local reset: guide did not say to stop `dotnet run` before deleting the file. | `4f81290` |
| 4 | Docker reset restarts Compose without the staff code unless `STAFF_ACCESS_CODE` is given again. | `4f81290` |
| 5 | Rollback without a tag needs an earlier successful deploy; the guide did not explain what "last good" means. | `4f81290` |
| 6 | "Docker not running" message did not match current Docker. | `4f81290` |
| – | Not checked in this trial: Windows and Linux notes (no such machine available); the independent attempt below should use Windows if possible. | – |

## Trial 2 – independent attempt (PET-81 / NEW-13)

To be filled in by **Said** (PET-81). Use **only the README**: do not ask
the team and do not read other files, unless the README links to them.
Write down every place where you got stuck, even if you solved it yourself.

| Item | Value |
|---|---|
| Date | |
| Who | Said |
| OS (and version) | |
| Tools and versions (`git --version`, `dotnet --version`, `docker version`) | |
| Starting point (fresh clone of `main`? which commit?) | |
| Time taken | |
| Result (completed / blocked at step …) | |

### Problems found

| # | Guide step | What happened | Fixed in (commit) |
|---|---|---|---|
| | | | |
