# Final Test & Delivery Evidence Index (PET-34 / TST-04)

- **Owner:** Person 5 — Said Karahasanoğlu
- **Planned Phase:** W5
- **Requirement / Work Reference:** `TST-04`
- **Repository:** `gulfemsolak/pet-adoption-site`
- **Verification Pipeline:** GitHub Actions (`.github/workflows/ci.yml` — `build-test`, `docker-image`, `deploy-test`)
- **Release for final assessment:** [`v1.1`](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.1), source revision `76889360613d3416f513f1b95c74ff109508c53a`, CI run [52155375360](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/52155375360) (167/167 tests)
- **Final report:** [`docs/final-report.md`](final-report.md), [`docs/final-report.pdf`](final-report.pdf)

---

## 1. Acceptance Tests Defined & Executed (`TST-04`)

Three primary end-to-end acceptance scenarios are defined, automated in xUnit, and executed on every pull request and push to `main` via `CI / build-test`, alongside three supplementary critical-path acceptance tests introduced under `PET-32`.

### 1.1 Primary Acceptance Test Suite (`MainWorkflowAcceptanceTests`)
- **Specification:** [`docs/acceptance-scenarios-pet-78.md`](acceptance-scenarios-pet-78.md)
- **Automated Test Class:** [`tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs`](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs)

| # | Acceptance Scenario | Requirement IDs | Automated Test Method | Execution & Outcome |
|---|---|---|---|---|
| AT-01 | End-to-end adoption flow: `Submitted -> Under Review -> Approved -> Confirmed Placement` | `APP-UR-01`, `APP-SR-03`, `PLC-UR-01`, `PLC-SR-01` | `Scenario_ApplyReviewApprovePlace_ConfirmsPlacement` | **Passed** in CI (`build-test`) |
| AT-02 | Competing placement finalization for the same animal is rejected (`409 Conflict` / `DuplicateConfirmedPlacementException`) | `PLC-SR-02`, `PLC-NFR-01` | `Scenario_CompetingPlacement_SecondRequestConflicts` | **Passed** in CI (`build-test`) |
| AT-03 | Unauthorized decision attempt is denied and leaves application status unchanged | `AUTH-SR-02`, `AUTH-UR-01` | `Scenario_UnauthorizedDecision_IsDeniedAndLeavesStatusUnchanged` | **Passed** in CI (`build-test`) |

### 1.2 Critical Workflow Acceptance Suite (`CriticalWorkflowTests`)
- **Automated Test Class:** [`tests/PetAdoption.Tests/Acceptance/CriticalWorkflowTests.cs`](../tests/PetAdoption.Tests/Acceptance/CriticalWorkflowTests.cs)
- **Coverage & Execution Guide:** [`docs/TEST-COVERAGE.md`](TEST-COVERAGE.md)

| # | Critical Workflow Scenario | Requirement IDs | Automated Test Method | Execution & Outcome |
|---|---|---|---|---|
| CW-01 | Staff-approved application transitions cleanly and finalizes placement once | `TST-02`, `PLC-SR-01`, `PLC-SR-02` | `CriticalPath_SubmittedApplicationApprovedByStaff_FinalizesPlacementOnce` | **Passed** in CI (`build-test`) |
| CW-02 | Unapproved or rejected applications cannot be finalized for placement | `TST-02`, `PLC-SR-01` | `CriticalPath_UnapprovedOrRejectedApplication_CannotBeFinalizedForPlacement` | **Passed** in CI (`build-test`) |
| CW-03 | Duplicate active application for the same animal and applicant is blocked | `TST-02`, `APP-SR-02` | `CriticalPath_DuplicateActiveApplicationForSameAnimalAndApplicant_IsBlocked` | **Passed** in CI (`build-test`) |

---

## 2. Failed Tests & Documented Outcomes

All controlled failure exercises, fault injection tests, and genuine defect reproductions are logged with root causes, reproduction steps, and fixing commits/PRs:

- **Master Defect & Failed Test Log:** [`docs/defect-log.md`](defect-log.md)
  - **`DEF-001` (High — `PET-33` / `FI-05`):** Default API host registered `UnconfiguredPlacementEligibilityPolicy`, returning `503 placement_eligibility_unavailable` on `POST /api/placements`. **Closed** — fixed by `PET-73` (`PR #22`, commit `10e3253`), which registers `ApprovedApplicationEligibilityPolicy` by default; verified by `PlacementApiTests.Finalize_WhenApplicationHasNoApproval_ReturnsUnprocessableEntity` (`422`, not `503`).
  - **`DEF-002` (Low — `PET-33` / `FI-01`):** Verified negative outcome — empty `AnimalId` / `ApplicationId` inputs are rejected with HTTP `400` validation error (working as designed).
  - **`DEF-003` (Low — `PET-33` / `FI-03`, `FI-04`):** Verified negative outcome — duplicate confirmed placement attempts return HTTP `409 duplicate_placement` under sequential and concurrent requests (working as designed).
  - **`DEF-004` (Low — `PET-42`):** Controlled CI failure exercise (`PR #57`, commit `8fdad95`, CI run `49128390545`) where `PipelineExerciseTests.CiWorkflow_KeepsTheRequiredBuildTestJobName` failed on purpose and blocked `docker-image`, resolved in commit `edd4da8` (CI run `49128518646`).
  - **`DEF-005` (Medium — `PET-30` / `PET-52`):** Build failure caused by referencing `PetAdoption.Domain.Audit` instead of `PetAdoption.Core` in `ApplicationHistoryAuditTests.cs`, resolved in `PR #36` (commit `76ea51f`).
- **Fault Injection Suite & Outcomes (`FI-01` – `FI-05`):** [`docs/fault-injection.md`](fault-injection.md)
- **TDD Red / Green / Refactor Evidence:** [`docs/tdd-evidence.md`](tdd-evidence.md)

---

## 3. Complete Delivery & Verification Evidence Index

### 3.1 Requirements, Architecture & Design
| Artifact | Repository Path | Scope / Reference |
|---|---|---|
| Software Requirements Specification | [`docs/SRS.md`](SRS.md) | Functional & non-functional requirements baseline |
| Stakeholders & Elicitation | [`docs/PET-8-stakeholders-and-requirements.md`](PET-8-stakeholders-and-requirements.md), [`docs/PET-65-elicitation-and-review.md`](PET-65-elicitation-and-review.md) | Initial stakeholder interviews & review |
| Requirements Traceability Matrix | [`docs/requirements-traceability-matrix.md`](requirements-traceability-matrix.md) | End-to-end requirement-to-code/test mapping |
| Requirements Change Log | [`docs/requirements-change-log.md`](requirements-change-log.md) | Scope updates and baseline changes |
| System Architecture & UML | [`docs/architecture.md`](architecture.md), [`docs/uml/`](uml/) | Layered architecture (`PetAdoption.Core`, `PetAdoption.Api`) and UML diagrams |
| Domain & Workflow Specifications | [`docs/adoption-application-form.md`](adoption-application-form.md), [`docs/application-status-workflow.md`](application-status-workflow.md), [`docs/placement-specification.md`](placement-specification.md), [`docs/history-and-dashboard-requirements.md`](history-and-dashboard-requirements.md) | Core domain specifications |
| Auth & Security Policies | [`docs/auth/`](auth/) | Role-based access control & endpoint security |

### 3.2 Testing, Coverage & Quality Assurance
| Artifact | Repository Path | Scope / Reference |
|---|---|---|
| Test Strategy & Risk List | [`docs/test-strategy-and-risk-list.md`](test-strategy-and-risk-list.md) | Test pyramid, risk priorities, and quality gates |
| Automated Test & Coverage Guide | [`docs/TEST-COVERAGE.md`](TEST-COVERAGE.md) | Local/CI test execution, `ReportGenerator` Cobertura reports, 80% target (`PET-32` / `TST-02`) |
| Acceptance Scenarios | [`docs/acceptance-scenarios-pet-78.md`](acceptance-scenarios-pet-78.md) | Main workflow acceptance scenarios (`PET-78` / `NEW-14`) |
| Fault Injection Report | [`docs/fault-injection.md`](fault-injection.md) | Negative and resilience test outcomes (`PET-33`) |
| Defect Log | [`docs/defect-log.md`](defect-log.md) | Failed test outcomes, root causes, and fix verification |
| TDD Evidence | [`docs/tdd-evidence.md`](tdd-evidence.md) | Red-Green-Refactor commit history |
| Usability Evaluation & Client Feedback | [`docs/usability-evaluation.md`](usability-evaluation.md), [`docs/weekly-client-feedback-log.md`](weekly-client-feedback-log.md), [`docs/customer-approval.md`](customer-approval.md) | Stakeholder validation and sign-off |

