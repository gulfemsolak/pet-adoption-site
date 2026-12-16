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

Followed **only the README** on a machine that had never run the project:
a clean Linux system with nothing installed, a fresh clone of `main` and an
empty Docker image cache. Every command was copied from the README; every
value below comes from the commands run during the trial.

| Item | Value |
|---|---|
| Date | 2026-12-15 (15:35–16:08 UTC) |
| Who | Gülfem Solak (took over PET-81 from Said Karahasanoğlu on 15 Dec; author of the guide, so not fully independent). Run with Claude Code; browser checks by Gülfem. |
| OS (and version) | Ubuntu 24.04.5 LTS (aarch64), a fresh `ubuntu:24.04` container on macOS 26.7.3 / Apple M2, privileged so it could run its own Docker Engine |
| Tools and versions | Git 2.43.0, curl 8.5.0 (both `apt install`), .NET SDK **10.0.405** from Microsoft's `dotnet-install.sh` (Ubuntu's `dotnet-sdk-10.0` package, 10.0.116, was rejected – problem 2), Docker Engine 29.1.3 with Compose 2.40.3 (Ubuntu `docker.io` + `docker-compose-v2`; `docker-buildx` 0.30.1 added after problem 3) |
| Starting point | Fresh `git clone` of `main` at `3ebce9a` into an empty folder (`/trial`). Docker: the trial's own Engine with an **empty image cache** (both .NET base images were downloaded, no `CACHED` build steps). |
| Time taken | 33 minutes from the first install to the last rollback, including the browser checks. Option A listening after 10 s (first build); first Docker Compose build and start 33 s (cold cache); `dotnet test` 11 s; first `deploy-test.sh` 29 s (image built); rollback 1 s. |
| Result | **Completed** all steps 1–7 (Option A, Option B, verify, tests, local and Docker reset, deploy, rollback) after the 8 fixes below |

Limits of this trial: the author of the guide ran it; the container has no
desktop, systemd or `sudo` (it runs as root), so `dockerd` was started by
hand and the browser checks were done on the Mac through forwarded ports
(`25195` → 5195, `28080` → 8080, `28081` → 8081); `Ctrl+C` was replaced by
stopping the process; "Docker not running" was produced by pointing
`DOCKER_HOST` at a missing socket. Windows is still untested – see
"Independent check" below.

### Steps followed

