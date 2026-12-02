# System Architecture — Online Pet Adoption Site (`PET-16` / `DES-02`)

**Owner:** Person 3 — Helin Harman  
**Phase:** Week 1 (`w1`)  
**Related Epic:** `PET-37` (Staff approval and roles + UML and architecture)  

## 1. Responsibilities and Interfaces
* **Presentation / UI Layer:** Web pages for browsing animals, submitting applications, staff review/approval with required reason, placement finalization, and staff dashboard/history view using synthetic data only.
* **Application & Domain Rules Layer:** Enforces validation rules, role-based access (`Applicant`, `Staff`, `Admin`), application/animal/placement status transitions, single confirmed placement per animal, and append-only decision history.
* **Persistence & Seed/Reset Layer:** Stores domain entities and audit history, supports synthetic seed data at startup, and provides a repeatable reset procedure.
* **Interfaces & External/CI Boundaries:** Exposes internal application/API operations to the UI/tests, connects to the relational/local data store, and runs automated build/test/packaging checks in CI outside runtime traffic. Out-of-scope external services (payment gateways, identity providers, physical devices) are simulated or excluded.

## 2. Key Architectural Decisions and Trade-offs
* **Decision 1 — Relational Persistence with Controlled Seed/Reset vs. Pure In-Memory Storage:**
  * *Chosen:* Structured relational/local persistence with deterministic synthetic seed data and a reset command.
  * *Trade-off:* Adds schema/setup and reset effort compared to pure in-memory storage, but preserves state across restarts/containers and supports integration, history, and rollback verification.
* **Decision 2 — Layered Web + Domain Service Architecture vs. Logic Inside UI Controllers:**
  * *Chosen:* Separate domain/rule services from UI/controller handlers.
  * *Trade-off:* Requires slightly more initial wiring, but keeps business rules (authorization, status transitions, duplicate/placement checks) testable via unit/TDD and integration tests without coupling to UI markup.

## 3. External Dependencies and Licenses
*(Update exact package names and versions to match your repository manifest before merging.)*
* **Backend / Web Framework & Test Runner:** MIT / Apache-2.0 licensed standard framework and unit/integration test packages used by the project stack.
* **Container & CI Tooling:** Docker / GitHub Actions workflow definitions in repository (project configuration; no proprietary runtime SDK required).
* **Synthetic Test / Seed Data:** Project-authored fake records only (no third-party personal data).

## 4. Evolution Notes
* This initial architecture document aligns with the Week 1 diagrams (`PET-15`) and scope (`NEW-05`), will be updated when the pre-placement review change (`PET-21` / `NEW-06`) is applied, and will be summarized in the final report architecture section (`PET-48`).