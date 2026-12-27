# Final SRS customer review

| Field | Record |
| --- | --- |
| Work item | [PET-46 / REQ-05](https://aysegulyildizy.atlassian.net/browse/PET-46), Week 5 |
| Scenario date | 2026-12-06 |
| Review type | Simulated course-project customer review |
| Customer role | Shelter manager |
| Project role | Ayşe Yılmaz, requirements owner |
| Reviewed baseline | [SRS revision 1.0](SRS.md), [traceability matrix](requirements-traceability-matrix.md), and [requirements change log](requirements-change-log.md) |

## Decision

The simulated shelter manager accepts SRS 1.0 as the requirements baseline for team review and further verification. The application form, success scenario, staff workflow, and placement rules provide an agreed basis for evaluating the delivery. Final acceptance of the working application is conditional on the following items.

| Remaining objection | Evidence needed |
| --- | --- |
| The pre-placement review gate must be demonstrated before release acceptance. | Show that [CR-01](requirements-change-log.md#cr-01-pre-placement-review) blocks confirmation when the review is missing or incomplete. Review the proposed [CR-02](requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) outcome-and-reason rule and provide the results of the [planned verification cases](requirements-traceability-matrix.md#plc-sr-05-review-outcome-and-reason) once that rule is accepted and implemented. |
| Performance and authorization targets still need evidence across their intended scope. | Record the planned [animal-list timing](requirements-traceability-matrix.md#anm-nfr-01-animal-list-performance), [submission timing](requirements-traceability-matrix.md#app-nfr-01-submission-performance), and [authorization checks](requirements-traceability-matrix.md#auth-nfr-01-authorization-coverage). |

**Update 2026-12-27:** the team accepted CR-02 on this date, and it is implemented in PET-21 ([PR #90](https://github.com/gulfemsolak/pet-adoption-site/pull/90)). The table above keeps the wording of the 2026-12-06 review.

This record documents a simulated stakeholder decision. Delivery evidence is maintained in the traceability matrix and the linked GitHub pull requests.