| Guide step | Command(s) | Result |
|---|---|---|
| 1. Prerequisites | `apt install git curl`; `apt install dotnet-sdk-10.0`; `apt install docker.io docker-compose-v2`; `git --version`, `curl --version`, `docker version`, `docker compose version` | Git, curl and Docker OK. **Problem 1:** the Linux note did not say to install Git and curl. |
| 2. Get the code | `git clone …`, `cd pet-adoption-site`, `dotnet --version` | Clone OK. **Problem 2:** `A compatible .NET SDK was not found. Requested SDK version: 10.0.404` with Ubuntu's SDK 10.0.116 (exit 155). After `dotnet-install.sh --channel 10.0`: `10.0.405`. |
| 3. Configuration | – | Nothing needed; used `ApplicationReview__AccessCode=demo-only-code` from the example |
| 4A. `dotnet run` | `ApplicationReview__AccessCode=demo-only-code dotnet run --project src/PetAdoption.Api` | `Now listening on: http://localhost:5195` after 10 s, `Fake seed data loaded: 4 animals and 3 applications added.` **Problem 7:** unexplained warning `No XML encryptor configured`. |
| 5. Verify (A) | `curl http://localhost:5195/health`, `scripts/smoke-test.sh http://localhost:5195`, browser | `{"status":"ok","version":"dev"}`, `SMOKE TEST PASSED`; `/` → `/Animals`; menu and the four animals with badges exactly as the guide says; `/api/animals` lists 3 |
| 4. Staff sign-in (A) | **Staff Review** → `demo-only-code` | Redirect to `/Applications/StaffSignIn?ReturnUrl=…`, then **Application review** with 3 references (a1, a3 Submitted, a2 Under Review) and **Sign out**; **Add animal** / **Edit animal** appear |
| 6. Tests | `dotnet test`; `dotnet test --filter Category=NFR --logger "console;verbosity=detailed"` | 135/135 passed; `ANM-NFR-01: 100/100 OK within 2 s; median 0.18 ms, p95 0.36 ms, max 3.20 ms`. **Problem 7:** unexplained `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found` line. |
| 6. Reset (local) | stop app, `scripts/reset-data.sh --local`, `dotnet run` again | `Deleted …applications.db`, restart logs `4 animals and 3 applications added`. (A first try with the app still running gave `Failed to bind to address http://127.0.0.1:5195: address already in use` – the same text as the Troubleshooting row.) |
| 4B. Docker Compose | `STAFF_ACCESS_CODE=demo-only-code docker compose up --build -d` | Built and started in 33 s from an empty cache, `(healthy)`, `/health` ok, smoke test passed; same pages and staff sign-in on port 8080. **Problem 3:** warning `Docker Compose is configured to build using Bake, but buildx isn't installed`. |
| 6. Reset (Docker) | `STAFF_ACCESS_CODE=demo-only-code scripts/reset-data.sh` | 3 s: `Available animals listed by /api/animals: 3`, `4 animals and 3 applications added`, `Reset complete.`; browser shows the 3 seed references again |
| Applicant check (B) | Browser on port 8080: **Apply** empty, then fake data (`test.applicant.ada@example.com`) | Empty form: `Check the highlighted fields…`, `Select an animal.`, `Enter your email address.`, `Enter a reason for adopting.` Valid form: reference `dc1303e1-…`, status Submitted, **Withdraw application**; staff **Application review** then lists 4 references (the new one plus the 3 seed ones). |
| 6. Deploy | `scripts/rollback-test.sh` (before any deploy), then `STAFF_ACCESS_CODE=demo-only-code scripts/deploy-test.sh` | Rollback first stops with `.deploy/last-good-tag is missing` (exit 2), as documented. Deploy: `DEPLOYED 3ebce9a… OK` in 29 s. **Problem 3:** `The legacy builder is deprecated`. |
| 6. Roll back | `scripts/rollback-test.sh`; `scripts/rollback-test.sh deadbeef` | `ROLLED BACK to 3ebce9a… OK`, rollback time 1 s; unknown tag → `ROLLBACK FAILED: image … does not exist locally` (exit 1). **Problems 4 and 8:** afterwards staff sign-in on port 8081 showed `Staff access has not been configured.`, a message the Troubleshooting table did not quote |
| 7. Troubleshooting | port in use, wrong SDK, Docker not running | Port and SDK messages matched. **Problem 5:** `lsof` not installed. **Problem 6:** Linux Docker message and fix were not covered. |
| Re-check after fixes | `apt install docker-buildx`; `STAFF_ACCESS_CODE=demo-only-code scripts/deploy-test.sh` and `… scripts/rollback-test.sh` | No buildx/legacy-builder warnings; staff sign-in on 8081 works and lists the 3 references |

### Problems found

