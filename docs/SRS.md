# Software Requirements Specification

## Introduction

- **Project:** Online Pet Adoption Site
- **Audience:** Project team, course reviewers, and shelter representatives
- **Document revision:** 1.0 (final course-project SRS)
- **Work references:** PET-64 / NEW-03, PET-14 / REQ-03, PET-45 / REQ-04, and PET-46 / REQ-05
- **Final review:** [Simulated customer decision and remaining objections](customer-approval.md)

This software requirements specification (SRS) defines the adoption workflow, the people and interfaces that interact with it, and the criteria used to verify each requirement. The requirements describe the intended system. Implementation and test evidence are tracked separately in the linked work items and [TDD evidence](tdd-evidence.md).

### Deliverable index

| Item | Location |
| --- | --- |
| User, system, and non-functional requirements | [Requirements by functional area](#requirements) and [requirement attributes and verification](#requirement-attributes-and-verification) |
| Form-based specification | [APP-01 adoption application form](adoption-application-form.md#form-specification) |
| Applicant scenario | [Successful applicant submission](adoption-application-form.md#successful-applicant-scenario) |
| Requirements changes and verification | [Change log](requirements-change-log.md) and [traceability matrix](requirements-traceability-matrix.md) |
| Customer disposition | [Simulated review decision and open items](customer-approval.md#decision) |
| Work-item references | [Jira alignment](#jira-alignment) |

## Scope and Feasibility

- **Work reference:** PET-67 / DES-06
- **Owner:** Person 3 — Helin Harman

### Problem Statement and Intended Outcome
Shelters and adoption coordinators often track animal availability, adoption applications, staff review decisions, and placements across disconnected notes or messages, risking duplicate submissions, invalid status transitions, or conflicting placements. The intended outcome is an auditable web workflow where applicants submit applications for eligible animals, authorized shelter staff record reasoned decisions, and placements enforce single-confirmed-placement rules with decision history.

### System Boundary and Interfaces
* **In-Boundary System:** Web application and backend domain/service layer managing animal records, adoption applications (`Submitted`, `Under Review`, `Approved`, `Rejected`, `Withdrawn`), staff review decisions, placement records, application history, and role-based access (`Applicant`, `Staff`, `Admin`).
* **Interfaces:**
  * Browser UI for applicants, shelter staff, and administrators.
  * Internal application/API layer enforcing input validation, duplicate checks, role permissions, state transitions, and audit logging.
  * Relational/local database store with synthetic seed data and reset support.
  * CI/CD pipeline running automated build, unit, and integration tests outside runtime user traffic.

### Out of Scope
* Automated applicant scoring, recommendation engines, or AI/ML decision-making.
* External identity verification, background checks, or government/citizen registries.
* Real payment processing, online donations, or financial accounting.
* Physical shelter door/lock hardware, microchip scanners, or external SMS/email notification gateways.

### Minimum Viable Product (MVP) and Deferred Features
* **MVP (5 Core Capabilities):**
  1. Animal record management (create, update, list, view details, and manage availability statuses).
  2. Adoption application submission with validation against ineligible animal states and duplicate active applications.
  3. Role-based access control (`Applicant`, `Staff`, `Admin`) and staff approve/reject workflow requiring a documented reason.
  4. Placement finalization enforcing at most one confirmed placement per animal and valid terminal states.
  5. Application decision history audit log and basic staff operational summary view.
* **Deferred Features:**
  * Advanced reporting, analytics exports, and multi-field filtering/search.
  * Self-service applicant profile editing and file/document attachments.
  * Multi-stage or tiered approval workflows beyond core and planned change rules.

### Feasibility Assessment
* **Technology:** Feasible using the team's web/backend stack, relational persistence, and automated unit/integration test tools.
* **Team:** Feasible across five team members with clear feature/process ownership, WIP limits, and peer PR reviews (`1 -> 2 -> 3 -> 4 -> 5 -> 1`).
* **Data:** Feasible using synthetic seed data and reset scripts, avoiding real personal data and external data feeds.
* **Infrastructure:** Feasible on local development environments, GitHub/CI, and lightweight test setups without paid cloud infrastructure.
* **Time:** Feasible within the schedule up to `Dec 6, 2026` (and the wider sprint) by holding a focused MVP and deferring non-core features.

## Stakeholders

| Stakeholder | Role and needs |
| --- | --- |
| Applicant | Browses animals, submits an application and needs clear validation, receipt confirmation and visibility into its progress. |
| Shelter staff | Maintains animal records, reviews submitted applications, records decisions and finalizes eligible placements. |
| Shelter manager | Oversees adoption policy and needs consistent placements and traceable decision history. |
| System administrator | Manages authorized access to protected operations and supports operational oversight. |
| Project team and course reviewers | Use this specification to plan work, review traceability and verify acceptance. |

## Glossary

| Term | Meaning |
| --- | --- |
| Animal record | A shelter listing with a stable ID, descriptive details and an availability status. |
| Available and On Hold | Animal statuses used to decide whether the animal can be listed as available or accept a new application under the applicable policy. |
| Active application | A `Submitted` or `Under Review` application for purposes of duplicate detection under APP-SR-02. |
| Adoption application | A request from an applicant to adopt a specific animal, with contact details and a reason. |
| Decision record | The history entry for a staff decision on an application, including the reason. |
| Placement | The record that links an eligible application to an animal's final adoption. Its lifecycle has pending, confirmed and cancelled states. |
| Role | A permission grouping represented by `Applicant`, `Staff` or `Admin`. |
| NFR | A non-functional requirement with a measurable verification criterion. |

## Interfaces

| Interface | Inputs and outputs |
| --- | --- |
| Applicant browser interface | Displays animal listings and availability. The application form at `/Applications/Submit` accepts the selected animal, contact email and reason, and returns field errors or a receipt. |
| Shelter staff and administrator browser interface | Supports animal management, application review and decision history in the planned MVP. The placement page at `/Placements/Finalize` accepts placement information and displays the outcome. |
| Application and domain layer | The browser and API delegate authorization, state changes and business validation to application and domain services. Operations return a result or a validation, authorization or conflict failure. |
| Data storage | Repository interfaces handle animal, application, decision and placement records. The MVP architecture calls for local relational persistence and repeatable synthetic data. Current feature slices may use in-memory repositories. |
| CI and testing | GitHub Actions executes the build and test workflow. Automated checks use deterministic synthetic fixtures. |

See [architecture](architecture.md) for layer responsibilities and [APP-01](adoption-application-form.md) for the form interface.

## Assumptions and Dependencies

- The course project uses synthetic applicants, animals and shelter staff. External identity verification and real customer data are outside the project scope.
- CI verification uses a fresh, repeatable data set for each test run. Timing targets apply to the designated CI fixture and are verified separately from functionality.
- Availability and prior application state are evaluated from the current records. [Adoption workflow decisions](#adoption-workflow-decisions) records how the project resolved the application policy questions.
- Browser workflows depend on the application and domain services. Local relational storage and reset support follow the architecture plan.

## Requirements

| Type | Count |
| --- | ---: |
| User requirements | 6 |
| System requirements | 14 |
| Measurable non-functional requirements | 4 |

Each functional area records the identifier, type, statement, priority and source. [Requirement attributes and verification](#requirement-attributes-and-verification) records the owner, status, rationale, traceability and acceptance checks by the same identifier. The [traceability matrix](requirements-traceability-matrix.md) links every requirement to its design and verification evidence. **Baseline** identifies a requirement carried forward in this revision. **Proposed** identifies a requirement pending review. **Accepted in simulation** identifies a requirement accepted in a course-project customer scenario. Implementation and test results are tracked separately.

### Placement Requirements

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| PLC-UR-01 | User requirement | As authorized shelter staff, I want to finalize an eligible adoption placement so that the animal can be recorded as placed in its new home. | High | Person 4 / PET-50 |
| PLC-SR-01 | System requirement | The system shall finalize a placement only when the referenced application satisfies the placement eligibility policy. | High | Person 4 / PET-23 |
| PLC-SR-02 | System requirement | The system shall atomically enforce at most one confirmed placement for each animal. | Critical | Person 4 / PET-24 |
| PLC-SR-03 | System requirement | The system shall permit a pending placement to become confirmed or cancelled and shall reject transitions from either terminal state. | High | Person 4 / PET-26 |
| PLC-SR-04 | System requirement | Before confirming a placement, the system shall require an approved application and completion of the additional pre-placement review by authorized shelter staff. If the review is missing or incomplete, the system shall reject confirmation, explain the reason, and preserve existing placement data. A completed review remains subject to the other placement eligibility and uniqueness rules. | High | [CR-01](requirements-change-log.md#cr-01-pre-placement-review) / PET-21 |
| PLC-SR-05 | System requirement | The system shall require authorized staff to record the pre-placement review outcome as `Cleared` or `Not Cleared` with a non-blank reason. It shall reject a missing outcome or a blank or whitespace-only reason without changing any existing review record. This review gate shall permit confirmation only for a recorded `Cleared` outcome with a reason. Otherwise, the system shall explain why it blocked confirmation and preserve existing placement data. The other eligibility and uniqueness rules still apply. | High | [CR-02](requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) / PET-45 |
| PLC-NFR-01 | Non-functional requirement | In a test of 20 concurrent confirmation attempts for one animal, exactly one attempt shall create a confirmed placement and the stored data shall contain no duplicate confirmed placement. | Critical | Person 4 / PET-25 |

### Animal Record Requirements

**Work reference:** PET-3, PET-4

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| ANM-UR-01 | User requirement | As shelter staff, I want to create and edit animal records so that each animal's name, species, age, and description are kept up to date. | High | Person 1 / PET-3 |
| ANM-UR-02 | User requirement | As an applicant, I want to browse available animals and view their details so that I can choose an animal to apply for. | High | PET-15 use case model / PET-67 MVP / PET-64 / NEW-03 |
| ANM-SR-01 | System requirement | The system shall require a non-blank name, a non-blank species, and an age from 0 to 30 years for every animal record. Leading and trailing whitespace shall be trimmed. If any field is invalid, the system shall reject the request with an error for every invalid field and store nothing. | High | Person 1 / PET-3 |
| ANM-SR-02 | System requirement | When an existing animal record is edited, the system shall keep its Id. It shall reject invalid data without changing the stored record, and it shall reject edits to an unknown Id with a not-found error. | High | Person 1 / PET-3 |
| ANM-SR-03 | System requirement | The system shall support the animal statuses `Available`, `On Hold`, `Adopted`, and `Withdrawn`, and new animals shall start as `Available`. Staff shall be able to make only these transitions: `Available` → `On Hold`/`Withdrawn`, `On Hold` → `Available`/`Withdrawn`, and `Withdrawn` → `Available`. Any other transition, including a transition to the same status, shall be rejected with an error naming both statuses, and the stored status shall not change. Editing an animal's details shall keep its current status. | High | Person 1 / PET-5 |
| ANM-SR-04 | System requirement | The system shall set `Adopted` only through placement finalization, and only from `Available` or `On Hold`. Staff shall not be able to set `Adopted` directly. `Adopted` is terminal, so no transition out of it is allowed. | High | Person 1 / PET-5 |
| ANM-SR-05 | System requirement | The system shall list only `Available` animals to applicants, showing each animal's name, species, age, description, and status and no internal fields. When no animal is available, it shall return an empty list. A request for an unknown animal Id shall return a not-found error. | High | Person 1 / PET-4 |
| ANM-NFR-01 | Non-functional requirement | In the CI test environment seeded with 100 synthetic animal records, at least 95 of 100 sequential requests for the available animal list shall return successfully within 2 seconds each, measured from request to response after one warm-up request. | Medium | PET-67 MVP / PET-64 / NEW-03 |

### Adoption Application Requirements

See the [APP-01 form specification](adoption-application-form.md#form-specification) and [successful applicant scenario](adoption-application-form.md#successful-applicant-scenario) for the W2 implementation.

**Work reference:** PET-9 / REQ-02  
**Source:** PET-8 stakeholder and requirements notes

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| APP-UR-01 | User requirement | As an applicant, I want to submit an application for a selected animal and receive confirmation that it was received. | High | PET-8 / PET-11 |
| APP-UR-02 | User requirement | As a shelter staff member, I want to see each application's status so that I can identify which applications still need review. | High | PET-8 / PET-13 |
| APP-SR-01 | System requirement | The system shall store a valid application for an eligible animal with the initial status `Submitted` and confirm receipt. If validation fails, the system shall display the errors and store no application. | High | PET-8 / PET-10 / PET-11 |
| APP-SR-02 | System requirement | If the same applicant already has a `Submitted` or `Under Review` application for the same animal, the system shall reject the new submission, display a duplicate-application message, and retain the existing application. | High | PET-8 / PET-12 |
| APP-SR-03 | System requirement | The system shall support `Submitted`, `Under Review`, `Approved`, `Rejected`, and `Withdrawn` as application statuses. It shall reject transitions outside the defined workflow and retain the current status. Only authorized shelter staff may approve or reject an application. | High | PET-8 / PET-13 |
| APP-NFR-01 | Non-functional requirement | In the CI test environment, at least 95 of 100 sequential valid submissions for distinct applicant–animal pairs shall return a successful response within 2 seconds each, measured from request to response. | Medium | PET-9 / REQ-02 |

#### Adoption workflow decisions

| ID | Decision | Work item |
|----|----------|-----------|
| OQ-01 | The applicant selects an animal and enters a contact email and adoption reason on the form. All three fields are required. | [PET-10](https://aysegulyildizy.atlassian.net/browse/PET-10) |
| OQ-02 | Only `Submitted` and `Under Review` block a second application for the same applicant and animal under the duplicate rule. | [PET-12](https://aysegulyildizy.atlassian.net/browse/PET-12) |
| OQ-03 | The applicant can withdraw their own application while it is `Submitted` or `Under Review`. | [PET-13](https://aysegulyildizy.atlassian.net/browse/PET-13) |
| OQ-04 | Only `Available` animals accept applications. | [PET-10](https://aysegulyildizy.atlassian.net/browse/PET-10) |

### Authorization Requirements

**Work reference:** PET-17 / AUTH-01  
**Phase:** W2  

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| AUTH-UR-01 | User requirement | As a shelter staff member or administrator, I want protected staff operations to be restricted to authorized roles so that unauthorized applicants or unauthenticated callers cannot perform staff-only actions. | High | PET-17 / AUTH-01 |
| AUTH-SR-01 | System requirement | The system shall represent `Applicant`, `Staff`, and `Admin` roles and enforce role-based access rules on protected operations, rejecting unauthorized requests before state mutations occur. | High | PET-17 / AUTH-01 |
| AUTH-SR-02 | System requirement | The system shall reject attempts by an `Applicant` or unauthenticated/missing role caller to access staff-only operations and preserve existing application and placement state. | High | PET-17 / AUTH-01 |
| AUTH-NFR-01 | Non-functional requirement | Every protected authorization check shall deterministically reject 100% of unauthorized role invocations in unit and integration tests without side effects or partial state changes. | High | PET-17 / AUTH-01 |

#### Scenario: Applicant Blocked from Staff-Only Operation
* **Actor:** `Applicant` (and unauthenticated/anonymous caller)
* **Precondition:** A protected staff-only operation is invoked with a role other than `Staff` or `Admin`.
* **Main Flow:**
  1. Caller invokes a protected staff operation with role `Applicant` (or missing/empty role).
  2. Authorization check evaluates the caller's role against allowed roles (`Staff`, `Admin`).
  3. System denies access and returns an authorization failure result/exception.
  4. No domain state is mutated.

## Requirement Attributes and Verification

| ID | Owner | Status | Rationale | Traceability and dependencies | Verification and acceptance criterion |
| --- | --- | --- | --- | --- | --- |
| PLC-UR-01 | Person 4 | Baseline | Staff need a consistent way to record final adoption. | PLC-SR-01, PLC-SR-02, PLC-SR-03 | Browser scenario. An authorized staff member finalizes an eligible application and sees a confirmed placement for the correct animal. |
| PLC-SR-01 | Person 4 | Baseline | Placement depends on application eligibility. | PLC-UR-01, APP-SR-03, PLC-SR-04 | Service test. An eligible application can be finalized. An ineligible application is rejected and produces no confirmed placement. |
| PLC-SR-02 | Person 4 | Baseline | Each animal can only be placed once. | PLC-UR-01, PLC-SR-01, PLC-NFR-01 | Integration test. Try two confirmations for one animal. At most one confirmed placement is retained. |
| PLC-SR-03 | Person 4 | Baseline | Terminal placement states protect the outcome recorded by staff. | PLC-UR-01, PLC-SR-01 | State transition tests. Pending can become Confirmed or Cancelled. Attempts to change a Confirmed or Cancelled record leave its state intact. |
| PLC-SR-04 | Person 3 (PET-21) | Accepted in simulation; implemented in PET-21 | An explicit pre-placement review supports a consistent final adoption decision. | PLC-SR-01, PLC-SR-02, APP-SR-03, [CR-01](requirements-change-log.md#cr-01-pre-placement-review) | [Eligibility and page integration tests](requirements-traceability-matrix.md#plc-sr-04-pre-placement-review). Confirm that review completion is restricted to authorized staff, that missing or incomplete review blocks confirmation with an explanation, and that a completed review retains other eligibility and uniqueness rules. |
| PLC-SR-05 | Person 2 (PET-45, specification), Person 3 (PET-21, implementation) | Accepted by the team on 2026-12-27; implemented in PET-21 (PR #90) | An explicit outcome and reason distinguish a favorable review from a completed review that blocks placement. | PLC-SR-01, PLC-SR-02, PLC-SR-04, AUTH-SR-01, [CR-02](requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) | [Outcome, validation, and confirmation tests](requirements-traceability-matrix.md#plc-sr-05-review-outcome-and-reason). Verify both outcomes, missing or blank input, access checks, unchanged records after rejection, and the existing eligibility and uniqueness rules. |
| PLC-NFR-01 | Person 4 | Baseline | Concurrent staff actions must preserve single-placement consistency. | PLC-SR-02 | Concurrency test. Start 20 simultaneous valid confirmations for one eligible animal. Exactly one succeeds, and storage contains exactly one confirmed placement for that animal. |
| ANM-UR-01 | Person 1 | Baseline | Review decisions rely on current animal details. | ANM-SR-01, ANM-SR-02 | Staff workflow. Create an animal and change its details. The saved values appear when the same animal is opened again. |
| ANM-UR-02 | Person 1 | Proposed | Applicants need to identify available animals before starting an application. | ANM-SR-03, ANM-NFR-01, APP-UR-01 | Browser scenario. With one Available and one On Hold fixture, the available listing includes the Available animal and opens its details. The On Hold fixture is absent from the available list. |
| ANM-SR-01 | Person 1 | Baseline | Complete and valid records reduce listing errors. | ANM-UR-01 | Boundary and validation tests. Ages 0 and 30 are accepted. Blank names or species and ages outside 0–30 produce errors and no record. Surrounding whitespace is trimmed. |
| ANM-SR-02 | Person 1 | Baseline | Edits must preserve animal identity and stored data on failure. | ANM-UR-01, ANM-SR-01 | Service tests. A valid edit keeps the ID. An invalid edit leaves all stored fields unchanged. An unknown ID returns a not-found outcome. |
| ANM-SR-03 | Person 1 | Baseline | Staff and applicants need consistent availability. | ANM-UR-01, ANM-UR-02, ANM-SR-04 | State transition matrix tests. Check the initial state, each allowed staff transition, all rejected transitions, unchanged state after errors and preserved status after editing details. |
| ANM-SR-04 | Person 1 | Baseline | Only placement finalization should record an animal as adopted. | ANM-SR-03, PLC-SR-01, PLC-SR-03 | State transition tests. Placement permits adoption from Available and On Hold. Direct staff adoption and every transition out of Adopted are rejected. |
| ANM-NFR-01 | Person 1 | Verified | A responsive animal listing lets applicants reach the application workflow without unnecessary delay. | ANM-UR-02 | CI performance test. Seed 100 synthetic animals, use one unmeasured warm-up request, then time 100 sequential list requests. At least 95 return successfully within 2 seconds each. **Measured 2026-12-13 (PET-7):** `AnimalListPerformanceTests` (in-process TestServer, 100 synthetic Available animals, 1 warm-up, 100 sequential `GET /api/animals`) on a local macOS Apple M2 run of the PET-7 branch (base `0f0ce3b`): **100/100 within 2 s – pass**; median 0.15 ms, p95 0.31 ms, max 2.25 ms (three runs: max 2.04–2.46 ms). CI runner (ubuntu-latest, run [49130000759](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49130000759), commit `b0d4265`): **100/100 – pass**; median 0.46 ms, p95 2.29 ms, max 12.31 ms. |
| APP-UR-01 | Person 2 | Baseline | Applicants need confirmation that their request reached the shelter. | APP-SR-01, ANM-UR-02 | Browser scenario. Submit valid details for an eligible animal and observe a receipt with a reference number. |
| APP-UR-02 | Person 2 | Baseline | Staff need to identify applications awaiting review. | APP-SR-03, AUTH-SR-01 | Browser scenario. Seed Submitted and Under Review applications and confirm that staff can distinguish their displayed statuses. |
| APP-SR-01 | Person 2 | Baseline | Validating submissions keeps incomplete or ineligible requests out of review. | APP-UR-01, ANM-SR-03, APP-SR-02 | Form integration tests. Valid data creates one Submitted record and a receipt. Invalid or ineligible data shows clear errors and creates no record. |
| APP-SR-02 | Person 2 | Baseline | Duplicate active requests increase the shelter's review workload. | APP-SR-01, APP-SR-03 | Integration tests. Seed a matching Submitted or Under Review request. A second request is rejected with a duplicate message, and the original is retained. |
| APP-SR-03 | Person 2 | Baseline | State transitions make review progress consistent and traceable. | APP-UR-02, AUTH-SR-01 | State and role checks. Exercise defined transitions, reject unsupported transitions, and verify that only authorized staff can approve or reject. |
| APP-NFR-01 | Person 2 | Baseline | Timely receipts help applicants confirm whether submission succeeded. | APP-SR-01 | CI performance test. Time 100 sequential valid submissions for distinct applicant–animal pairs. At least 95 succeed within 2 seconds each, measured from request to response. |
| AUTH-UR-01 | Person 3 | Baseline | Shelters must restrict staff operations to authorized users. | AUTH-SR-01, AUTH-SR-02 | End-to-end role scenario. An allowed staff role can invoke a protected operation. An applicant or anonymous caller is denied. |
| AUTH-SR-01 | Person 3 | Baseline | A consistent set of roles protects staff operations across the system. | AUTH-UR-01, AUTH-SR-02 | Authorization matrix tests. Exercise Applicant, Staff and Admin for every protected operation. For each denial, confirm that the stored state is unchanged. |
| AUTH-SR-02 | Person 3 | Baseline | A caller without staff privileges must be unable to alter protected records. | AUTH-UR-01, AUTH-SR-01, APP-SR-03, PLC-SR-01 | Integration tests. Call each staff-only operation as Applicant and as anonymous. Both are denied and application and placement data remain unchanged. |
| AUTH-NFR-01 | Person 3 | Baseline | Authorization behavior must be reliable for every protected operation. | AUTH-SR-01, AUTH-SR-02 | Run the unauthorized cases from the protected-operation matrix in unit and integration tests. Verify 100% are denied with zero state changes. |

## Jira alignment

Jira work references identify tasks. SRS requirement IDs identify behavior and remain stable across revisions.

| Jira card | Work reference | SRS coverage or artifact |
| --- | --- | --- |
| [PET-8](https://aysegulyildizy.atlassian.net/browse/PET-8) | REQ-01 | [Stakeholder and requirements discovery](PET-8-stakeholders-and-requirements.md) |
| [PET-9](https://aysegulyildizy.atlassian.net/browse/PET-9) | REQ-02 | Adoption application requirements and `APP-NFR-01` |
| [PET-10](https://aysegulyildizy.atlassian.net/browse/PET-10) | APP-01 | Form validation for `APP-SR-01` and [form specification](adoption-application-form.md#form-specification) |
| [PET-11](https://aysegulyildizy.atlassian.net/browse/PET-11) | APP-02 | `APP-UR-01`, `APP-SR-01`, and the [successful submission scenario](adoption-application-form.md#successful-applicant-scenario) |
| [PET-12](https://aysegulyildizy.atlassian.net/browse/PET-12) | APP-03 | `APP-SR-02` |
| [PET-13](https://aysegulyildizy.atlassian.net/browse/PET-13) | APP-04 | `APP-UR-02`, `APP-SR-03` |
| [PET-14](https://aysegulyildizy.atlassian.net/browse/PET-14) | REQ-03 | [CR-01](requirements-change-log.md#cr-01-pre-placement-review), `PLC-SR-04`, and traceability matrix |
| [PET-45](https://aysegulyildizy.atlassian.net/browse/PET-45) | REQ-04 | [CR-02](requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) and `PLC-SR-05` |
| [PET-46](https://aysegulyildizy.atlassian.net/browse/PET-46) | REQ-05 | Final SRS and [simulated customer decision](customer-approval.md#decision) |

### Usability Non-Functional Requirement (`TST-09` / `NEW-15`)

- **NFR-USA-01 (Staff Review & History Lookup Usability):**
  - **Requirement:** An authorized staff member using the Staff Dashboard and Application History view shall be able to locate a pending adoption application, inspect its prior decision audit trail, and submit a valid decision (`Approved` or `Rejected` with reason) without external assistance.
  - **Measure:** Task completion rate (%) and elapsed time (seconds) from opening the Staff Dashboard to recording a valid decision.
  - **Threshold:** At least **100% task completion** across participants, with an average completion time of **≤ 45 seconds** and **0 critical navigation errors**.
  - **Conditions:** Measured during a moderated short usability check with **3 participants** unfamiliar with the codebase, using a desktop browser (`1280×720` or higher) on seeded sample application data (`>= 5` applications).
    
## Change History

| Revision | Date | Change | Reference |
| --- | --- | --- | --- |
| 0.1 | Baseline | Initial adoption, animal record, authorization, placement and scope requirements. | PET-9, PET-3, PET-5, PET-17, PET-50, PET-67 |
| 0.2 | 2026-12-03 | Added the course template sections, completed requirement attributes, and added the proposed animal browsing requirement and measurable performance target. | PET-64 / NEW-03 |
| 0.3 | 2026-12-04 | Added design and test traceability for the full SRS and recorded the proposed pre-placement review requirement. | [PET-14 / REQ-03, CR-01](requirements-change-log.md#cr-01-pre-placement-review) |
| 0.4 | 2026-12-04 | Recorded the simulated acceptance of CR-01 and aligned the requirement and planned verification with the review outcome. | [PET-14 simulated customer review](requirements-change-log.md#simulated-customer-review) |
| 0.5 | 2026-12-06 | Added proposed PLC-SR-05 for explicit pre-placement review outcomes and reasons. Linked affected design and verification cases. | [PET-45 / REQ-04, CR-02](requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) |
| 1.0 | 2026-12-06 | Published the final course-project requirements baseline, indexed the form specification and scenario, checked Jira alignment, and recorded the simulated customer disposition. | [PET-46 / REQ-05](customer-approval.md) |
| 1.1 | 2026-12-14 | Added measurable usability requirement `NFR-USA-01` and linked the 3-participant usability check record (`docs/usability-evaluation.md`). | [PET-80 / TST-09, NEW-15](https://aysegulyildizy.atlassian.net/browse/PET-80) |
| 1.2 | 2026-12-26 | Recorded the implementation of PLC-SR-04 and PLC-SR-05. The CR-02 status stays Proposed until the team records a decision. | PET-21 / NEW-06 |
| 1.3 | 2026-12-27 | Recorded the team decision to accept CR-02. PLC-SR-05 is no longer Proposed. | [PET-45 / REQ-04, CR-02](requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) |
