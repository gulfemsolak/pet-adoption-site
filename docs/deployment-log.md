# Deployment log

Every deployment to a test environment gets one row (PET-7 / OPS-02). The
image tag is the commit SHA the image was built from, and `/health` reports
the same value as `version`, so each row is tied to a commit.

How to add a row: run `scripts/deploy-test.sh` (see
[operations guide](operations-guide.md#deploy-to-the-test-environment)) and copy
the tag, the health result and the last line (`DEPLOYED <tag> OK` or
`DEPLOY FAILED: ...`).

> **CI rows on pull requests:** for `pull_request` runs GitHub sets
> `github.sha` to a temporary merge commit (the PR head merged into `main`), so
> the image tag differs from the PR head commit. Both are listed. On pushes to
> `main`, `github.sha` is the `main` commit itself.

| Date (UTC) | Commit SHA | Image tag | Environment | Health | Smoke test | Deployed by | Run link |
|---|---|---|---|---|---|---|---|
| 2026-12-13 15:45 | `f9622a5` (PET-7 branch) | `pet-adoption-api:f9622a5c4f95…` | Local Docker (macOS, Docker 29.8.1), port 8081 | 200 `ok`, version = tag | Pass | Gülfem Solak | Local – output below |
| 2026-12-13 15:47 | `cb726f8` = PR #59 head `0f0ce3b` merged into `main` | `pet-adoption-api:cb726f867c09…` | CI runner (`deploy-test` job, ubuntu-latest) | 200 `ok`, version = tag | Pass | GitHub Actions (PR #59, Gülfem Solak) | [run 49129781584](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49129781584) |
| 2026-12-13 15:49 | `c7b6638` = PR #59 head `b0d4265` merged into `main` | `pet-adoption-api:c7b6638cefc4…` | CI runner (`deploy-test` job, ubuntu-latest) | 200 `ok`, version = tag | Pass | GitHub Actions (PR #59, Gülfem Solak) | [run 49130000759](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49130000759) |
| 2026-12-13 15:50 | `b0d4265` (PET-7 branch) | `pet-adoption-api:b0d4265b7418…` | Local Docker (macOS, Docker 29.8.1), port 8081 | 200 `ok`, version = tag | Pass | Gülfem Solak | Local – output below |
| 2026-12-13 15:54 | `abc91e7` (PET-7 head, rollback rehearsal good version A) | `pet-adoption-api:abc91e771842…` | Local Docker (macOS, Docker 29.8.1), port 8081 | 200 `ok`, version = tag | Pass | Gülfem Solak (PET-43) | [rollback-rehearsal.md](rollback-rehearsal.md) |
| 2026-12-13 15:55 | `e1fdfb3` (local throwaway branch, never pushed) | `pet-adoption-api:broken-exercise` | Local Docker (macOS, Docker 29.8.1), port 8081 | **503** `broken` – health gate failed after 60 s | Not run | Gülfem Solak (PET-43) | **Failed (expected)** – [rollback-rehearsal.md](rollback-rehearsal.md) |
| 2026-12-13 15:55 | `abc91e7` (rollback to A) | `pet-adoption-api:abc91e771842…` | Local Docker (macOS, Docker 29.8.1), port 8081 | 200 `ok`, version = tag | Pass | Gülfem Solak (PET-43, `rollback-test.sh`) | **Rollback OK** in 3 s – [rollback-rehearsal.md](rollback-rehearsal.md) |
| 2026-12-17 10:25 | `7ab476a` = `v1.0` (merge of PR #80 on `main`) | `pet-adoption-api:7ab476a573aa…` | CI runner (`deploy-test` job, ubuntu-latest) | 200 `ok`, version = tag | Pass | GitHub Actions (PR #80 merge, Gülfem Solak) | [run 50030852991](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/50030852991) |

## Raw output

Local, `scripts/deploy-test.sh` on commit `b0d4265` (image built by the script):

```text
== Deploy pet-adoption-api:b0d4265b741872a9a49c08efac1cdbe9328260b4 to pet-adoption-test (http://localhost:8081) at 2026-12-13T15:50:21Z
== Building pet-adoption-api:b0d4265b741872a9a49c08efac1cdbe9328260b4
== Replacing container pet-adoption-test
== Waiting up to 60 s for http://localhost:8081/health
Health: {"status":"ok","version":"b0d4265b741872a9a49c08efac1cdbe9328260b4"}
== Smoke test
ok   /health 200 version=b0d4265b741872a9a49c08efac1cdbe9328260b4
ok   /api/animals 200 (3 available animals)
ok   /Animals 200 with shared layout header
SMOKE TEST PASSED for http://localhost:8081
Duration: 5 s
DEPLOYED b0d4265b741872a9a49c08efac1cdbe9328260b4 OK
```

CI, `deploy-test` job of run 49129781584 (image loaded from the `docker-image` job, not rebuilt):

```text
== Deploy pet-adoption-api:cb726f867c0959f88523e3120a36e36d2fc77daf to pet-adoption-test (http://localhost:8081) at 2026-12-13T15:47:43Z
== Replacing container pet-adoption-test
== Waiting up to 60 s for http://localhost:8081/health
Health: {"status":"ok","version":"cb726f867c0959f88523e3120a36e36d2fc77daf"}
== Smoke test
ok   /health 200 version=cb726f867c0959f88523e3120a36e36d2fc77daf
ok   /api/animals 200 (3 available animals)
ok   /Animals 200 with shared layout header
SMOKE TEST PASSED for http://localhost:8081
Duration: 3 s
DEPLOYED cb726f867c0959f88523e3120a36e36d2fc77daf OK
```

CI, `deploy-test` job of run 50030852991 (push to `main`, commit `7ab476a` = `v1.0`; image loaded from the `docker-image` job, not rebuilt):

```text
== Deploy pet-adoption-api:7ab476a573aaee6f6aef93751beeb6fa1d56728f to pet-adoption-test (http://localhost:8081) at 2026-12-17T10:25:33Z
== Replacing container pet-adoption-test
== Waiting up to 60 s for http://localhost:8081/health
Health: {"status":"ok","version":"7ab476a573aaee6f6aef93751beeb6fa1d56728f"}
== Smoke test
ok   /health 200 version=7ab476a573aaee6f6aef93751beeb6fa1d56728f
ok   /api/animals 200 (3 available animals)
ok   /Animals 200 with shared layout header
SMOKE TEST PASSED for http://localhost:8081
Duration: 4 s
DEPLOYED 7ab476a573aaee6f6aef93751beeb6fa1d56728f OK
```