| # | Guide step | What happened | Fixed in (commit) |
|---|---|---|---|
| 1 | 1. Prerequisites | The Linux note did not say to install Git and curl (the macOS note does). | `01454e9` |
| 2 | 1 / 2 / 7 | Ubuntu's `dotnet-sdk-10.0` package is SDK 10.0.116 (10.0.1xx band); `global.json` (10.0.404, `latestFeature`) rejects it. "Microsoft's packages" and the Troubleshooting fix "10.0.404 or later 10.0.x" did not help. Microsoft's `dotnet-install.sh` gives 10.0.405. | `1cfde57` |
| 3 | 1 / 4B / 6 | Ubuntu's Docker packages have no buildx, so every build warns (`…using Bake, but buildx isn't installed`, `The legacy builder is deprecated`). Builds still work; installing `docker-buildx` removes the warnings. | `f42dc9a` |
| 4 | 6. Deploy / roll back | The test environment (port 8081) has no staff sign-in unless `STAFF_ACCESS_CODE` is passed to **every** `deploy-test.sh` and `rollback-test.sh` (rollback redeploys a new container). The guide never mentioned the code for these scripts. | `2493acc` |
| 5 | 7. Port in use | `lsof -i :5195` is not installed on a fresh Ubuntu; `ss -ltnp` is. | `9531ed2` |
| 6 | 7. Docker not running | On Linux Docker Engine still prints `Cannot connect to the Docker daemon at unix:///…. Is the docker daemon running?` (the guide called this "older versions"), and the fix only said "Start Docker Desktop" (Linux: `sudo systemctl start docker`). `reset-data.sh` also says "Start Docker Desktop" – left as is, explained in the table. | `9282ef9` |
| 7 | 4A / 6 | Two warnings the guide did not explain: `No XML encryptor configured …` (`dotnet run` on Linux) and `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found …` (`dotnet test`, SDK 10.0.405). Both harmless. | `cf4bc10` |
| 8 | 7. Staff sign-in "unavailable" | The Troubleshooting row did not quote the real messages: with no code the page shows only `Staff access has not been configured.`; a wrong code gives `Staff sign-in is unavailable or the access code is incorrect.` | `0ce0a9b` |
| – | Not checked | Windows (PowerShell, Git Bash, `reset-data.ps1`) – no Windows machine in this trial. | Independent check below |

### Observations about the app (not setup problems)

Found while checking the pages for the
[quick-start user guide](quick-start-user-guide.md). They belong to other
cards and owners, so they are listed there as known limitations, not fixed here.

| Observation | Area |
|---|---|
| **Apply** lists its own demo animals (`Miso (cat)`, `Poppy (dog)`), not the `Test …` animals shown under **Animals**. | Applications |
| **Finalize placement** accepts the Apply form's animal ids; the animal's badge on **Animals** does not change after a confirmed placement. | Placement / Animals |
| Approve or Reject without a reason shows `A decision reason is required. (Parameter 'reason')` – the technical suffix is visible. | Decisions |
| At `3ebce9a` **Dashboard** still said "Staff dashboard is coming in PET-31". PET-79 (PR #65, merged during this trial, `dfeecc3`) added the **Staff Dashboard** and **Application History**; checked again on `dfeecc3`: the dashboard opens **without staff sign-in** and lists pending applications with applicant emails (HTTP 200 when signed out), while **Application History** correctly asks for sign-in. Logged as DEF-006, fixed in PR #69. | Dashboard (PET-79) |
| On `dfeecc3`, **Application History** stays empty after a staff **Reject** with a reason (the application did change to Rejected): the app never calls `ApplicationHistoryService.RecordDecision`. Logged as DEF-007, fixed in PR #69. | Audit (PET-79) |
| **Application review** and **Application status** look plainer than the other pages (default links, unstyled list). | Applications |
| An application's status page opens only in the browser session that submitted it (or for staff): without the receipt cookie it returns 404 (checked with `curl`). In the trial a second private window showed the page because private windows of one browser share their cookies; the guide tells applicants to close private windows on shared computers. | Applications |

## Independent check

PET-81 was taken over by the author of the guide, so another team member
must still repeat **steps 1–5 of the README only** on their own machine
(Windows preferred) and sign a row below. PET-44 (release v1.0) needs this.
**Ayşe, Helin, Ayşegül or Said: please add one row.**

| Date | Team member | OS | Completed steps 1–5 from README only? | Problems | Signed |
|---|---|---|---|---|---|
| 2026-12-16, 20:17–20:28 TRT (about 11 min) | Ayşe Yılmaz | Windows 11 Pro 26H2 (build 26300.9974) | Steps 1–5 completed with Option A. Fresh clone, .NET SDK 10.0.404, configuration, and app startup worked. `/health` returned 200 (`dev`), `/Animals` showed four animals with status badges, and `/api/animals` returned three Available animals. Smoke test passed. Staff Review listed three sample applications, and `…a2` showed Under Review. | The smoke test passed in MSYS2 UCRT64 Bash. The README specifies Git Bash. | Ayşe Yılmaz |
| | | | | | |
