# UML Diagrams — Online Pet Adoption Site (`PET-15` / `DES-01`)

**Owner:** Person 3 — Helin Harman  
**Phase:** Week 1 (`w1`)  
**Related Epic:** `PET-37` (Staff approval and roles + UML and architecture)  

---

## 1. Use Case Diagram

![Use Case Diagram](use-case-diagram.png)

* **Source file:** `use-case-diagram.puml`
* **Scope & Roles:** Defines the system boundary for the **Online Pet Adoption System** and models the three core actors agreed for the project: **Applicant**, **Staff**, and **Admin**.
* **Key Flows Represented:**
  * **Applicant:** Browsing available animals, viewing animal details, submitting an adoption application, tracking application status, and withdrawing an application.
  * **Staff:** Reviewing adoption applications, approving or rejecting applications, recording the pre-placement review (`PET-21`), recording placement status, and viewing application history.
  * **Admin:** Managing animal records, managing staff roles/permissions, and recording the pre-placement review (`PET-21`) alongside oversight of applications.
* **Built System:** `Staff` and `Admin` have the same permissions in code (`ProtectedAction.StaffOperation`), so Staff can also manage animal records and Admin can also decide applications and finalize placements. There is no separate page for *Manage Staff & Roles*; see [`architecture.md`](../architecture.md).

---

## 2. Domain Class Diagram

![Domain Class Diagram](class-diagram.png)

* **Source file:** `class-diagram.puml`
* **Core Entities & Relationships:**
  * `User` (with roles `APPLICANT`, `STAFF`, `ADMIN`) submits `0..*` `AdoptionApplication` instances and records `0..*` `DecisionRecord` entries.
  * `Animal` (with statuses `AVAILABLE`, `ON_HOLD`, `ADOPTED`, `WITHDRAWN`) can receive `0..*` `AdoptionApplication` instances, while at most one finalized `Placement` (`0..1`) is permitted per animal.
  * `AdoptionApplication` (with statuses `SUBMITTED`, `UNDER_REVIEW`, `APPROVED`, `REJECTED`, `WITHDRAWN`) maintains `0..*` `DecisionRecord` history entries and leads to `0..1` `Placement` (`PENDING`, `CONFIRMED`, `CANCELLED`).
  * `AdoptionApplication` has `0..1` latest `PrePlacementReviewRecord` (outcome `CLEARED` or `NOT_CLEARED`, with a reason). A new review replaces the earlier one.
* **Design Note:** Framework and infrastructure classes are intentionally excluded so the diagram remains focused on core domain rules and multiplicities.

---

## 3. Traceability, TDD & Evolution Notes

* **Requirements Alignment:** The initial models established a shared vocabulary across the team before implementation and aligned with the SRS baseline (`PET-9`, `NEW-03`) and scope/feasibility definition (`NEW-05`).
* **TDD Applicability:** `PET-15` is a modeling and documentation task; no production code was written in this issue, so Red–Green–Refactor cycles are not applicable here. The Person 3 TDD cycles are recorded under `PET-17` and `PET-21` in [`tdd-evidence.md`](../tdd-evidence.md).
* **Related Diagrams:** The [sequence diagrams](sequence-diagram.md) (`PET-19`) and [state diagrams](state-diagrams.md) (`PET-20`) build on these entities.
* **Update for `PET-21` (2026-12-27):** The use case diagram adds *Record Pre-Placement Review* for Staff and Admin. The class diagram adds `PrePlacementReviewRecord` and `PrePlacementReviewOutcome`. A placement can be confirmed only when the application is approved and its latest review is Cleared with a reason (`PLC-SR-04`, `PLC-SR-05`).
* **Images:** The PNG files are rendered from the `.puml` files with PlantUML (`-tpng -Sdpi=150`). Render them again after changing a source file.
