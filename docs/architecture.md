# System Architecture — Online Pet Adoption Site (`DES-05` / `PET-48`)
 
**Work References:** `DES-05` / `PET-48` (evolving baseline `PET-16` / `DES-02`)  

## 1. Architectural Overview & Technology Stack
The Online Pet Adoption Site is structured as a layered **C# / .NET 10** web application separating presentation and HTTP endpoints (`PetAdoption.Api`), core domain models and business rules (`PetAdoption.Core`), and automated verification suites (`PetAdoption.Tests`). The runtime stack uses **ASP.NET Core Razor Pages** and minimal endpoint routing for the web interface, **SQLite** and repository/store abstractions for persistence, **xUnit** for automated unit, integration, concurrency, and acceptance testing, and **Docker** (`Dockerfile`, `compose.yaml`) alongside **GitHub Actions** (`.github/workflows/ci.yml`) for reproducible builds and continuous integration.

### Responsibilities and Interfaces
* **Presentation / UI & Endpoint Layer (`PetAdoption.Api`):** ASP.NET Core Razor Pages (`Pages/Animals`, `Pages/Applications`, `Pages/Placements`, `Pages/Dashboard`) and HTTP endpoint extensions (`Animals/*`, `Placement/*`) for browsing available animals, submitting applications, staff review/approval with a required reason, placement finalization (`/Placements/Finalize`), and operational summary views using synthetic data only.
* **Application & Domain Rules Layer (`PetAdoption.Core`):** Enforces domain validation, role-based access (`Applicant`, `Staff`, `Admin`), application/animal/placement status transitions, single confirmed placement per animal (`PLC-SR-02`), placement eligibility policy evaluation (`ApprovedApplicationEligibilityPolicy`), and append-only decision/audit history (`ApplicationHistoryAudit`).
* **Persistence & Store Layer (`PetAdoption.Core` + `PetAdoption.Api`):** Combines `PetAdoption.Core` repository/store abstractions (`IAnimalRepository`, `IApplicationStore`, `IApplicationDecisionStore`, `IPlacementRepository`) and in-memory implementations with `PetAdoption.Api` persistence components (`SqliteApplicationStore`, `ApplicationDecisionStatusStore`, `ApplicationReceiptAccess`) using synthetic seed data and repeatable test fixtures.
* **Interfaces, Test & CI Boundaries (`PetAdoption.Tests`, Docker, GitHub Actions):** Exposes internal application/API operations to Razor Pages, HTTP endpoints, and automated xUnit test suites, while executing automated build, test, and container checks in Docker and GitHub Actions outside runtime user traffic. External systems (payment gateways, identity providers, physical shelter hardware/scanners, and external SMS/email gateways) remain out of scope or simulated.

### Key Architectural Decisions and Trade-offs
* **Decision 1 — Layered Domain & Policy Isolation vs. UI-Coupled Logic:**
  * *Chosen:* Separate domain services, state rules, and eligibility policies (`PetAdoption.Core`) from Razor Pages and HTTP endpoint handlers (`PetAdoption.Api`).
  * *Trade-off:* Requires explicit dependency injection wiring in `Program.cs` and service extensions, but keeps authorization, status transitions, duplicate checks, and placement rules unit-testable via xUnit without coupling business logic to UI markup.
* **Decision 2 — Repository/Store Abstractions with Local Persistence vs. Pure In-Memory Storage:**
  * *Chosen:* Pair repository/store interfaces with local SQLite persistence for application records (`SqliteApplicationStore`) alongside deterministic synthetic seed/test fixtures.
  * *Trade-off:* Adds schema, store wiring, and reset/fixture setup compared to pure in-memory storage, while enabling state durability across restarts/containers and supporting integration, audit, and concurrency verification.

### External Dependencies and Licenses
* **Runtime, Web & Test Stack:** C# / .NET 10, ASP.NET Core (Razor Pages & Minimal/Endpoint routing), SQLite, and xUnit under standard open-source/permissive licenses used by the project stack.
* **Container & CI Tooling:** Docker (`Dockerfile`, `compose.yaml`) and GitHub Actions (`.github/workflows/ci.yml`) for automated build, test, and packaging verification.
* **Synthetic Seed & Test Data:** Project-authored synthetic records only (no third-party personal data).

---

## 2. Components and Responsibilities

