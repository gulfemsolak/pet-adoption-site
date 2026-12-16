# Animal records, delivery and release — epic evidence (PET-35)

Recorded: **2026-12-16**  
Owner: Person 1 – Gülfem Solak  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

This epic groups Person 1's animal domain work and the repository, CI, Docker, deployment and release cards. It does not add product code; it records that every child card already has evidence on `main` (code, tests, scripts or `docs/`).

## Scope (from Jira)

Animal records and pages, repository and CI setup, Docker packaging, test deployment and health, rollback, seed data, setup guide and the v1.0 release.

## Child cards

TDD column: the Red commit from [`tdd-evidence.md`](./tdd-evidence.md) (every SHA below is reachable from `main`) and the evidence tag name listed in its [Preserved Red commits](./tdd-evidence.md#preserved-red-commits) section. See *Open items* for the tag status.

### Repository and CI

| Key | Summary | Evidence | TDD | Board (2026-12-16) |
|-----|---------|----------|-----|--------------------|
| PET-1 | Set up GitHub repository and team access | Initial solution, CI and docs in `3c795b4`; README "Contributing (team members)" onboarding steps ([#2](https://github.com/gulfemsolak/pet-adoption-site/pull/2)) | – (setup; `SmokeTests` only proves the runner starts) | Done |
| PET-2 | Configure branch protection and pull request rules | GitHub branch-protection settings on `main`; rules written in [README → Workflow → Rules](../README.md#rules); card cycle time in [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md) | – (repository settings) | Done |
| PET-6 | Add the first CI build-and-test check | [`.github/workflows/ci.yml`](../.github/workflows/ci.yml) job `build-test` (added in `3c795b4`), CI status badge in README ([#6](https://github.com/gulfemsolak/pet-adoption-site/pull/6)) | – (pipeline) | Done |

### Animal records and UI (code + tests)

| Key | Summary | Evidence | TDD | Board (2026-12-16) |
|-----|---------|----------|-----|--------------------|
| PET-3 | Implement animal create and edit operations (`ANM-SR-01`, `ANM-SR-02`) | `AnimalService`, `AnimalServiceTests` ([#25](https://github.com/gulfemsolak/pet-adoption-site/pull/25)) | Red `60dd004` → Green `56bee53`; tag `evidence/tdd/PET-3-red` | Done |
| PET-4 | Implement animal listing and detail view (`ANM-SR-05`) | `AnimalQueryTests`, `AnimalApiTests` (Person 1 API integration test), `GET /api/animals`, `GET /api/animals/{id}` ([#50](https://github.com/gulfemsolak/pet-adoption-site/pull/50)) | Red `caba9a5` → Green `e24fe21`; tag `evidence/tdd/PET-4-red` | Done |
| PET-5 | Add animal status management (`ANM-SR-03`, `ANM-SR-04`) | `AnimalStatusTransitions`, `AnimalStatusTransitionTests` ([#26](https://github.com/gulfemsolak/pet-adoption-site/pull/26)) | Red `cd7ca40` → Green `10b5d46`; tag `evidence/tdd/PET-5-red` | Done |
| PET-60 | Create shared layout and navigation | `Pages/Shared/_Layout.cshtml`, `SharedLayoutTests` ([#49](https://github.com/gulfemsolak/pet-adoption-site/pull/49)) | Tests first in `b96180f` (not in the TDD table) | Done |
| PET-61 | Build animal list, detail and add/edit pages | `Pages/Animals/*`, `AnimalPagesTests` ([#52](https://github.com/gulfemsolak/pet-adoption-site/pull/52), [#53](https://github.com/gulfemsolak/pet-adoption-site/pull/53)) | Red `73b2994`; tag `evidence/tdd/PET-61-red` | Done |

### Delivery and release

| Key | Summary | Evidence | TDD | Board (2026-12-16) |
|-----|---------|----------|-----|--------------------|
| PET-41 | Containerize the application with Docker | [`Dockerfile`](../Dockerfile), [`compose.yaml`](../compose.yaml), CI job `docker-image`, [README → Docker reference](../README.md#docker-reference) ([#51](https://github.com/gulfemsolak/pet-adoption-site/pull/51)) | – (packaging) | Done |
| PET-7 | Deploy the first test environment and verify health (`ANM-NFR-01`) | [`operations-guide.md`](./operations-guide.md), [`deployment-log.md`](./deployment-log.md), [`scripts/deploy-test.sh`](../scripts/deploy-test.sh), [`scripts/smoke-test.sh`](../scripts/smoke-test.sh), CI job `deploy-test`, `HealthEndpointTests`, `ErrorLoggingTests`, `AnimalListPerformanceTests` ([#59](https://github.com/gulfemsolak/pet-adoption-site/pull/59)) | Red `1efa401`; tag `evidence/tdd/PET-7-red` | Done |
| PET-42 | Capture one real failing pipeline and the fix | DEF-004 in [`defect-log.md`](./defect-log.md#def-004-ci-failure), `PipelineExerciseTests` ([#57](https://github.com/gulfemsolak/pet-adoption-site/pull/57)) | – (controlled CI exercise: failed `8fdad95`, fix `edd4da8`) | Done |
| PET-62 | Add synthetic seed data and a reset procedure | `FakeDataSeeder`, `FakeDataSeederTests`, [`scripts/reset-data.sh`](../scripts/reset-data.sh), [`scripts/reset-data.ps1`](../scripts/reset-data.ps1), [README → Reset the data](../README.md#reset-the-data) ([#58](https://github.com/gulfemsolak/pet-adoption-site/pull/58)) | Red `3838654`; tag `evidence/tdd/PET-62-red` | Done |
| PET-43 | Rehearse rollback and record the result | [`rollback-rehearsal.md`](./rollback-rehearsal.md), [`scripts/rollback-test.sh`](../scripts/rollback-test.sh) ([#60](https://github.com/gulfemsolak/pet-adoption-site/pull/60)) | – (operations rehearsal) | Done |
| PET-63 | Write the setup guide | [README → Setup guide](../README.md#setup-guide), [`setup-guide-trials.md`](./setup-guide-trials.md#trial-1--dry-run) ([#61](https://github.com/gulfemsolak/pet-adoption-site/pull/61), [#62](https://github.com/gulfemsolak/pet-adoption-site/pull/62)) | – (documentation) | Done |
| PET-81 | Run an independent setup attempt and write a quick-start user guide | Trial 2 in [`setup-guide-trials.md`](./setup-guide-trials.md), [`quick-start-user-guide.md`](./quick-start-user-guide.md) ([#66](https://github.com/gulfemsolak/pet-adoption-site/pull/66)); found DEF-006 / DEF-007, fixed in [#69](https://github.com/gulfemsolak/pet-adoption-site/pull/69) | – (documentation) | Done |
| PET-44 | Tag release v1.0 and verify the setup guide | [`release-notes-v1.0.md`](./release-notes-v1.0.md), Preserved Red commits section of [`tdd-evidence.md`](./tdd-evidence.md#preserved-red-commits) ([#68](https://github.com/gulfemsolak/pet-adoption-site/pull/68)) | – (release) | Done |

## Requirement coverage

| Requirement | Covered by | Verification |
|-------------|-----------|--------------|
| ANM-UR-01 | PET-3, PET-61 | Staff create and edit animals; saved values shown again (`AnimalServiceTests`, `AnimalPagesTests`) |
| ANM-UR-02 | PET-4, PET-61 | Applicants browse Available animals and open details (`AnimalApiTests`, `AnimalPagesTests`) |
| ANM-SR-01 | PET-3 | Name/species required, age 0–30, trimming; invalid input stores nothing (`AnimalServiceTests`) |
| ANM-SR-02 | PET-3 | Edit keeps Id; invalid edit leaves record unchanged; unknown Id → not found (`AnimalServiceTests`) |
| ANM-SR-03 | PET-5 | Initial `Available`, allowed staff transitions only, status kept on edit (`AnimalStatusTransitionTests`) |
| ANM-SR-04 | PET-5 | `Adopted` only through placement finalization; terminal (`AnimalStatusTransitionTests`) |
| ANM-SR-05 | PET-4 | Only Available animals listed, empty list, 404 for unknown Id (`AnimalQueryTests`, `AnimalApiTests`) |
| ANM-NFR-01 | PET-7 | **Verified** – 100/100 animal-list requests within 2 s (local p95 0.31 ms; CI run [49130000759](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49130000759) p95 2.29 ms), `AnimalListPerformanceTests`; recorded in [`SRS.md`](./SRS.md) |

## Open items (not blocking the child cards)

| Item | Status | Owner / card |
|------|--------|--------------|
| `v1.0` git tag and GitHub release | Not created yet – waiting for Gülfem's OK after the independent check below ([`release-notes-v1.0.md`](./release-notes-v1.0.md)) | Gülfem Solak / PET-44 |
| Independent check of README steps 1–5 by another team member | Unsigned in [`setup-guide-trials.md`](./setup-guide-trials.md#independent-check) | Ayşe, Helin, Ayşegül or Said |
| `evidence/tdd/<card>-red` tags named in [`tdd-evidence.md`](./tdd-evidence.md#preserved-red-commits) | Not pushed yet (only the `evidence/tdd/PET-79-…` tags exist on GitHub on 2026-12-16). The Red SHAs above are on `main`, so nothing is lost; push the tags with or before `v1.0`. | Gülfem Solak / PET-44 |

## Epic completion rule

PET-35 may move to **Done** when:

1. This index file is on `main`, and  
2. Every child row above remains **Done** with evidence on `main` (true as of 2026-12-16).

Open items are tracked on their own cards; children already Done are not reopened.

## Related working agreements

- [`SRS.md`](./SRS.md)
- [`tdd-evidence.md`](./tdd-evidence.md)
- [`operations-guide.md`](./operations-guide.md)
- [`defect-log.md`](./defect-log.md)
- [`board-policies.md`](./board-policies.md)

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-16 | Epic evidence index for PET-35 animal, delivery and release children. | Gülfem Solak |
