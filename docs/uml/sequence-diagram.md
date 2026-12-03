# PET-19 / DES-03 — Application Review Sequence Diagrams

**Phase:** W3  
**Work References:** `PET-19` / `DES-03`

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
