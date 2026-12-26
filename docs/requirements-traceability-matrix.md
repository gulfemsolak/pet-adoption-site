# Requirements Traceability Matrix

- **Work references** PET-14 / REQ-03, Week 3, PET-45 / REQ-04, Week 4, and PET-46 / REQ-05, Week 5
- **Source** [SRS revision 1.0](SRS.md#requirements) and [Jira alignment](SRS.md#jira-alignment)
- **Change records** [CR-01](requirements-change-log.md#cr-01-pre-placement-review) and [CR-02](requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason)

Each row identifies the design and verification evidence for one SRS requirement. Coverage describes what the linked checks exercise. Release approval and test results are tracked separately in [TDD evidence](tdd-evidence.md) and the linked PRs.

## Placement

| Requirement | Design | Verification or evidence | Coverage |
| --- | --- | --- | --- |
| PLC-UR-01 | [Placement form and scenario](placement-specification.md) | [Finalize page tests](../tests/PetAdoption.Tests/Placements/FinalizePageTests.cs), [successful finalization API test](../tests/PetAdoption.Tests/Placement/PlacementApiTests.cs), and [PET-78 happy-path acceptance](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs) | Page rendering, API success, and full apply→review→approve→place acceptance covered. |
| PLC-SR-01 | [Eligibility precondition](placement-specification.md#form-based-specification) | [Approval eligibility tests](../tests/PetAdoption.Tests/Placement/ApprovedApplicationEligibilityTests.cs), [placement API tests](../tests/PetAdoption.Tests/Placement/PlacementApiTests.cs), and [PET-78 acceptance](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs) | Baseline approval gate covered end-to-end. CR-01 adds a separate gate under PLC-SR-04. |
| PLC-SR-02 | [Conflicting placement scenario](placement-specification.md#scenario-conflicting-second-placement) | [Duplicate placement service tests](../tests/PetAdoption.Tests/Placement/PlacementFinalizationServiceTests.cs), [concurrent finalization tests](../tests/PetAdoption.Tests/Placement/ConcurrentPlacementFinalizationTests.cs), and [PET-78 competing acceptance](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs) | Uniqueness covered in-memory and via the competing acceptance scenario. |
| PLC-SR-03 | [Placement state diagram](uml/state-diagrams.md#2-placement-state-diagram) | [Placement state tests](../tests/PetAdoption.Tests/Placement/PlacementStateTransitionTests.cs) | Covers confirmation from Pending and selected terminal-state rejections. |
| PLC-SR-04 | [Simulated review decision](requirements-change-log.md#simulated-customer-review) and [eligibility ownership](placement-specification.md#ownership-boundaries) | [Review rule tests](../tests/PetAdoption.Tests/Placement/PrePlacementReviewTests.cs), [review page and API tests](../tests/PetAdoption.Tests/Placements/PrePlacementReviewPageTests.cs), and the [review cases](#plc-sr-04-pre-placement-review) | Accepted in simulation and implemented in PET-21. Staff-only recording, blocked confirmation with an explanation, and the remaining approval and uniqueness rules covered. |
| PLC-SR-05 | [Outcome and reason change](requirements-change-log.md#requirement-change), [placement form](placement-specification.md#form-based-specification), and [eligibility policy](../src/PetAdoption.Core/Placement/ApprovedApplicationEligibilityPolicy.cs) | [Review rule tests](../tests/PetAdoption.Tests/Placement/PrePlacementReviewTests.cs) and [review page and API tests](../tests/PetAdoption.Tests/Placements/PrePlacementReviewPageTests.cs) for the [outcome and reason cases](#plc-sr-05-review-outcome-and-reason) | Proposed under CR-02 and implemented in PET-21; no team decision recorded yet. Cases CR-02-T01 to CR-02-T05 covered. |
| PLC-NFR-01 | [Atomic uniqueness in the placement specification](placement-specification.md#current-persistence-limitation) | [20-attempt concurrency test](../tests/PetAdoption.Tests/Placement/ConcurrentPlacementFinalizationTests.cs) and [concurrent API test](../tests/PetAdoption.Tests/Placement/PlacementApiTests.cs) | Twenty attempts against one animal covered. |

## Animal records

| Requirement | Design | Verification or evidence | Coverage |
| --- | --- | --- | --- |
| ANM-UR-01 | [Animal service](../src/PetAdoption.Core/Animals/AnimalService.cs), [staff use cases](uml/use-case-diagram.puml), and [animal create/edit pages](../src/PetAdoption.Api/Pages/Animals) | [Animal create and edit tests](../tests/PetAdoption.Tests/Animals/AnimalServiceTests.cs) and [animal page tests](../tests/PetAdoption.Tests/Animals/AnimalPagesTests.cs) | Domain workflow and staff-only create/edit pages covered (sign-in redirect, valid create, edit keeps status). |
| ANM-UR-02 | [Applicant browsing use case](uml/use-case-diagram.puml), [animal availability diagram](uml/state-diagrams.md#3-animal-status-state-diagram), and [animal API endpoints](../src/PetAdoption.Api/Animals/AnimalEndpointRouteBuilderExtensions.cs) | [Animal API integration tests](../tests/PetAdoption.Tests/Animals/AnimalApiTests.cs) and [animal page tests](../tests/PetAdoption.Tests/Animals/AnimalPagesTests.cs) | API listing and detail covered by PET-4. List page (name, species, status badge, empty state), details page and friendly 404 covered by PET-61. |
| ANM-SR-01 | [Animal service validation](../src/PetAdoption.Core/Animals/AnimalService.cs) | [Required fields, age limits and validation tests](../tests/PetAdoption.Tests/Animals/AnimalServiceTests.cs) and [animal page tests](../tests/PetAdoption.Tests/Animals/AnimalPagesTests.cs) | Domain validation covered. The add form shows service validation errors per field and stores nothing (PET-61). |
| ANM-SR-02 | [Animal update service](../src/PetAdoption.Core/Animals/AnimalService.cs) | [Update, invalid input and missing record tests](../tests/PetAdoption.Tests/Animals/AnimalServiceTests.cs) | ID, validation and missing-record behavior covered. |
| ANM-SR-03 | [Animal state diagram](uml/state-diagrams.md#3-animal-status-state-diagram) | [Animal status transition tests](../tests/PetAdoption.Tests/Animals/AnimalStatusTransitionTests.cs) | Initial status, transitions and preservation after edits covered. |
| ANM-SR-04 | [Adoption status rules](uml/state-diagrams.md#3-animal-status-state-diagram) | [Animal adoption transition tests](../tests/PetAdoption.Tests/Animals/AnimalStatusTransitionTests.cs) | Domain adoption and terminal-state rules covered. |
| ANM-SR-05 | [Animal query service](../src/PetAdoption.Core/Animals/AnimalService.cs), [public animal response](../src/PetAdoption.Api/Animals/AnimalResponse.cs), and [animal API endpoints](../src/PetAdoption.Api/Animals/AnimalEndpointRouteBuilderExtensions.cs) | [Animal query tests](../tests/PetAdoption.Tests/Animals/AnimalQueryTests.cs) and [animal API integration tests](../tests/PetAdoption.Tests/Animals/AnimalApiTests.cs) | Available-only listing, empty list, public fields only, and unknown Id (404) covered. |
| ANM-NFR-01 | [Applicant interface](SRS.md#interfaces) and [architecture](architecture.md#1-responsibilities-and-interfaces) | [`AnimalListPerformanceTests.AnimalList_With100Animals_95Of100RequestsSucceedWithin2Seconds`](../tests/PetAdoption.Tests/Animals/AnimalListPerformanceTests.cs) (`Category=NFR`) | **Pass** (2026-12-13, PET-7): 100/100 within 2 s; median 0.15 ms, p95 0.31 ms, max 2.25 ms (local, in-process); CI runner 100/100, median 0.46 ms, p95 2.29 ms, max 12.31 ms (run 49130000759). |

## Adoption applications

| Requirement | Design | Verification or evidence | Coverage |
| --- | --- | --- | --- |
| APP-UR-01 | [Applicant submission scenario](adoption-application-form.md#successful-applicant-scenario) | [Receipt and refresh test](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs) and [PET-78 acceptance](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs) | Successful form submission, confirmation, and end-to-end placement path covered. |
| APP-UR-02 | [Staff review sequence](uml/sequence-diagram.md) and [PET-13 status design](https://github.com/gulfemsolak/pet-adoption-site/blob/8062b694ad73808308753baeaebc8681ad403352/docs/application-status-workflow.md) | [PET-13 workflow page tests](https://github.com/gulfemsolak/pet-adoption-site/blob/8062b694ad73808308753baeaebc8681ad403352/tests/PetAdoption.Tests/Applications/ApplicationWorkflowPageTests.cs) | Staff queue, sign-in and status display evidence in [PET-13 PR #31](https://github.com/gulfemsolak/pet-adoption-site/pull/31). |
| APP-SR-01 | [Form specification](adoption-application-form.md#form-specification) | [Form validation, submission and restart tests](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs) | Valid and invalid submissions, initial status, and persistence covered. |
| APP-SR-02 | [Duplicate submission rule](adoption-application-form.md#form-specification) | [Duplicate and concurrent submission tests](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs) | Active statuses, original-record preservation and concurrent attempts covered. |
| APP-SR-03 | [Application state diagram](uml/state-diagrams.md#1-adoption-application-state-diagram) and [decision authorization table](auth/application-decision-authorization.md) | [PET-13 transition and roles tests](../tests/PetAdoption.Tests/Applications/ApplicationWorkflowPageTests.cs) and [PET-78 acceptance](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs) | Transition matrix, denied actions, and apply→review→approve acceptance covered. |
| APP-NFR-01 | [Submission form and persistence](adoption-application-form.md#form-specification) | [Planned submission performance check](#app-nfr-01-submission-performance) | Timing run pending. |

## Authorization

| Requirement | Design | Verification or evidence | Coverage |
| --- | --- | --- | --- |
| AUTH-UR-01 | [Authorization scenario](SRS.md#scenario-applicant-blocked-from-staff-only-operation) and [decision permissions](auth/application-decision-authorization.md) | [Authorization tests](../tests/PetAdoption.Tests/Authorization/AuthorizationTests.cs), [PET-13 staff sign-in cases](../tests/PetAdoption.Tests/Applications/ApplicationWorkflowPageTests.cs), and [PET-78 unauthorized acceptance](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs) | Role rules, workflow denials, and acceptance denial covered. |
| AUTH-SR-01 | [Protected-operation roles](../src/PetAdoption.Core/Authorization/AuthorizationService.cs) and [authorization decision table](auth/application-decision-authorization.md) | [Role matrix tests](../tests/PetAdoption.Tests/Authorization/AuthorizationTests.cs) and [decision role tests](../tests/PetAdoption.Tests/Decisions/ApplicationDecisionTest.cs) | Role service and decision checks covered. Full operation-level verification remains open. |
| AUTH-SR-02 | [Unauthorized caller scenario](SRS.md#scenario-applicant-blocked-from-staff-only-operation) | [Decision denials](../tests/PetAdoption.Tests/Decisions/ApplicationDecisionTest.cs), [PET-13 protected application actions](../tests/PetAdoption.Tests/Applications/ApplicationWorkflowPageTests.cs), and [PET-78 unauthorized acceptance](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs) | Applicant approve denial leaves status Submitted; broader entry-point coverage still open. |
| AUTH-NFR-01 | [Authorization decision table](auth/application-decision-authorization.md) | [Planned complete authorization check](#auth-nfr-01-authorization-coverage) | Complete 100% denial measurement pending. |

## Verification cases

### PLC-SR-04 pre-placement review

Automated in PET-21.

1. Verify that authorized shelter staff can record completion and unauthorized actors cannot.
2. Submit confirmation for otherwise eligible applications with missing and incomplete reviews. Verify rejection, an explanation, and unchanged placement data.
3. Submit confirmation for an approved application with a completed review and verify success. Repeat for an application without approval and for an animal that already has a confirmed placement. Both attempts must be refused.

### PLC-SR-05 review outcome and reason

Automated in PET-21; the test comments name the case IDs.

| Case | Scenario | Expected result |
| --- | --- | --- |
| CR-02-T01 | Authorized staff records each valid outcome with a reason. | The outcome and reason are stored together. |
| CR-02-T02 | Authorized staff submits a missing outcome or a missing, empty, or whitespace-only reason. | The request is rejected with a validation message. Any previous review record is retained. |
| CR-02-T03 | An applicant or unauthenticated caller tries to record a review outcome. | The request is denied and the review record is preserved. |
| CR-02-T04 | Confirm an otherwise eligible placement with a missing review, a review missing its reason, or a `Not Cleared` outcome. | Confirmation is rejected with an explanation. No new confirmed placement is created and existing placement data is preserved. |
| CR-02-T05 | Confirm a placement with an approved application and a `Cleared` review with a reason. Repeat with application approval missing and with a previously placed animal. | Only the fully eligible case succeeds. The approval and uniqueness rules still block the other cases. |

### ANM-NFR-01 animal-list performance

Seed 100 synthetic animal records in CI. After one warm-up, time 100 sequential listing requests. At least 95 must succeed within 2 seconds.

Implemented in PET-7 as [`AnimalListPerformanceTests`](../tests/PetAdoption.Tests/Animals/AnimalListPerformanceTests.cs) (`[Trait("Category", "NFR")]`, runs in every CI `build-test`; run alone with `dotnet test --filter Category=NFR --logger "console;verbosity=detailed"`). The test hosts the API in-process (TestServer), so the times exclude network latency. Result on 2026-12-13: 100/100 within 2 s, median 0.15 ms, p95 0.31 ms, max 2.25 ms — **pass**. On the CI runner (run [49130000759](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49130000759), commit `b0d4265`): 100/100, median 0.46 ms, p95 2.29 ms, max 12.31 ms — **pass**.

### APP-NFR-01 submission performance

Run 100 sequential valid submissions for distinct applicant and animal pairs in CI. Measure request-to-response time, including persistence. At least 95 must succeed within 2 seconds.

### AUTH-NFR-01 authorization coverage

Enumerate every protected operation and run its unauthorized role cases in unit and integration tests. Verify that every invocation is denied and the state before and after the attempted operation matches.