### `PetAdoption.Api` (Presentation, Endpoints & Infrastructure)
* **Animal Pages & Endpoints (`Pages/Animals/*`, `Animals/*`):** Renders public animal browsing (`Index`, `Details`) and staff/admin animal management (`Create`, `Edit`), supported by `AnimalEndpointRouteBuilderExtensions`, `AnimalServiceCollectionExtensions`, and `AnimalSeedData`.
* **Application Pages & Stores (`Pages/Applications/*`, `Applications/*`):** Handles application submission (`Submit`), confirmation/receipt viewing (`Confirmation`, `ApplicationReceiptAccess`), applicant status tracking (`Status`), staff sign-in (`StaffSignIn`), and staff application review (`Review`), backed by `SqliteApplicationStore` and `ApplicationDecisionStatusStore`.
* **Placement Pages & Endpoints (`Pages/Placements/Finalize`, `Placement/*`):** Provides the staff placement finalization UI and HTTP endpoints (`PlacementEndpointRouteBuilderExtensions`, `PlacementServiceCollectionExtensions`) wired to core placement services and eligibility policies.
* **Dashboard & Application Composition (`Pages/Dashboard`, `Program.cs`):** Provides operational summary views and configures dependency injection, middleware, and endpoint routing.

### `PetAdoption.Core` (Domain Models, Rules, Policies & Authorization)
* **Animals (`PetAdoption.Core/Animals`):** Defines `Animal`, `AnimalStatus` (`Available`, `OnHold`, `Adopted`, `Withdrawn`), `AnimalStatusTransitions`, `AnimalService`, `IAnimalRepository` / `InMemoryAnimalRepository`, and `IAnimalAdoptionRecorder` to enforce field validation and valid availability transitions.
* **Applications (`PetAdoption.Core/Applications`):** Defines `AdoptionApplication`, `ApplicationStatus` (`Submitted`, `UnderReview`, `Approved`, `Rejected`, `Withdrawn`), `ApplicationWorkflow`, and `IApplicationStore` to govern application lifecycle rules and duplicate-application prevention.
* **Decisions & Audit (`PetAdoption.Core/Decisions`, `PetAdoption.Core/Audit`):** Implements `ApplicationService`, `DecisionRecord`, `DecisionOutcome`, `IApplicationDecisionStore` / `InMemoryApplicationDecisionStore`, and `ApplicationHistoryAudit` to record reasoned staff decisions and maintain an append-only history log.
* **Authorization (`PetAdoption.Core/Authorization`):** Implements `AuthorizationService`, `Role` (`Applicant`, `Staff`, `Admin`), and `ProtectedAction` to block unauthorized callers prior to state mutations.
* **Placement (`PetAdoption.Core/Placement`):** Implements `PlacementRecord`, `PlacementStatus` (`Pending`, `Confirmed`, `Cancelled`), `PlacementFinalizationService`, `IPlacementEligibilityPolicy`, `ApprovedApplicationEligibilityPolicy`, and `IPlacementRepository` / `InMemoryPlacementRepository` to enforce placement eligibility, terminal state integrity, and single-confirmed-placement uniqueness per animal.

### `PetAdoption.Tests` (Automated Verification)
* Organizes xUnit test suites across `Acceptance`, `Animals`, `Applications`, `Authorization`, `Decisions`, `Layout`, and `Placement`/`Placements` to verify state transition matrices, role boundaries, form validation, API/UI workflows, and 20-thread concurrent placement finalization (`ConcurrentPlacementFinalizationTests`).

---

## 3. Main Application Flows

1. **Animal Listing & Management Flow:** Applicants query available animals via `Pages/Animals/Index` and `Pages/Animals/Details` (filtering out non-available statuses). Authorized `Staff` or `Admin` users create and update records via `Pages/Animals/Create` and `Pages/Animals/Edit`, delegated to `AnimalService` and `AnimalStatusTransitions`. Direct transition to `Adopted` by staff is blocked; `Adopted` is reserved for placement finalization.
2. **Application Submission & Tracking Flow:** Applicants submit an adoption request via `Pages/Applications/Submit`. `SqliteApplicationStore` and `ApplicationWorkflow` validate required fields, verify animal availability, reject duplicate active applications (`Submitted` or `Under Review`) for the same applicant–animal pair, persist the record as `Submitted`, and expose receipt/status tracking via `Confirmation`, `Status`, and `ApplicationReceiptAccess` (including applicant withdrawal while non-terminal).
3. **Staff Review & Reasoned Decision Flow:** Staff/Admin users access `Pages/Applications/Review` after authorization checks (`AuthorizationService`, `ProtectedAction`). Reviewers submit `Approved` or `Rejected` decisions with a mandatory non-blank reason through `ApplicationService`, updating status stores and appending an audit entry in `ApplicationHistoryAudit`. Unauthorized roles (`Applicant` or unauthenticated callers) and blank reasons are rejected without mutating state.
4. **Placement Finalization Flow:** Authorized staff initiate placement confirmation via `Pages/Placements/Finalize` or the placement API endpoint. `PlacementFinalizationService` evaluates `IPlacementEligibilityPolicy` (`ApprovedApplicationEligibilityPolicy`), transitions a `PlacementRecord` from `Pending` to `Confirmed`, and atomically enforces at most one confirmed placement per animal via `IPlacementRepository.TryAddConfirmedAsync` (throwing `DuplicateConfirmedPlacementException` on conflicting attempts).

