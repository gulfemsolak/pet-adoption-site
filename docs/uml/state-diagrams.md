# PET-20 / DES-04 — Application and Placement State Diagrams
 
**Phase:** W2  
**Work References:** `PET-20` / `DES-04`, `PET-69` / `NEW-06`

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

    Pending --> UnderReview : Review started by Staff or Admin
    Pending --> Cancelled : Placement cancelled before review

    UnderReview --> Confirmed : Approved & finalized by Staff/Admin; max 1 confirmed per animal
    UnderReview --> Cancelled : Rejected or cancelled during review

    Confirmed --> [*]
    Cancelled --> [*]

    note right of Confirmed
        Invalid / prohibited transitions:
        - Confirmed -> Pending, UnderReview, or Cancelled is rejected
        - More than one Confirmed placement per animal is rejected
    end note

    note right of Cancelled
        Invalid / prohibited transitions:
        - Cancelled -> Pending, UnderReview, or Confirmed is rejected
    end note
```

**Implementation note (PET-21):** the code stores the review as a separate `PrePlacementReviewRecord` and checks it in the eligibility policy. `PlacementStatus` has no `UnderReview` value.

## 3. Animal Status State Diagram

**Work reference:** PET-5 (Person 1)

```mermaid
stateDiagram-v2
    [*] --> Available : Animal record created by Staff

    Available --> OnHold : Put on hold by Staff
    Available --> Withdrawn : Withdrawn from listing by Staff
    Available --> Adopted : Placement confirmed (IAnimalAdoptionRecorder)

    OnHold --> Available : Hold released by Staff
    OnHold --> Withdrawn : Withdrawn from listing by Staff
    OnHold --> Adopted : Placement confirmed (IAnimalAdoptionRecorder)

    Withdrawn --> Available : Listed again by Staff

    Adopted --> [*]

    note right of Adopted
        Invalid / prohibited transitions:
        - Adopted -> any other state is rejected
        - Staff cannot set Adopted directly
    end note

    note right of Withdrawn
        Invalid / prohibited transitions:
        - Withdrawn -> OnHold or Adopted is rejected
    end note
```

## 4. Invalid & Excluded Transitions Summary

| Lifecycle | Transition / Action | Status | Rule / Reason |
|-----------|---------------------|--------|---------------|
| Application | `Approved` -> `Rejected` or `Rejected` -> `Approved` | Rejected | Terminal decision states cannot be reversed. |
| Application | `Withdrawn` -> `Submitted` / `UnderReview` / `Approved` | Rejected | Withdrawn is terminal in the current workflow. |
| Application | Approve / Reject by `Applicant` or missing reason | Rejected | Only `Staff`/`Admin` can decide with a documented reason. |
| Placement | `Pending` -> `Confirmed` without `UnderReview` | Rejected | Review step is required before placement confirmation (`PET-69` / `NEW-06`). |
| Placement | `Confirmed` -> `Pending`, `UnderReview`, or `Cancelled` | Rejected | Terminal state transitions are rejected. |
| Placement | `Cancelled` -> `Pending`, `UnderReview`, or `Confirmed` | Rejected | Terminal state transitions are rejected. |
| Placement | Second `Confirmed` placement for same animal | Rejected | At most one confirmed placement per animal. |
| Animal | `Adopted` -> `Available` / `OnHold` / `Withdrawn` | Rejected | Adopted is terminal. |
| Animal | `Withdrawn` -> `OnHold` or `Adopted` | Rejected | A withdrawn animal must be listed again (`Available`) first. |
| Animal | Staff sets `Adopted` directly | Rejected | Adopted is set only by placement finalization. |
| Animal | Any status -> the same status | Rejected | Not a valid transition; the stored status is kept. |


## Change Note (`PET-69` / `NEW-06`)

Added the `UnderReview` step to the placement flow (`Pending -> UnderReview -> Confirmed`) and removed direct `Pending -> Confirmed` confirmation so staff/admin review occurs before final placement confirmation.