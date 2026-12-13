# Test Strategy and Initial Risk List (`TST-01`)

**Owner:** Person 5 (Said Karahasanoğlu)  
**Planned Phase:** Week 1 (W1)  
**Jira Issue:** PET-29  

---

## 1. Test Strategy

### 1.1 Objectives & Quality Targets
* Ensure that all core domain rules of the **Online Pet Adoption Site** work reliably across animal records, applications, staff authorization, placement, and application history.
* Achieve at least **80% automated code coverage** across business logic and service layers by Week 3.
* Maintain full traceability between requirements, test cases, defects, and CI pipeline runs.

### 1.2 Test Levels & Responsibilities
| Test Level | Scope & Purpose | Primary Owner | Tools / Evidence |
| :--- | :--- | :--- | :--- |
| **Unit Tests (TDD)** | Verify isolated domain rules, state transitions, and validation logic using strict **Red → Green → Refactor** cycles. | All Team Members (for their assigned features) | Git commit history preserving Red/Green/Refactor commits |
| **Integration Tests** | Verify interactions between services, repositories/database constraints, and API endpoints (e.g., preventing duplicate applications or double placements). | Feature Owners (Persons 1, 2, 4) + QA Coordination (Person 5) | Automated CI test suite runs |
| **Authorization & Negative Tests** | Verify that only authorized `Staff` / `Admin` roles can approve/reject applications and invalid state transitions are rejected. | Person 3 & Person 5 | Role-based test cases & CI logs |
| **Fault Injection Testing** | Simulate controlled failures (e.g., invalid payloads, concurrent requests, mid-transition errors) to validate system resilience and error handling. | Person 5 (Week 4) | Fault injection logs & defect entries |
| **Acceptance Tests** | End-to-end validation of user stories against acceptance criteria across 3 core adoption workflows before release. | Coordinated by Person 5 (Week 5) | Acceptance test checklist & Evidence Index |

### 1.3 Defect Management & CI Rules
* **Pull Request Gate:** No code is merged into `main` without a PR referencing the Jira key (e.g., `PET-29`), at least 1 peer review approval (Person 5 reviews Person 1's PRs), and a passing (green) CI pipeline.
* **Defect Logging:** Any bug discovered during integration, fault injection, or acceptance testing is logged in the Defect Register with severity, reproduction steps, root cause, and linked fix PR (minimum 3 significant defects tracked).
* **Test Data Policy:** Only synthetic/mock data is used in tests and repositories; real personal data or credentials are strictly prohibited. Local and Docker test data comes from `src/PetAdoption.Api/Seed/FakeDataSeeder.cs` (names start with `Test`, emails use `@example.com`), `scripts/reset-data.sh` restores it, and `scripts/check-fake-data.sh` flags real-looking emails, Turkish ID numbers and phone numbers (PET-62 / OPS-08).

---

## 2. Initial Risk List

### 2.1 Functional Risks
| ID | Risk Description | Area | Likelihood | Impact | Mitigation Strategy |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **RSK-01** | **Double Adoption / Concurrent Placement Race Condition:** Two applicants or staff actions finalize placement for the same pet simultaneously, violating Rule #1. | Placement & Applications | Medium | High | Enforce atomic state checks/locks at service/DB level; add concurrent request integration tests in Week 3. |
| **RSK-02** | **Unauthorized Approval or Rejection:** Non-staff users (`Applicant`) bypass UI/API checks to approve or reject applications, violating Rule #2. | Staff Authorization | Low | High | Implement strict server-side role verification and write negative authorization unit/integration tests. |
| **RSK-03** | **Invalid Status Transitions:** A pet or application skips mandatory lifecycle states (e.g., moving directly to `Adopted` without `Approved`), violating Rule #3. | Animal Records & Placement | Medium | High | Centralize allowed state transition maps and test every invalid transition path via TDD. |
| **RSK-04** | **Inaccurate Application History / Audit Trail:** Missing timestamps, actor IDs, or decision reasons in the staff dashboard and history view. | Application History & Dashboard | Low | Medium | Cover history logging with dedicated TDD cycles in Week 2 and verify audit fields in acceptance tests. |

### 2.2 Non-Functional & Delivery Risks
| ID | Risk Description | Area | Likelihood | Impact | Mitigation Strategy |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **RSK-05** | **Code Coverage Falling Below 80% Target:** Untested edge cases or UI/controller glue code drop overall coverage under the required threshold. | Test Quality | Medium | Medium | Generate coverage report in Week 3, identify uncovered branches, and add targeted tests before Week 4. |
| **RSK-06** | **Late Integration Bottlenecks:** Features developed in isolation fail when combined in Week 3–4, delaying acceptance testing. | Delivery / Kanban Flow | Medium | High | Enforce WIP limits (max 1 `In Progress` per person), keep cards small (2–3 days), and merge small PRs weekly. |
| **RSK-07** | **Flaky CI Pipeline or Environment Mismatch:** Tests pass locally but fail in CI due to environment or dependency differences. | CI/CD & Docker | Low | Medium | Containerize test environment with Docker (Person 1) and block merges on red CI checks from Week 1 onward. |
