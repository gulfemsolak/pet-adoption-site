# PET-19 / DES-03 — Application and Placement Review Sequence Diagrams

**Phase:** W3  
**Work References:** `PET-19` / `DES-03`, `PET-69` / `NEW-06`

## 1. Normal Application Review and Decision Flow

```mermaid
sequenceDiagram
    autonumber
    actor Reviewer as Staff / Admin
    participant UI as Web / Client UI
    participant Auth as AuthorizationService
    participant AppSvc as ApplicationDecisionService
    participant Repo as ApplicationRepository

    Reviewer->>UI: Open application (status: Submitted / Under Review)
    UI->>Auth: Authorize(actorRole, StaffOperation)
    Auth-->>UI: Authorized (Staff or Admin)

    Reviewer->>UI: Start review or submit decision (Approved/Rejected + reason)
    UI->>AppSvc: Decide(applicationId, actorRole, outcome, reason)
    AppSvc->>Auth: VerifyStaffOperation(actorRole)
    Auth-->>AppSvc: Allowed

    alt Valid reason provided & application not in terminal state
        AppSvc->>Repo: LoadApplication(applicationId)
        Repo-->>AppSvc: Application (Submitted / Under Review)
        AppSvc->>Repo: UpdateStateAndRecordDecision(applicationId, outcome, reason, Reviewer)
        Repo-->>AppSvc: Saved (Approved or Rejected)
        AppSvc-->>UI: DecisionOutcome.Success(DecisionRecord)
        UI-->>Reviewer: Show updated status and recorded decision reason
    else Missing/blank reason or terminal state
        AppSvc-->>UI: DecisionOutcome.Failure(validationError)
        UI-->>Reviewer: Show validation error and keep current state
    end
```

## 2. Error / Unauthorized Access Flow (Applicant Attempt or Missing Reason)

```mermaid
sequenceDiagram
    autonumber
    actor Applicant as Applicant
    actor Reviewer as Staff / Admin
    participant UI as Web / Client UI
    participant Auth as AuthorizationService
    participant AppSvc as ApplicationDecisionService
    participant Repo as ApplicationRepository

    Applicant->>UI: Attempt approve/reject on application
    UI->>AppSvc: Decide(applicationId, Applicant, Approved, reason)
    AppSvc->>Auth: VerifyStaffOperation(Applicant)
    Auth-->>AppSvc: Denied (Unauthorized)
    AppSvc-->>UI: DecisionOutcome.Failure("Unauthorized")
    UI-->>Applicant: Reject action (403 / Access Denied) with state unchanged

    Reviewer->>UI: Submit decision without reason (empty/whitespace)
    UI->>AppSvc: Decide(applicationId, Staff, Rejected, "")
    AppSvc->>Auth: VerifyStaffOperation(Staff)
    Auth-->>AppSvc: Allowed
    AppSvc-->>UI: DecisionOutcome.Failure("Reason is required")
    UI-->>Reviewer: Prompt for decision reason without persisting change
```

## 3. Placement Review and Confirmation Flow

```mermaid
sequenceDiagram
    autonumber
    actor Reviewer as Staff / Admin
    participant UI as Web / Client UI
    participant Auth as AuthorizationService
    participant PlaceSvc as PlacementService
    participant Repo as PlacementRepository
    participant AnimalRec as IAnimalAdoptionRecorder

    Reviewer->>UI: Start placement review (status: Pending)
    UI->>PlaceSvc: StartReview(placementId, actorRole)
    PlaceSvc->>Auth: VerifyStaffOperation(actorRole)
    Auth-->>PlaceSvc: Allowed
    PlaceSvc->>Repo: UpdatePlacementState(placementId, UnderReview)
    Repo-->>PlaceSvc: Saved (UnderReview)
    PlaceSvc-->>UI: Placement updated to UnderReview

    Reviewer->>UI: Finalize placement confirmation
    UI->>PlaceSvc: ConfirmPlacement(placementId, actorRole)
    PlaceSvc->>Auth: VerifyStaffOperation(actorRole)
    Auth-->>PlaceSvc: Allowed

    alt Placement is in UnderReview & no other Confirmed placement for animal
        PlaceSvc->>Repo: UpdatePlacementState(placementId, Confirmed)
        Repo-->>PlaceSvc: Saved (Confirmed)
        PlaceSvc->>AnimalRec: MarkAdopted(animalId)
        AnimalRec-->>PlaceSvc: Animal marked Adopted
        PlaceSvc-->>UI: Placement Confirmed
        UI-->>Reviewer: Show Confirmed placement and Adopted status
    else Placement skipped UnderReview or eligibility check failed
        PlaceSvc-->>UI: Confirmation rejected (review required)
        UI-->>Reviewer: Show error and keep current placement state
    end
```

## Change Note (`PET-69` / `NEW-06`)

Added the placement review sequence (Pending -> UnderReview -> Confirmed) so authorized Staff/Admin must complete an explicit review step before confirming a placement and marking the animal Adopted.

**Implementation note (`PET-21`):** in the code the review is recorded by `PrePlacementReviewService` as a separate record, and `ApprovedApplicationEligibilityPolicy` checks it at confirmation. There is no stored `UnderReview` placement state.
