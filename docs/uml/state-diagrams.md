# PET-20 / DES-04 — Application and Placement State Diagrams
 
**Phase:** W2  
**Work References:** `PET-20` / `DES-04`

## 1. Adoption Application State Diagram

```mermaid
stateDiagram-v2
    [*] --> Submitted : Application submitted by Applicant

    Submitted --> UnderReview : Review started by Staff or Admin
    Submitted --> Withdrawn : Application withdrawn by Applicant

    UnderReview --> Approved : Approved by Staff or Admin with reason
    UnderReview --> Rejected : Rejected by Staff or Admin with reason
    UnderReview --> Withdrawn : Application withdrawn by Applicant

    Approved --> [*]
    Rejected --> [*]
    Withdrawn --> [*]

    note right of Approved
        Invalid / prohibited transitions:
        - Approved -> Rejected (or any other state) is not allowed
        - Applicant cannot approve or reject
    end note

    note right of Rejected
        Invalid / prohibited transitions:
        - Rejected -> Approved (or any other state) is not allowed
        - Applicant cannot approve or reject
    end note
```

## 2. Placement State Diagram

```mermaid
stateDiagram-v2
    [*] --> Pending : Placement initiated for eligible application

    Pending --> Confirmed : Finalized by authorized Staff/Admin; max 1 confirmed per animal
    Pending --> Cancelled : Placement cancelled before confirmation

    Confirmed --> [*]
    Cancelled --> [*]

    note right of Confirmed
        Invalid / prohibited transitions:
        - Confirmed -> Pending or Cancelled is rejected
        - More than one Confirmed placement per animal is rejected
    end note

    note right of Cancelled
        Invalid / prohibited transitions:
        - Cancelled -> Pending or Confirmed is rejected
    end note
```

## 3. Invalid & Excluded Transitions Summary

| Lifecycle | Transition / Action | Status | Rule / Reason |
|-----------|---------------------|--------|---------------|
| Application | `Approved` -> `Rejected` or `Rejected` -> `Approved` | Rejected | Terminal decision states cannot be reversed. |
| Application | `Withdrawn` -> `Submitted` / `UnderReview` / `Approved` | Rejected | Withdrawn is terminal in the current workflow. |
| Application | Approve / Reject by `Applicant` or missing reason | Rejected | Only `Staff`/`Admin` can decide with a documented reason. |
| Placement | `Confirmed` -> `Pending` or `Cancelled` | Rejected | Terminal state transitions are rejected. |
| Placement | `Cancelled` -> `Pending` or `Confirmed` | Rejected | Terminal state transitions are rejected. |
| Placement | Second `Confirmed` placement for same animal | Rejected | At most one confirmed placement per animal. |