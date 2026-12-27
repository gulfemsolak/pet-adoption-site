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
| PET-59 report sections | All five person sections are on `main` ([`report-and-presentation-draft-pet-59.md`](./report-and-presentation-draft-pet-59.md)). Consolidated [English report](./final-report.md) and [v1.1 submission PDF](./final-report.pdf). |
| Evidence tags | Annotated `evidence/tdd/<card>-red` tags are on the remote for the Red SHAs listed in [`tdd-evidence.md`](./tdd-evidence.md) |
| SRS deferred features | Advanced reporting, self-service profile edits, multi-stage approvals beyond CR-01/02 (out of MVP) |

## 7. Change management

| Change | Summary | Evidence |
|--------|---------|----------|
| CR-01 | Pre-placement review gate (PLC-SR-04), implemented in PET-21 | [`requirements-change-log.md`](./requirements-change-log.md) |
| CR-02 | Review outcome + reason (PLC-SR-05), accepted by the team on 2026-12-27; implemented in PET-21 (PR #90) | Same change log + SRS / traceability updates (PET-45) |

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
