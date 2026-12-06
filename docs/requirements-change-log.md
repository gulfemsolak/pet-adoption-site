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
| Status | Accepted in simulated customer review. Implementation and verification planned under PET-21. |

The current eligibility flow checks that the application is approved. CR-01 adds a requirement for an additional staff review before an eligible placement can be confirmed. The purpose is to record that the additional review was completed before assigning an animal. The placement eligibility policy is the design point for the additional check.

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

[SRS revision 0.4](SRS.md#placement-requirements) records PLC-SR-04 as accepted in the simulation and retains PLC-SR-01 for the current eligibility baseline. The [traceability matrix](requirements-traceability-matrix.md#placement) links both requirements to the affected design and the [planned review-gate tests](requirements-traceability-matrix.md#plc-sr-04-pre-placement-review).

[PET-45](https://aysegulyildizy.atlassian.net/browse/PET-45) tracks the second requirements change in Week 4.
