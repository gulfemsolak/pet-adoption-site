# PET-65 requirements elicitation and review

| Field | Record |
| --- | --- |
| Work item | [PET-65 / REQ-07](https://aysegulyildizy.atlassian.net/browse/PET-65) |
| Plan | NEW-04, Week 2 |
| Owner | Ayşe Yılmaz, Person 2 |
| Record date | 2026-12-06 |
| Requirements baseline | [SRS 0.4](SRS.md) at commit `da076a8` |
| First discovery source | [PET-8 stakeholder and adoption requirements notes](PET-8-stakeholders-and-requirements.md) |
| Second technique | Scenario walkthrough using synthetic records and simulated applicant and shelter staff perspectives |

## Scenario walkthrough

The walkthrough starts from the [adoption form specification](adoption-application-form.md#form-specification) and its [successful applicant scenario](adoption-application-form.md#successful-applicant-scenario). It follows the applicant's actions and the staff outcome at each branch. Candidate requirements are kept as proposals for review.

| Question | Walkthrough and finding | Assumption | Candidate or existing requirement |
| --- | --- | --- | --- |
| Q1. How does an applicant know a submission was saved? | Submit valid details for an Available animal. The form creates a Submitted record and displays a reference. Refreshing the receipt does not create another record. | Email identifies the synthetic applicant and the demo animal catalog supplies availability. | Retain APP-UR-01 and APP-SR-01. The receipt follows successful persistence. |
| Q2. What should happen when the applicant tries the same animal again? | Walk through Submitted and Under Review records, including a second email entry with different letter case and surrounding spaces. The form explains the duplicate and retains the first record. Cases with Approved, Rejected, or Withdrawn records pass the duplicate check. | Compare trimmed email addresses without regard to case in the course-project workflow. Availability and form validation still apply. | Clarify OQ-02 using the active-state definition in APP-SR-02. |
| Q3. Can an applicant submit when the selected animal becomes ineligible? | Substitute the demo On Hold animal in the request. Server-side validation displays the unavailable-animal error and stores nothing. | The walkthrough uses the demo catalog. A shared live catalog can introduce availability changes between form display and submission. | Retain APP-SR-01. Add a test for a post-display availability change when the shared catalog is integrated. |
| Q4. What must a stakeholder understand about review and placement? | Trace the application status, then inspect placement eligibility. Application approval is one step in eligibility. The extra pre-placement review has its own requirements and planned checks. | The staff workflow is documented in [PET-13 PR #31](https://github.com/gulfemsolak/pet-adoption-site/pull/31). CR-01 and CR-02 each have a separate change record. | Keep APP-SR-03 and placement requirements distinct. Link follow-up to [CR-01](requirements-change-log.md#cr-01-pre-placement-review) and [PET-45 PR #33](https://github.com/gulfemsolak/pet-adoption-site/pull/33). |

## Independent requirements review

An artifact-based desk review checked each concern against the SRS, form specification, state diagram, and available test evidence. It recorded the decisions below from a requirements-review perspective. Independent teammate sign-off is pending.

| Review issue | Evidence | Decision |
| --- | --- | --- |
| RV-01. OQ-02 is still posed as an open question, although APP-SR-02 defines the active states. | [SRS](SRS.md#adoption-application-requirements) and the `DuplicateActiveApplication_ShowsExplanationAndKeepsOriginal` and `DistinctOrInactiveApplication_AllowsSubmission` cases in [submission tests](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs). | Record the interpretation below. The status scope remains tied to PET-12. |
| RV-02. “Eligible animal” in APP-SR-01 needs a concrete acceptance example. | [Form validation design](adoption-application-form.md#form-specification) and the On Hold case in [submission tests](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs). | Keep Available and On Hold examples in the form checks. Add the live catalog change case when that integration is available. |
| RV-03. Readers could confuse functional test evidence with performance verification. | [APP-NFR-01](SRS.md#adoption-application-requirements) requires 100 sequential valid submissions. The [traceability matrix](requirements-traceability-matrix.md#app-nfr-01-submission-performance) records this as planned. | Retain the measurable target. Keep coverage open until the designated CI timing run provides results. |

### Ambiguity resolution

**OQ-02, APP-SR-02, PET-12.** For the same applicant and animal, the duplicate rule blocks a new submission when an existing record is Submitted or Under Review. Approved, Rejected, and Withdrawn records do not block a new submission under this rule. Normal form validation and animal eligibility still apply. An Approved application remains subject to placement rules before a placement can be confirmed.

Retest using [application submission tests](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs), including the two active-state cases and the Approved, Rejected, and Withdrawn cases.

## Evidence and follow-up

- On 2026-12-06, the .NET 10 test project built successfully and all 14 cases in [application submission tests](../tests/PetAdoption.Tests/Applications/SubmitPageTests.cs) passed when invoked in-process. The cases cover the receipt, validation, active and inactive records, and concurrent duplicate submissions.
- [Application and placement state diagrams](uml/state-diagrams.md) show the lifecycle boundaries used in the walkthrough.
- [Weekly client feedback log](weekly-client-feedback-log.md) records the first simulated feedback cycle and the outstanding review items.
- The independent teammate reviewer should check RV-01 through RV-03 against their source links and record any changes or sign-off in the PR. Record the review date, reviewer, and disposition in the weekly log.
