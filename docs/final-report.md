# Online Pet Adoption Site — Final Project Report

Course team project · Kanban · Person 4 coordinator pack  
Assembled: **2026-12-26**  
Repository: [gulfemsolak/pet-adoption-site](https://github.com/gulfemsolak/pet-adoption-site)  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)  
Release: [`v1.0`](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.0) on `7ab476a`

This PDF is the single hand-in report. Source sections stay in `docs/` so each owner can still edit their file.

## Team

| Person | Name | Report section |
|--------|------|----------------|
| P1 | Gülfem Solak | Delivery and release |
| P2 | Ayşe Yılmaz | Final requirements |
| P3 | Helin Harman | Architecture |
| P4 | Ayşegül Yıldız | Kanban metrics (coordinator) |
| P5 | Said Karahasanoğlu | Tests and evidence index |

---

# Part A — Integrated progress (PET-76)

# Integrated Progress Report (PET-76 / NEW-10)

Coordinator: Person 4 – Ayşegül Yıldız  
Prepared: **2026-12-08**  
Target submit: **Sunday 20 Dec 2026**  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

This report collects each member’s evidence into one delivery pack. Section owners should replace “Owner check” rows with a short confirmation (or paste a 3–5 sentence contribution) before hand-in.

## Member ownership map

| Section | Primary owner | Supporting evidence in repo |
|---------|---------------|-----------------------------|
| Feasibility | P3 Helin Harman | [`SRS.md`](./SRS.md) Scope and Feasibility (PET-67) |
| Requirements / design | P2 Ayşe Yılmaz, P3 Helin | [`SRS.md`](./SRS.md), [`architecture.md`](./architecture.md), UML under `docs/uml/` |
| Working increment | All (by epic) | Animals (P1), Applications (P2), Auth/decisions (P3), Placement (P4), History/test (P5) |
| TDD / CI | P4 format + each owner’s cycles | [`tdd-evidence.md`](./tdd-evidence.md), `.github/workflows/ci.yml` |
| NFR | Requirement owners | SRS NFR rows + [`requirements-traceability-matrix.md`](./requirements-traceability-matrix.md) |
| Remaining scope | Coordinator + team | Deferred features in SRS; open Backlog cards |
| Change | P2 Ayşe Yılmaz | [`requirements-change-log.md`](./requirements-change-log.md) (CR-01, CR-02) |

## 1. Feasibility

**Evidence:** SRS § Scope and Feasibility (PET-67 / Helin).

| Dimension | Status (as of 2026-12-08) |
|-----------|---------------------------|
| Technology | Feasible — .NET 10 web/API, local/SQLite persistence, GitHub Actions CI |
| Team | Feasible — five owners, Kanban WIP limits, peer PR review |
| Data | Feasible — synthetic seed / no real PII feeds |
| Infrastructure | Feasible — local + GitHub CI; Docker image (PET-41) and test deployment with health + smoke test (PET-7, `scripts/deploy-test.sh`, CI `deploy-test` job) |
| Time | `v1.0` released 2026-12-17; PET-59 person sections are filled on `main` (2026-12-24). Remaining hand-in is the single PDF pack, not open product Backlog |

**Owner check (Helin):** confirm feasibility section still matches current MVP / deferred list before submit. ☐

## 2. Requirements and design

| Artifact | Owner | Link |
|----------|-------|------|
| SRS (course template + placement/app/auth/animal reqs) | P2 / team | [`SRS.md`](./SRS.md) |
| Stakeholders / interview | P2 | [`PET-8-stakeholders-and-requirements.md`](./PET-8-stakeholders-and-requirements.md) |
| Elicitation + independent review | P2 | [`PET-65-elicitation-and-review.md`](./PET-65-elicitation-and-review.md) |
| Architecture | P3 | [`architecture.md`](./architecture.md) |
| Sequence / state diagrams | P3 | [`uml/`](./uml/) |
| Traceability matrix | P2 | [`requirements-traceability-matrix.md`](./requirements-traceability-matrix.md) |
| Placement consistency spec | P4 | [`placement-specification.md`](./placement-specification.md) |
| Auth decision table | P3 | [`auth/application-decision-authorization.md`](./auth/application-decision-authorization.md) |

**Owner check (Ayşe / Helin):** mark SRS revision + design links still current. ☐

## 3. Working software increment

Summary of what runs on `main` as of this report date:

| Area | Delivered capability | Key cards |
|------|----------------------|-----------|
| Animals | Create/edit, status transitions | PET-3, PET-5 |
| Applications | Submit form, persist, duplicates, status workflow | PET-10…13, PET-66 (UI) |
| Auth / decisions | Roles, approve/reject with reason | PET-17, PET-18, PET-47 |
| Placement | Finalize workflow, uniqueness, concurrency, Approved eligibility, finalize UI | PET-23…26, PET-50, PET-73, PET-74 |
| History / quality | Application history audit; test strategy | PET-30, PET-29 |
| Process / board | WIP limits, DoD, Jira↔GitHub, metrics | PET-22, PET-49, PET-70, PET-71, PET-51, PET-27/28 |

**Owner check (each person):** one-line “my increment still true on main” before submit. ☐
- P1 Gülfem (2026-12-17): ✔ Animals, CI/Docker, test deploy, rollback, seed/reset, setup guide and v1.0 still true on main (`v1.0` = `7ab476a`).

## 4. TDD and CI

| Item | Evidence |
|------|----------|
| CI | GitHub Actions `build-test` on PRs / `main` ([`ci.yml`](../.github/workflows/ci.yml)); branch protection requires green check + 1 approve |
| TDD log | [`tdd-evidence.md`](./tdd-evidence.md) — attributable Red/Green rows for P1, P2, P4; P3/P5 rows still open in the coverage table |
| Attribution | Human-only authorship ([`git-commit-attribution.md`](./git-commit-attribution.md)); AI use only in [`ai-usage-log.md`](./ai-usage-log.md) |

**Owner check (Helin / Said):** add or confirm first domain TDD cycle rows if still missing. ☐

## 5. Non-functional requirements (NFR)

| ID | Intent | Verification status |
|----|--------|---------------------|
| PLC-NFR-01 | Concurrent placement uniqueness | Covered by concurrency / API tests (PET-25) |
| ANM-NFR-01 | Animal list performance | **Measured – pass** (PET-7, 2026-12-13): 100/100 `GET /api/animals` within 2 s with 100 synthetic animals; median 0.15 ms, p95 0.31 ms, max 2.25 ms locally; CI runner 100/100, p95 2.29 ms, max 12.31 ms (`AnimalListPerformanceTests`) |
| APP-NFR-01 | Submission performance | Planned — timing run pending |
| AUTH-NFR-01 | Unauthorized ops denied 100% | Unit/integration coverage in progress / planned matrix |

**Owner check:** update this table if a planned NFR timing run lands before Dec 20. ☐

## 6. Remaining scope

Synced from the board on **2026-12-17** (after `v1.0` on `7ab476a`). Plan cards that were still listed as open on 2026-12-08 are **Done** on Jira and on `main`.

| Item | Notes |
|------|-------|
| PET-76 (this report) | **Done** — coordination pack on `main` (PR [#41](https://github.com/gulfemsolak/pet-adoption-site/pull/41)); keep this Remaining-scope table current through hand-in |
| PET-77 | **Done** — [`process-improvement-2-2026-12-08.md`](./process-improvement-2-2026-12-08.md) |
| PET-78 | **Done** — [`acceptance-scenarios-pet-78.md`](./acceptance-scenarios-pet-78.md) + CI acceptance tests |
| PET-4, PET-7, PET-31, PET-32, PET-34, PET-41 | **Done** on Jira (listing UI, deploy/health, dashboard/history path, coverage, evidence index, Docker) — no longer Backlog |
| PET-59 report sections | All five person sections are on `main` ([`report-and-presentation-draft-pet-59.md`](./report-and-presentation-draft-pet-59.md)). Single PDF pack: [`final-report.pdf`](./final-report.pdf) |
| Evidence tags | Annotated `evidence/tdd/<card>-red` tags are on the remote for the Red SHAs listed in [`tdd-evidence.md`](./tdd-evidence.md) |
| SRS deferred features | Advanced reporting, self-service profile edits, multi-stage approvals beyond CR-01/02 (out of MVP) |

## 7. Change management

| Change | Summary | Evidence |
|--------|---------|----------|
| CR-01 | Pre-placement review gate (PLC-SR-04) | [`requirements-change-log.md`](./requirements-change-log.md) |
| CR-02 | Review outcome + reason | Same change log + SRS / traceability updates (PET-45) |

**Owner check (Ayşe):** confirm CR-01/CR-02 status lines match board (accepted vs implemented). ☐

## 8. Process / Kanban snapshot (coordinator)

| Metric pack | Link |
|-------------|------|
| First snapshot | [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md) (PET-51) |
| Bottleneck + improvement #1 | [`kanban-metrics-bottleneck-2026-12-08.md`](./kanban-metrics-bottleneck-2026-12-08.md) (PET-27) |
| Final metrics pack | [`kanban-final-metrics-2026-12-08.md`](./kanban-final-metrics-2026-12-08.md) (PET-28) |
| DoD / Review-queue rule | [`board-policies.md`](./board-policies.md) |

## 9. Submission checklist

- [ ] All section owner checks above ticked or annotated
- [ ] Links open from a clean `main` checkout
- [ ] Report PDF/export (if course requires) generated from this file + linked evidence
- [ ] Submitted by **20 Dec 2026**

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-08 | Initial coordinated progress report skeleton with linked evidence. | Ayşegül Yıldız |
| 2026-12-17 | Remaining-scope table: mark PET-4/7/31/32/34/41 and PET-76/77/78 Done after v1.0; note PET-59 P2/P5 stubs. | Ayşegül Yıldız |
| 2026-12-26 | Remaining-scope table: PET-59 sections filled; point to the single PDF report. | Ayşegül Yıldız |

---

# Part B — Person report sections (PET-59)

# Report sections and presentation draft – PET-59 / TEAM-06

Coordinator draft: **2026-12-08**
Owner pull: Person 4 – Ayşegül Yıldız (unassigned team card)
Target draft: **31 December**; last check **1 January**.

Each person owns their section. Teammates add their drafts below before hand-in.

## Ownership map

| Person | Report section | Presentation beat | Status |
|---|---|---|---|
| **P1 Gülfem** | **Delivery and release** | Deploy, CI, Docker, setup | **Final below (v1.0 released 2026-12-17)** |
| **P2 Ayşe** | **Final requirements** | SRS, CR-01/02, customer approval | **Draft below** |
| **P3 Helin** | **Architecture** | Components, UML, auth table | **Draft below** |
| **P4 Ayşegül** | **Kanban metrics** | WIP, bottleneck, improvements | **Draft below** |
| **P5 Said** | **Tests and evidence index** | Strategy, defects, index | **Draft below** |

Integrated pack: [`integrated-progress-report.md`](./integrated-progress-report.md) (PET-76).

## Person 4 – Kanban metrics (draft for report)

### What we measured

- First snapshot (PET-51): Review **6/3** over WIP; Ready/In Progress under limits.
- Week-3 bottleneck (PET-27): named **Review queue** (open PRs waiting approve / conflict-free merge); added Review-queue working-agreement rule.
- Improvement #2 (PET-77): **PR mergeability check** after open, especially `docs/ai-usage-log.md` conflicts; before/after on PRs #39–#41.
- Final pack (PET-28): board capture + consolidated metrics ([`kanban-final-metrics-2026-12-08.md`](./kanban-final-metrics-2026-12-08.md), PR #40 on `main`).
- Acceptance automation (PET-78): three CI scenarios for apply→review→approve→place, competing place, unauthorized decision.

### Presentation talking points (≈3 minutes)

1. Kanban fit for a short overlapping course calendar; WIP caps Ready 6 / In Progress 5 / Review 3.
2. Bottleneck was Review, not coding – show PET-51 6/3 → recovery after rules.
3. Two improvements: Review-queue rule + AI-log mergeability check.
4. Point to board URL + metrics docs as instructor evidence.

### Evidence links

- [`kanban-board-config.md`](./kanban-board-config.md)
- [`board-policies.md`](./board-policies.md)
- [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md)
- [`process-improvement-2-2026-12-08.md`](./process-improvement-2-2026-12-08.md)
- [`kanban-final-metrics-2026-12-08.md`](./kanban-final-metrics-2026-12-08.md) (PET-28)
- Single PDF pack: [`final-report.pdf`](./final-report.pdf)

## Person 1 – Delivery and release (draft for report)

### What we delivered

- **Repository and rules (PET-1, PET-2).** One GitHub repository with branch protection on `main`: changes arrive only through pull requests with one approving review and a green CI run. Branch names and commit messages carry the Jira key (`PET-n`), which links commits and PRs to the board ([`jira-github-integration.md`](./jira-github-integration.md)).
- **Continuous integration (PET-6, PET-42).** `.github/workflows/ci.yml` runs three jobs on every pull request and every push to `main`: `build-test` (restore, build, all xUnit tests with a coverage report), `docker-image` (builds the image tagged with the commit SHA, only if tests pass) and `deploy-test` (deploys that image to a test container and smoke tests it). We captured one failing pipeline (PET-42, DEF-004) as a controlled exercise, because no Person 1 branch had failed on its own: the Test step failed, `docker-image` was skipped, and the fix commit turned the run green again ([`defect-log.md`](./defect-log.md)).
- **Docker (PET-41).** A multi-stage `Dockerfile` and a `compose.yaml` that starts the site on port 8080 with a named data volume for the SQLite applications and a `/health` health check. CI builds the image with the commit SHA as `APP_VERSION`, and `/health` reports it as `version`, so every running container can be traced to a commit.
- **Test deployment and health (PET-7).** `scripts/deploy-test.sh` deploys an image to a separate test container (port 8081), waits for `/health` and runs the smoke test. CI runs the same script in `deploy-test` on the exact image it built. Deployments are recorded as rows in [`deployment-log.md`](./deployment-log.md). The same work measured ANM-NFR-01: 100/100 animal-list requests within 2 s (local p95 0.31 ms, CI p95 2.29 ms).
- **Rollback (PET-43).** Rehearsed with a deliberately broken image: the health gate stopped it, and `scripts/rollback-test.sh` restored the last good version in 3 s with the data volume kept ([`rollback-rehearsal.md`](./rollback-rehearsal.md)).
- **Seed data and reset (PET-62).** Synthetic animals and applications load only in Development; `scripts/reset-data.sh` / `.ps1` give every tester the same starting state.
- **Setup guide (PET-63, PET-81).** The README "Setup guide" was tried twice on clean machines (macOS, then Ubuntu 24.04 with an empty Docker cache); each trial fixed the guide (6 and 8 fixes) ([`setup-guide-trials.md`](./setup-guide-trials.md)). Trial 2 also found two defects in the staff pages (DEF-006 dashboard without sign-in, DEF-007 empty application history), which were fixed test-first in PR #69. A third, independent check followed: Ayşe Yılmaz repeated README steps 1–5 on Windows 11 on 2026-12-16 (PR #79, [independent check](./setup-guide-trials.md#independent-check)). Users get [`quick-start-user-guide.md`](./quick-start-user-guide.md).
- **Release v1.0 (PET-44).** [`release-notes-v1.0.md`](./release-notes-v1.0.md) lists features, the quality evidence and known limits. `v1.0` was tagged on 2026-12-17 on `7ab476a` (merge of PR #80), after the push CI run [50030852991](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/50030852991) on that commit was green, and published as the [GitHub release `v1.0`](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.0). Before tagging, Ayşe Yılmaz repeated README steps 1–5 on Windows 11 on 2026-12-16 (PR #79).

### Evidence

| Card | Evidence |
|---|---|
| PET-1, PET-2, PET-6 | README "Workflow", `.github/workflows/ci.yml`, CI badge |
| PET-41 | `Dockerfile`, `compose.yaml`, README "Docker reference" |
| PET-7 | [`operations-guide.md`](./operations-guide.md), [`deployment-log.md`](./deployment-log.md), `scripts/deploy-test.sh`, `scripts/smoke-test.sh` |
| PET-42 | DEF-004 in [`defect-log.md`](./defect-log.md) |
| PET-43 | [`rollback-rehearsal.md`](./rollback-rehearsal.md), `scripts/rollback-test.sh` |
| PET-62 | `scripts/reset-data.sh`, `scripts/reset-data.ps1` |
| PET-63, PET-81 | README "Setup guide", [`setup-guide-trials.md`](./setup-guide-trials.md), [`quick-start-user-guide.md`](./quick-start-user-guide.md) |
| PET-44 | [`release-notes-v1.0.md`](./release-notes-v1.0.md), tag and [GitHub release `v1.0`](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.0) (`7ab476a`), CI run [50030852991](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/50030852991), independent check [#79](https://github.com/gulfemsolak/pet-adoption-site/pull/79), final notes [#80](https://github.com/gulfemsolak/pet-adoption-site/pull/80) |
| Epic | [`animal-delivery-release-epic-pet-35.md`](./animal-delivery-release-epic-pet-35.md) |

### Lessons

- Building the image once and deploying that same image (no rebuild) made "what we tested is what we deployed" checkable through the SHA in `/health`.
- Setup trials on clean machines found problems that our own machines hid (cached Docker images, Ubuntu's .NET SDK band rejected by `global.json`, the staff access code that every deploy and rollback must pass again).
- Tagging only after a teammate's independent README check and a green push run on `main` meant that `v1.0` points at a commit CI had built, deployed and smoke-tested (`/health` reported `7ab476a…` as `version`).

### Presentation talking points (≈3 minutes)

1. Pipeline: PR → `build-test` → `docker-image` → `deploy-test`; show one green run and the PET-42 red run.
2. One image, traced by SHA from CI to `/health`.
3. Rollback rehearsal: broken release caught by the health gate, restored in 3 s.
4. Setup guide tried on two clean machines plus an independent Windows check; quick-start guide for users.
5. v1.0: tag → green CI run → GitHub release.

## Person 3 – Architecture (draft for report)

### Components

The site is a layered **C# / .NET 10** application with three projects ([`architecture.md`](./architecture.md), DES-05 / PET-48, which evolved from the DES-02 / PET-16 baseline):

- **`PetAdoption.Api` (UI and endpoints).** ASP.NET Core Razor Pages for animals, applications, staff review, placement finalization and the dashboard, plus HTTP endpoints. `Program.cs` wires dependency injection; `SqliteApplicationStore` and `ApplicationDecisionStatusStore` persist applications in SQLite.
- **`PetAdoption.Core` (domain rules and services).** Entities and status enums (`Animal`, `AdoptionApplication`, `DecisionRecord`, `PlacementRecord`), the services that enforce them (`AnimalService`, `ApplicationWorkflow`, `ApplicationService`, `PlacementFinalizationService`), authorization (`AuthorizationService`, `Role`, `ProtectedAction`), the append-only `ApplicationHistoryAudit` and store/repository interfaces.
- **`PetAdoption.Tests` (verification).** xUnit suites per area, including acceptance workflows and 20-thread concurrent placement finalization.

Two decisions shape the design: business rules live in `Core`, not in page code, so authorization and status rules are unit-testable; and stores sit behind interfaces, so SQLite persistence and in-memory test fixtures are interchangeable. Placement eligibility sits behind `IPlacementEligibilityPolicy`, which is the extension point for the CR-01 / CR-02 pre-placement review ([`architecture.md` §5](./architecture.md#5-architectural-change-challenge-pre-placement-review-cr-01--cr-02)).

### UML

All models are in [`docs/uml/`](./uml/README.md):

| Model | Card | File | What it shows |
|---|---|---|---|
| Use case | DES-01 / PET-15 | [`use-case-diagram.puml`](./uml/use-case-diagram.puml) | Applicant, Staff and Admin actors; UC1–UC11 |
| Class | DES-01 / PET-15 | [`class-diagram.puml`](./uml/class-diagram.puml) | Domain entities, status enums, at most one placement per animal |
| State | DES-04 / PET-20 | [`state-diagrams.md`](./uml/state-diagrams.md) | Application lifecycle (`Submitted → UnderReview → Approved / Rejected / Withdrawn`) and placement lifecycle with the PET-69 `Pending → UnderReview → Confirmed` review step |
| Sequence | DES-03 / PET-19, PET-69 | [`sequence-diagram.md`](./uml/sequence-diagram.md) | Normal and unauthorized/blank-reason review flows, plus the placement review sequence |

Implementation refined the models in two places, recorded in [`architecture.md` §4](./architecture.md#4-alignment-with-uml-design-artifacts-docsuml): the conceptual `User` class became role checks (`Role`, `ProtectedAction`), and persistence is split into separate stores. The placement `UnderReview` state from PET-69 is a design for CR-01 / CR-02; in the v1.0 code `PlacementStatus` is still `Pending / Confirmed / Cancelled`.

### Auth

- **Roles (PET-17 / AUTH-01).** `Applicant`, `Staff` and `Admin`. Staff-only operations reject Applicant or missing-role callers before any state change (AUTH-SR-01, AUTH-SR-02 in [`SRS.md`](./SRS.md)). Tested test-first ([`tdd-evidence.md`](./tdd-evidence.md), PET-17 Red `1b26b47`, Green `df8838c`).
- **Reasoned decisions (PET-18 / AUTH-02).** Staff or Admin approve or reject an `UnderReview` application only with a non-blank reason; the decision is appended to the history audit, and terminal states cannot be reversed ([`application-status-workflow.md`](./application-status-workflow.md)).
- **Decision table (PET-47 / AUTH-03).** [`auth/application-decision-authorization.md`](./auth/application-decision-authorization.md): Applicant is denied approve/reject (even on their own application); Staff and Admin are allowed with a reason; decision reasons are visible to staff and only for one's own application to applicants.
- In the running site, staff sign in with a configured access code (`/Applications/StaffSignIn`, README "Setup guide").

### Presentation talking points (≈3 minutes)

1. Three projects, rules in `Core`: show the component list and the `IPlacementEligibilityPolicy` extension point.
2. UML to code: application state diagram next to `ApplicationWorkflow`; what changed (`User` → roles, split stores).
3. Auth table: one row per role, then the sequence diagram's unauthorized path.

### Evidence

| Card | Evidence |
|---|---|
| PET-16, PET-48 | [`architecture.md`](./architecture.md) |
| PET-15 | [`uml/README.md`](./uml/README.md), `use-case-diagram.puml`, `class-diagram.puml` |
| PET-19, PET-20, PET-69 | [`uml/sequence-diagram.md`](./uml/sequence-diagram.md), [`uml/state-diagrams.md`](./uml/state-diagrams.md) |
| PET-17, PET-18 | `src/PetAdoption.Core/Authorization/`, `tests/PetAdoption.Tests/Authorization/AuthorizationTests.cs`, `tests/PetAdoption.Tests/Decisions/ApplicationDecisionTest.cs` |
| PET-47 | [`auth/application-decision-authorization.md`](./auth/application-decision-authorization.md) |
| Epic | PET-37 (Staff approval and roles + UML and architecture) |

## Person 5 – Tests and evidence index (draft for report)

### What we tested and verified

- **Automated critical-workflow tests and coverage (PET-32 / TST-02).** Added end-to-end xUnit tests in `tests/PetAdoption.Tests/Acceptance/CriticalWorkflowTests.cs` covering application lifecycle transitions (`Submitted -> UnderReview -> Approved / Rejected`), duplicate active application blocking, and single confirmed placement finalization. Configured `.github/workflows/ci.yml` to generate Cobertura/HTML coverage reports via `ReportGenerator`, publish summaries to `$GITHUB_STEP_SUMMARY`, and upload `TestResults-and-Coverage` artifacts (`docs/TEST-COVERAGE.md`).
- **Acceptance scenarios and evidence index (PET-34 / TST-04).** Coordinated and verified the three primary acceptance tests in `MainWorkflowAcceptanceTests` (`docs/acceptance-scenarios-pet-78.md`): apply-review-approve-place, competing placement conflict, and unauthorized decision denial. Compiled all requirements, architecture/UML, test, defect, CI/CD, operational, and Kanban governance records into [`docs/EVIDENCE-INDEX.md`](./EVIDENCE-INDEX.md) and linked it from `README.md`.
- **Defect log and failed-test outcomes (PET-52 / TST-05).** Established the defect entry template and documented failed-test outcomes across [`docs/defect-log.md`](./defect-log.md) (`DEF-001` through `DEF-005`), fault injection tests ([`docs/fault-injection.md`](./fault-injection.md)), and TDD Red/Green/Refactor history ([`docs/tdd-evidence.md`](./tdd-evidence.md)).
- **Staff dashboard, history, and usability check (PET-79, PET-80).** Implemented the staff dashboard and application history views, and recorded measurable usability requirements and evaluation checks ([`docs/usability-evaluation.md`](./usability-evaluation.md)).

### Presentation talking points (≈3 minutes)

1. Test pyramid & CI gate: automated unit/acceptance suites run on every PR; coverage report is published automatically.
2. Three acceptance scenarios (`MainWorkflowAcceptanceTests`) plus critical workflow checks (`CriticalWorkflowTests`) verify the core adoption lifecycle.
3. Failed tests & defects: controlled CI failure (`DEF-004`), fault injection outcomes (`FI-01`–`FI-05`), and build/config fixes (`DEF-001`, `DEF-005`) are all traced in `docs/defect-log.md`.
4. Final evidence index (`docs/EVIDENCE-INDEX.md`): single entry point linking requirements, code, tests, CI artifacts, and Kanban captures.

### Evidence

| Card | Evidence |
|---|---|
| PET-32 | [`TEST-COVERAGE.md`](./TEST-COVERAGE.md), `tests/PetAdoption.Tests/Acceptance/CriticalWorkflowTests.cs`, `.github/workflows/ci.yml` |
| PET-34 | [`EVIDENCE-INDEX.md`](./EVIDENCE-INDEX.md), [`acceptance-scenarios-pet-78.md`](./acceptance-scenarios-pet-78.md), `README.md` |
| PET-52 | [`defect-log.md`](./defect-log.md), [`fault-injection.md`](./fault-injection.md), [`tdd-evidence.md`](./tdd-evidence.md) |
| PET-79, PET-80 | [`usability-evaluation.md`](./usability-evaluation.md), staff dashboard and history pages |
| Epic | PET-39 (History, dashboard and test quality) |

## Person 2 — Final requirements (draft for report)

### Requirements baseline and verification

SRS revision 1.0 defines the applicant and shelter workflows and links each requirement to its Jira card, design and verification evidence. The adoption scenario walkthrough and artifact-based review clarified three required form fields (animal, contact email and adoption reason), which animals accept applications and when an applicant can withdraw their own request ([PET-65 evidence](./PET-65-elicitation-and-review.md)).

| Requirements | Delivered behavior and evidence |
|--------------|---------------------------------|
| `APP-UR-01`, `APP-SR-01` (PET-10, PET-11, PET-66) | Invalid submissions display field errors. A valid submission for an Available animal is stored in SQLite as Submitted and opens a confirmation page with a reference number. See the [form and success scenario](./adoption-application-form.md) and [TDD evidence](./tdd-evidence.md). |
| `APP-SR-02` (PET-12) | A second submission for the same applicant and animal is rejected while the original is Submitted or Under Review. The original is retained. The evidence includes concurrent submissions in [SubmitPageTests](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs). |
| `APP-UR-02`, `APP-SR-03` (PET-13) | Staff can distinguish application statuses and authorized staff can approve or reject only from Under Review. An applicant can withdraw their own active request. Invalid transitions preserve the current state. See the [application workflow](./application-status-workflow.md). |

### Change requests and customer decision

[CR-01](./requirements-change-log.md#cr-01-pre-placement-review) added an authorized pre-placement review (`PLC-SR-04`) and was accepted in the simulated shelter-manager review. [CR-02](./requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) proposed that staff record Cleared or Not Cleared with a non-blank reason (`PLC-SR-05`). Only a recorded Cleared decision with a reason would satisfy the proposed gate. The v1.0 placement eligibility policy checks application approval. The separate review gate and its outcome-and-reason checks are recorded as planned verification in the [traceability matrix](./requirements-traceability-matrix.md#placement).

In [PET-46](./customer-approval.md), the simulated shelter manager accepted [SRS 1.0](./SRS.md) as the requirements baseline. Acceptance of the working application remained conditional on demonstrating the pre-placement review gate and supplying the requested performance and authorization evidence. The [release notes](./release-notes-v1.0.md#quality-evidence) record animal-list timing. The traceability matrix still lists submission timing (`APP-NFR-01`) and full authorization coverage (`AUTH-NFR-01`) as pending measurements.

### Presentation talking points (≈3 minutes)

1. Walk through a valid submission, its reference number and the staff status view. Show how one requirement links to its Jira card and test.
2. Explain how CR-01 and CR-02 changed the placement requirements and identify the review-gate verification that remained open.
3. Distinguish the simulated approval of the SRS baseline from acceptance of the running application.

Do not mark PET-59 Done until every row in the ownership map has a real draft or an explicit “deferred with reason” note agreed by the team.

## Change history

| Date | Change | Author |
|---|---|---|
| 2026-12-08 | Structure + Person 4 Kanban section and presentation beats. | Ayşegül Yıldız |
| 2026-12-16 | Person 1 Delivery and release section (PET-59). | Gülfem Solak |
| 2026-12-17 | Person 3 Architecture section (PET-59). | Helin Harman |
| 2026-12-17 | Person 1 section final after v1.0: tag, CI run and release link, independent Windows check (PR #79), updated lesson and talking point 5; ownership map status. | Gülfem Solak |
| 2026-12-21 | Person 2 Final requirements section and presentation talking points (PET-59). | Ayşe Yılmaz |
| 2026-12-24 | Person 5 Tests and evidence index section (PET-59); ownership map status. | Said Karahasanoğlu |
| 2026-12-26 | Assembled all five sections into [`final-report.pdf`](./final-report.pdf). | Ayşegül Yıldız |

---

# Part C — Kanban metrics pack (PET-28)

# Final Kanban Metrics and Board Evidence (PET-28 / KAN-03)

Prepared: **2026-12-08 Europe/Istanbul**  
Owner: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

This pack is the delivery-facing metrics summary for course evidence. It consolidates:

- First snapshot: [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md) (PET-51)
- Bottleneck + improvement: [`kanban-metrics-bottleneck-2026-12-08.md`](./kanban-metrics-bottleneck-2026-12-08.md) (PET-27; PR open at write time)
- WIP policy: [`kanban-board-config.md`](./kanban-board-config.md)
- Working agreement: [`board-policies.md`](./board-policies.md)

Board capture: [`evidence/kanban-board-2026-12-08.png`](./evidence/kanban-board-2026-12-08.png)

> Note: PET-28 is the final evidence pack. Figures below are as of **2026-12-08**. If the board changes before hand-in, refresh the WIP table and re-capture the board screenshot; keep this file’s change history.

## 1. Final WIP vs limits

| Column | Count (2026-12-08) | Limit | Status |
|--------|-------------------:|------:|--------|
| Backlog | **37** | none | Inventory |
| Ready | **0** | 6 | Under limit |
| In Progress | **1** (PET-28) | 5 | Under limit |
| Review | **3** | 3 | **At limit** |
| Done | **40** | none | — |

### Review cards at capture

| Key | Summary | Assignee |
|-----|---------|----------|
| PET-27 | Track Weekly Kanban Metrics and Resolve Bottleneck | Ayşegül Yıldız |
| PET-46 | Publish the final SRS and record customer approval | Ayşe Yılmaz |
| PET-66 | Build adoption application form and confirmation page | Ayşe Yılmaz |

Compared with PET-51 (Review **6 / 3**, over limit), Review is now within its WIP cap.

## 2. Throughput summary

| Window | Done cards | Notes |
|--------|----------:|-------|
| PET-51 window (≈2026-12-01 → 2026-12-03 00:04) | **11** | First board week |
| PET-27 window (2026-12-03 00:04 → 2026-12-08) | **29** | After first snapshot |
| Cumulative Done on board at capture | **40** | Includes earlier Done cards |

Throughput stayed healthy while the Review queue was drained from over-cap to at-cap.

## 3. Cycle time (project pattern)

Cycle time = first **In Progress** → first **Done** (board policy).

- Short same-day finishes are common when Review is free (often under ~3 h once coding starts).
- Longer cycles (~10–14 h) in the PET-27 sample clustered on cards that waited overnight in **Review** for approve/merge — the named bottleneck pattern.
- Some early cards lack In Progress transitions (bulk Done); those remain **n/a** in earlier tables and are not re-estimated here.

Representative sample (from PET-27 evidence): PET-19 ~0.3 h; PET-30 ~2.1 h; PET-49 / PET-71 / PET-72 / PET-75 ~13 h (Review wait).

## 4. Work-item age (active at capture)

| Key | Column | Assignee | Notes |
|-----|--------|----------|-------|
| PET-28 | In Progress | Ayşegül Yıldız | This delivery pack |
| PET-27 | Review | Ayşegül Yıldız | Metrics/bottleneck PR open |
| PET-46 | Review | Ayşe Yılmaz | In Progress since 2026-12-06 (~2 d age) |
| PET-66 | Review | Ayşe Yılmaz | Moved to Review 2026-12-08 |

Backlog age is not treated as active cycle work (inventory only).

## 5. Blocked items and resolutions

| Item | When | Resolution |
|------|------|------------|
| PET-73 labelled `blocked` (needed Approved apps) | PET-51 snapshot | Unblocked after Person 3 decision work landed; PET-73 Done via eligibility PR |
| No cards labelled `blocked` at 2026-12-08 capture | — | — |

Blocked-work rule remains in [`board-policies.md`](./board-policies.md).

## 6. Board evidence

- Screenshot: [`evidence/kanban-board-2026-12-08.png`](./evidence/kanban-board-2026-12-08.png)  
  Shows columns Ready / In Progress / Review WIP indicators and live cards (incl. PET-28 In Progress; Review at 3/3).
- Live board URL recorded above for instructor verification.
- Column limits match PET-22 evidence (Ready 6, In Progress 5, Review 3).

## 7. Process outcome (link to PET-27)

| Bottleneck | Improvement | Effect at final capture |
|------------|-------------|-------------------------|
| Review queue (open PRs waiting approve / conflict-free merge) | Review-queue rule in working agreement | Review **3/3** (at limit), no longer over cap; Ready/In Progress under limits |

## 8. Method notes

- Counts via Jira REST issue search by status at capture time.
- Cycle-time/age details reuse PET-51 and PET-27 changelog tables rather than inventing new estimates.
- Refresh this pack before final hand-in if column counts or Review membership change materially.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-08 | Initial final metrics pack + board screenshot for PET-28. | Ayşegül Yıldız |

Board screenshot: `docs/evidence/kanban-board-2026-12-08.png`

---

# Part D — PET-33 mutation check

# PET-33 mutation check (copy of `main`)

Recorded: **2026-12-26**  
Owner: Person 4 – Ayşegül Yıldız  
Card: [PET-33](https://aysegulyildizy.atlassian.net/browse/PET-33) (fault injection / TST-03)  
Base: `origin/main` at `6a7837e`

PET-33 already records injected *inputs* and defended outcomes in [`fault-injection.md`](./fault-injection.md). This follow-up shows the other half of the same card: a **small deliberate bug in a separate copy**, the existing test catching it, then the original code restored and the suite passing again.

The mutation was **not** committed. `main` stayed unchanged.

## Copy

```text
git worktree add --detach /tmp/pet-adoption-pet-33-copy origin/main
```

## Deliberate bug

File: `src/PetAdoption.Core/Placement/PlacementFinalizationService.cs`

The uniqueness guard was skipped after `TryAddConfirmedAsync`. If the repository refused a second confirmed placement, the service still returned the new record instead of throwing `DuplicateConfirmedPlacementException`.

```csharp
var wasAdded = await placementRepository.TryAddConfirmedAsync(
    placement,
    cancellationToken);

// mutation: ignore a refused write
_ = wasAdded;

return placement;
```

## Catching test

`PlacementFinalizationServiceTests.FinalizeAsync_WhenAnimalAlreadyHasConfirmedPlacement_RejectsDuplicate`

Command:

```text
dotnet test tests/PetAdoption.Tests/PetAdoption.Tests.csproj \
  --filter "FullyQualifiedName~PlacementFinalizationServiceTests.FinalizeAsync_WhenAnimalAlreadyHasConfirmedPlacement_RejectsDuplicate"
```

| Step | Copy state | Result | Log |
|------|------------|--------|-----|
| Baseline | Unmodified `main` copy | **Passed** 1/1 | (same suite as green) |
| Mutated | Duplicate throw removed | **Failed** 1/1 — `Assert.Throws() Failure: No exception was thrown` | [`evidence/pet-33/red.txt`](./evidence/pet-33/red.txt) |
| Restored | Original service file checked out | **Passed** 1/1 | [`evidence/pet-33/green.txt`](./evidence/pet-33/green.txt) |
| Full suite after restore | Same copy, still clean | **Passed** 145/145 | [`evidence/pet-33/green-full-suite.txt`](./evidence/pet-33/green-full-suite.txt) |

## What this shows

The uniqueness rule (one confirmed placement per animal, PET-24) is covered by an automated test. A one-line skip of that guard makes the test fail. Restoring the guard makes the same test, and the full suite, pass again.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-26 | Recorded copy-only mutation, failing test, restore, and green suite for PET-33. | Ayşegül Yıldız |

---

# Part E — Evidence map

- Evidence index: [`EVIDENCE-INDEX.md`](./EVIDENCE-INDEX.md)
- Release notes: [`release-notes-v1.0.md`](./release-notes-v1.0.md)
- SRS: [`SRS.md`](./SRS.md)
- Defect log: [`defect-log.md`](./defect-log.md)
- TDD: [`tdd-evidence.md`](./tdd-evidence.md)
- Fault injection: [`fault-injection.md`](./fault-injection.md)
