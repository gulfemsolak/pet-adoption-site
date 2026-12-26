# Requirements Change Log

## CR-01 pre-placement review

| Field | Record |
| --- | --- |
| Recorded on | 2026-12-04 |
| Owner | Ayşe Yılmaz, Person 2 |
| Work reference | [PET-14 / REQ-03](https://aysegulyildizy.atlassian.net/browse/PET-14), Week 3 |
| Source | [Architecture evolution notes](architecture.md#4-evolution-notes) and [planned UML evolution](uml/README.md#3-traceability-tdd--evolution-notes) |
| Implementation work | [PET-21 / NEW-06](https://aysegulyildizy.atlassian.net/browse/PET-21) |
| Requirement impact | Existing eligibility rule PLC-SR-01 and new requirement PLC-SR-04 |
| Status | Accepted in simulated customer review. Implemented and tested under PET-21 (2026-12-26). |

The baseline eligibility flow checked only that the application was approved. CR-01 adds a requirement for an additional staff review before an eligible placement can be confirmed. The purpose is to record that the additional review was completed before assigning an animal. The placement eligibility policy is the design point for the additional check.

### Simulated customer review

| Item | Simulated outcome |
| --- | --- |
| Scenario date | 2026-12-04 |
| Customer role | Shelter manager |
| Project role | Requirements owner, Person 2 |
| Decision | Accept CR-01 and require a completed pre-placement review in addition to application approval. |
| Rationale | The shelter needs a clear checkpoint before confirming placement and a clear reason when a placement is blocked. |
| Agreed behavior | Authorized shelter staff record completion. A missing or incomplete review blocks confirmation, displays an explanation, and preserves existing placement data. Once completed, the normal eligibility and uniqueness rules apply. |
| Follow-up | Implement the gate in PET-21 and verify the planned cases linked below. |

This review is a simulated course-project exercise using stakeholder roles.

### Traceability update

[SRS revision 0.4](SRS.md#placement-requirements) records PLC-SR-04 as accepted in the simulation and retains PLC-SR-01 for the current eligibility baseline. The [traceability matrix](requirements-traceability-matrix.md#placement) links both requirements to the affected design and the [review-gate tests](requirements-traceability-matrix.md#plc-sr-04-pre-placement-review).

[PET-45](https://aysegulyildizy.atlassian.net/browse/PET-45) tracks the second requirements change in Week 4.

## CR-02 pre-placement review outcome and reason

| Field | Record |
| --- | --- |
| Recorded on | 2026-12-06 |
| Owner | Ayşe Yılmaz, Person 2 |
| Work reference | [PET-45 / REQ-04](https://aysegulyildizy.atlassian.net/browse/PET-45), Week 4 |
| Status | Proposed for team review. Implemented and tested together with CR-01 under PET-21 (2026-12-26); no team decision is recorded yet. |
| Requirement impact | New PLC-SR-05, which specifies the outcome and reason for the review required by PLC-SR-04 |
| Reason | A review marked complete can represent either a favorable or an unfavorable decision. A recorded outcome and reason let staff explain why a placement was permitted or blocked. |

### Requirement change

CR-01 requires authorized staff to complete a pre-placement review. CR-02 proposes that staff record an explicit outcome, `Cleared` or `Not Cleared`, and a non-blank reason for that outcome. A submission with a missing outcome or a blank or whitespace-only reason is rejected and retains any existing review record. Only a recorded `Cleared` outcome with a reason satisfies this review gate. Other placement eligibility and uniqueness rules still apply.

### Design and verification impact

- The pre-placement review record carries the outcome and reason. The [placement eligibility policy](../src/PetAdoption.Core/Placement/ApprovedApplicationEligibilityPolicy.cs) consumes the recorded result before placement confirmation.
- The [placement form specification](placement-specification.md#form-based-specification) and [staff role design](auth/application-decision-authorization.md#authorization-decision-table-application-review--decision) are the affected design references.
- [SRS revision 0.5](SRS.md#placement-requirements) defines PLC-SR-05. The [traceability matrix](requirements-traceability-matrix.md#placement) links it to existing regression coverage and the [CR-02 verification cases](requirements-traceability-matrix.md#plc-sr-05-review-outcome-and-reason).
