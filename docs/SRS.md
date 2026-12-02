# Software Requirements Specification

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| PLC-UR-01 | User requirement | As authorized shelter staff, I want to finalize an eligible adoption placement so that the animal can be recorded as placed in its new home. | High | Person 4 / PET-50 |
| PLC-SR-01 | System requirement | The system shall finalize a placement only when the referenced application satisfies the placement eligibility policy. | High | Person 4 / PET-23 |
| PLC-SR-02 | System requirement | The system shall atomically enforce at most one confirmed placement for each animal. | Critical | Person 4 / PET-24 |
| PLC-SR-03 | System requirement | The system shall permit a pending placement to become confirmed or cancelled and shall reject transitions from either terminal state. | High | Person 4 / PET-26 |
| PLC-NFR-01 | Non-functional requirement | In a test of 20 concurrent confirmation attempts for one animal, exactly one attempt shall create a confirmed placement and the stored data shall contain no duplicate confirmed placement. | Critical | Person 4 / PET-25 |

## Adoption Application Requirements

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

### Open Decisions

| ID | Question | Follow-up |
|----|----------|-----------|
| OQ-01 | Which form fields are mandatory, and can contact details be reused from the applicant's profile? | PET-10 |
| OQ-02 | Can an applicant reapply after rejection or withdrawal? Should an `Approved` application block a new submission while placement is pending? | PET-12 |
| OQ-03 | At which stages can an applicant withdraw an application? | PET-13 |
| OQ-04 | Can applicants submit an application for an animal marked `On Hold`? | PET-10 |

## Scope and Feasibility

**Work reference:** PET-67 / DES-06  
**Owner:** Person 3 — Helin Harman  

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