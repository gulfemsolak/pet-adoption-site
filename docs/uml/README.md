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
  * **Staff:** Reviewing adoption applications, approving or rejecting applications, recording placement status, and viewing application history.
  * **Admin:** Managing animal records and managing staff roles/permissions alongside oversight of applications.

---

## 2. Initial Domain Class Diagram

![Initial Class Diagram](class-diagram.png)

* **Source file:** `class-diagram.puml`
* **Core Entities & Relationships:**
  * `User` (with roles `APPLICANT`, `STAFF`, `ADMIN`) submits `0..*` `AdoptionApplication` instances and records `0..*` `DecisionRecord` entries.
  * `Animal` (with statuses `AVAILABLE`, `ON_HOLD`, `ADOPTED`, `WITHDRAWN`) can receive `0..*` `AdoptionApplication` instances, while at most one finalized `Placement` (`0..1`) is permitted per animal.
  * `AdoptionApplication` (with statuses `SUBMITTED`, `UNDER_REVIEW`, `APPROVED`, `REJECTED`, `WITHDRAWN`) maintains `0..*` `DecisionRecord` history entries and leads to `0..1` `Placement` (`PENDING`, `CONFIRMED`, `CANCELLED`).
* **Design Note:** Framework and infrastructure classes are intentionally excluded so the diagram remains focused on core domain rules and multiplicities.

---

## 3. Traceability, TDD & Evolution Notes

* **Requirements Alignment:** These initial models establish a shared vocabulary across the team before implementation and align with the SRS baseline (`PET-9`, `NEW-03`) and scope/feasibility definition (`NEW-05`).
* **TDD Applicability:** `PET-15` is a modeling and documentation task; no production code was written in this issue, so Red–Green–Refactor cycles are not applicable here. My documented TDD cycle will be delivered under `PET-17` (Staff and Applicant Authorization) in Week 2.
* **Planned Evolution:** Subsequent diagrams (sequence diagrams in `PET-19` and state diagrams in `PET-20`) will build on these entities, and these models will be updated in Week 3 (`NEW-06`) when the additional pre-placement review step (`PET-21`) is introduced.