### 3.3 CI/CD, Deployment & Operations
| Artifact | Repository Path | Scope / Reference |
|---|---|---|
| CI/CD Pipeline Workflow | [`.github/workflows/ci.yml`](../.github/workflows/ci.yml) | Automated `build-test` (with Cobertura coverage & `TestResults-and-Coverage` artifact), `docker-image`, and `deploy-test` |
| Container & Compose Packaging | [`Dockerfile`](../Dockerfile), [`compose.yaml`](../compose.yaml), [`global.json`](../global.json) | Reproducible `.NET 10.0` container build and deployment |
| Operational & Smoke Scripts | [`scripts/deploy-test.sh`](../scripts/deploy-test.sh), [`scripts/smoke-test.sh`](../scripts/smoke-test.sh), [`scripts/rollback-test.sh`](../scripts/rollback-test.sh), [`scripts/reset-data.sh`](../scripts/reset-data.sh), [`scripts/reset-data.ps1`](../scripts/reset-data.ps1), [`scripts/check-fake-data.sh`](../scripts/check-fake-data.sh) | Automated deployment, health verification, rollback, and test data reset |
| Operations, Deployment & Rollback Logs | [`docs/operations-guide.md`](operations-guide.md), [`docs/quick-start-user-guide.md`](quick-start-user-guide.md), [`docs/setup-guide-trials.md`](setup-guide-trials.md), [`docs/deployment-log.md`](deployment-log.md), [`docs/rollback-rehearsal.md`](rollback-rehearsal.md) | Deployment and recovery verification evidence |
| Release Notes | [`docs/release-notes-v1.1.md`](release-notes-v1.1.md), [`docs/release-notes-v1.0.md`](release-notes-v1.0.md) | Release identity, changes, and known issues per version (`PET-44`) |

### 3.4 Project Governance, Kanban Metrics & Delivery Package
| Artifact | Repository Path | Scope / Reference |
|---|---|---|
| Kanban Board Config & Policies | [`docs/kanban-board-config.md`](kanban-board-config.md), [`docs/board-policies.md`](board-policies.md), [`docs/board-plan-import.md`](board-plan-import.md) | Workflow columns, WIP limits, and Definition of Done |
| Kanban Metrics & Board Capture | [`docs/kanban-metrics-snapshot-2026-12-02.md`](kanban-metrics-snapshot-2026-12-02.md), [`docs/kanban-metrics-bottleneck-2026-12-08.md`](kanban-metrics-bottleneck-2026-12-08.md), [`docs/kanban-final-metrics-2026-12-08.md`](kanban-final-metrics-2026-12-08.md), [`docs/evidence/kanban-board-2026-12-08.png`](evidence/kanban-board-2026-12-08.png) | Cycle time, throughput, bottleneck analysis, and visual board snapshot |
| Board Reviews & Process Improvements | [`docs/board-review-2026-12-08-pet-56.md`](board-review-2026-12-08-pet-56.md), [`docs/board-review-2026-12-08-pet-57.md`](board-review-2026-12-08-pet-57.md), [`docs/board-review-2026-12-08-pet-58.md`](board-review-2026-12-08-pet-58.md), [`docs/process-improvement-2-2026-12-08.md`](process-improvement-2-2026-12-08.md) | Retrospective reviews and process adjustments |
| Tool Integration, Attribution & AI Log | [`docs/jira-github-integration.md`](jira-github-integration.md), [`docs/tool-integration.md`](tool-integration.md), [`docs/git-commit-attribution.md`](git-commit-attribution.md), [`docs/ai-usage-log.md`](ai-usage-log.md) | Jira-GitHub traceability and governance records |
| Integrated Progress & Final Report Draft | [`docs/integrated-progress-report.md`](integrated-progress-report.md), [`docs/report-and-presentation-draft-pet-59.md`](report-and-presentation-draft-pet-59.md) | Delivery summary and final presentation package |

---

*Compiled and verified for Jira issue `PET-34` (`TST-04`).*
