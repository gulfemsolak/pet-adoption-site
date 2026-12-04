# Requirements Change Log

## CR-01 pre-placement review

| Field | Record |
| --- | --- |
| Recorded on | 2026-12-04 |
| Owner | Ayşe Yılmaz, Person 2 |
| Work reference | [PET-14 / REQ-03](https://aysegulyildizy.atlassian.net/browse/PET-14), Week 3 |
| Source | [Architecture evolution notes](architecture.md#4-evolution-notes) and [planned UML evolution](uml/README.md#3-traceability-tdd--evolution-notes) |
| Implementation work | [PET-21 / NEW-06](https://aysegulyildizy.atlassian.net/browse/PET-21) |
| Requirement impact | Existing eligibility rule PLC-SR-01 and new proposed requirement PLC-SR-04 |
| Status | Proposed, customer review pending |

The current eligibility flow checks that the application is approved. CR-01 proposes requiring an additional staff review before an eligible placement can be confirmed. The reason for the proposal is to make completion of that review explicit before an animal is assigned. The placement eligibility policy is the design point for the additional check. The review criteria and what counts as evidence of completion will be confirmed with the customer.

### Customer review

The task owner confirmed on 2026-12-04 that the customer review has not taken place. Review date, participants, decision, and customer rationale are pending.

At the review, confirm who can complete the additional check, what must be recorded, and what staff should see while the review is outstanding. Record the decision and any agreed changes here, then reconcile the requirement and its test cases.

### Traceability update

[SRS revision 0.3](SRS.md#placement-requirements) adds PLC-SR-04 as a proposal and retains PLC-SR-01 for the current eligibility baseline. The [traceability matrix](requirements-traceability-matrix.md#placement) links both requirements to the affected design and the [planned review-gate tests](requirements-traceability-matrix.md#plc-sr-04-pre-placement-review).

[PET-45](https://aysegulyildizy.atlassian.net/browse/PET-45) tracks the second requirements change in Week 4.