---

## 4. Alignment with UML Design Artifacts (`docs/uml/`)
The implemented architecture traces directly to the four UML models maintained in `docs/uml/`, with deliberate structural refinements made during implementation:

* **Use-Case Diagram (`docs/uml/use-case-diagram.puml`):** Maps `Applicant`, `Staff`, and `Admin` actors to browsing (`UC1`–`UC2`), application submission/tracking/withdrawal (`UC3`–`UC5`), staff review/decision (`UC6`–`UC7`), placement recording (`UC8`), history viewing (`UC9`), and animal management (`UC10`). In the built system, `UC11` (*Manage Staff & Roles*) is realized through role-based authorization rules (`AuthorizationService`, `StaffSignIn`) rather than a standalone user-administration UI.
* **Class Diagram (`docs/uml/class-diagram.puml`):** Matches the core domain enums (`Role`, `AnimalStatus`, `ApplicationStatus`, `PlacementStatus`) and entities (`Animal`, `AdoptionApplication`, `DecisionRecord`, `PlacementRecord`). In code, the conceptual `User` class is replaced by role-based authorization checks (`Role`, `ProtectedAction`), and persistence is split across dedicated repository/store abstractions rather than a single entity graph.
* **Sequence Diagrams (`docs/uml/sequence-diagram.md`, `PET-19` / `DES-03`):** Accurately captures the normal and error/unauthorized review flows across UI, `AuthorizationService`, and decision services (rejecting `Applicant` callers and blank reasons). While the diagram abstracts persistence as a single `ApplicationRepository`, the built codebase separates application persistence (`SqliteApplicationStore`) from decision history (`InMemoryApplicationDecisionStore`, `ApplicationDecisionStatusStore`) and adds dedicated placement finalization sequences (`PlacementFinalizationService`).
* **State Diagrams (`docs/uml/state-diagrams.md`, `PET-20` / `DES-04`):** Mirrors the implemented lifecycle rules in `ApplicationWorkflow`, `PlacementRecord`, and `AnimalStatusTransitions`—specifically enforcing terminal states (`Approved`, `Rejected`, `Withdrawn` for applications; `Confirmed`, `Cancelled` for placements; `Adopted` for animals) and restricting `Adopted` transitions to placement confirmation.

---

## 5. Architectural Change Challenge: Pre-Placement Review (`CR-01` / `CR-02`)
* **Nature of the Change Challenge:** During requirements evolution, `CR-01` (`PET-14` / `PLC-SR-04`) introduced a mandatory pre-placement staff review before a placement can be confirmed, and `CR-02` (`PET-45` / `PLC-SR-05`) refined this gate by requiring an explicit review outcome (`Cleared` or `Not Cleared`) accompanied by a non-blank reason—blocking placement confirmation unless a `Cleared` review record exists.
* **Architectural Design Point & Extension Strategy:** The architecture anticipated eligibility rule evolution by isolating placement checks behind the `IPlacementEligibilityPolicy` interface (`ApprovedApplicationEligibilityPolicy`), decoupling `PlacementFinalizationService` and UI/API endpoints from specific policy rules. Integrating `CR-01` and `CR-02` requires extending the domain/store layer with a pre-placement review record (validating `Staff`/`Admin` authorization, `Cleared`/`Not Cleared` outcome, and non-blank reason while preserving existing records on failure) and updating `ApprovedApplicationEligibilityPolicy` to require both `DecisionOutcome.Approved` and a `Cleared` pre-placement review.
* **Implementation (`PET-21`):** `PrePlacementReviewService` checks the `Staff`/`Admin` role, the outcome, and the reason before it saves a `PrePlacementReviewRecord` through `IPrePlacementReviewStore`; a rejected request leaves the earlier record unchanged. `ApprovedApplicationEligibilityPolicy` now requires both `DecisionOutcome.Approved` and a `Cleared` review with a reason, and returns a `PlacementBlockReason` that the placement page and API turn into an explanation (`review_required`, `review_not_cleared`). Staff record the review on the Application status page, and it is added to the Application History.
* **Limits:** `InMemoryPrePlacementReviewStore` keeps reviews in memory, like decisions and placements, so they are lost on restart. The review is a separate record, not the `UnderReview` placement state drawn in `PET-69`; `PlacementStatus` stays `Pending`, `Confirmed`, `Cancelled`. `CR-02` is implemented but still marked Proposed until the team records a decision.
