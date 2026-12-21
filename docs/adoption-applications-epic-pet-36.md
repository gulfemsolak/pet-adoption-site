# Adoption applications and requirements — epic evidence (PET-36)

Recorded: **2026-12-16**  
Owner: Person 2 – Ayşe Yılmaz  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

This epic groups Person 2's application domain work and the requirements / SRS cards. It does not add product code; it records that every child card already has evidence on `main` (code, tests, or `docs/`).

## Scope (from Jira)

Applications, duplicate protection, application statuses, SRS and requirement changes.

## Child cards

### Requirements and SRS

| Key | Work ref | Summary | Evidence | Board (2026-12-16) |
|-----|----------|---------|----------|--------------------|
| PET-8 | REQ-01 | Identify stakeholders and adoption requirements | [`PET-8-stakeholders-and-requirements.md`](./PET-8-stakeholders-and-requirements.md) ([#4](https://github.com/gulfemsolak/pet-adoption-site/pull/4)) | Done |
| PET-9 | REQ-02 | Write the adoption application requirements (incl. `APP-NFR-01`) | [`SRS.md`](./SRS.md#adoption-application-requirements) ([#5](https://github.com/gulfemsolak/pet-adoption-site/pull/5)) | Done |
| PET-64 | NEW-03 | Complete the SRS course template sections and requirement attributes | [`SRS.md`](./SRS.md) revision 0.2 ([#28](https://github.com/gulfemsolak/pet-adoption-site/pull/28)) | Done |
| PET-14 | REQ-03 | Traceability matrix and first requirement change (CR-01) | [`requirements-traceability-matrix.md`](./requirements-traceability-matrix.md), [`requirements-change-log.md` → CR-01](./requirements-change-log.md#cr-01-pre-placement-review) ([#32](https://github.com/gulfemsolak/pet-adoption-site/pull/32)) | Done |
| PET-45 | REQ-04 | Second requirement change: review outcome and reason (CR-02, `PLC-SR-05`) | [`requirements-change-log.md` → CR-02](./requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) ([#33](https://github.com/gulfemsolak/pet-adoption-site/pull/33)) | Done |
| PET-65 | REQ-07 | Second elicitation technique and independent requirements review | [`PET-65-elicitation-and-review.md`](./PET-65-elicitation-and-review.md), [`weekly-client-feedback-log.md`](./weekly-client-feedback-log.md) ([#34](https://github.com/gulfemsolak/pet-adoption-site/pull/34)) | Done |
| PET-46 | REQ-05 | Final SRS and simulated customer approval | [`customer-approval.md`](./customer-approval.md), [`SRS.md`](./SRS.md) revision 1.0 ([#37](https://github.com/gulfemsolak/pet-adoption-site/pull/37)) | Done |

### Application workflow (code + tests)

| Key | Work ref | Summary | Evidence | Board (2026-12-16) |
|-----|----------|---------|----------|--------------------|
| PET-10 | APP-01 | Adoption application form and validation (`APP-SR-01`) | [`adoption-application-form.md`](./adoption-application-form.md), `Pages/Applications/Submit.cshtml(.cs)`, `SubmitPageTests` ([#27](https://github.com/gulfemsolak/pet-adoption-site/pull/27)) | Done |
| PET-11 | APP-02 | Persist submitted applications (SQLite) | `SqliteApplicationStore`, `SubmitPageTests.ValidSubmission_PersistsApplicationAfterHostStops` ([#29](https://github.com/gulfemsolak/pet-adoption-site/pull/29)) | Done |
| PET-12 | APP-03 | Reject duplicate active applications (`APP-SR-02`) | `SubmitPageTests.DuplicateActiveApplication_ShowsExplanationAndKeepsOriginal`, `ConcurrentDuplicateSubmissions_StoreOnlyOneApplication` ([#30](https://github.com/gulfemsolak/pet-adoption-site/pull/30)); TDD tag `evidence/tdd/PET-12-red` | Done |
| PET-13 | APP-04 | Application status workflow (`APP-UR-02`, `APP-SR-03`) | [`application-status-workflow.md`](./application-status-workflow.md), `Core/Applications/ApplicationWorkflow.cs`, `ApplicationWorkflowPageTests` ([#31](https://github.com/gulfemsolak/pet-adoption-site/pull/31)); TDD tag `evidence/tdd/PET-13-red` | Done |
| PET-66 | UI-03 | Build adoption application form and confirmation page | `Pages/Applications/Confirmation.cshtml(.cs)`, `SubmitPageTests.ValidSubmission_StoresApplicationAndShowsReceiptWithoutResubmission` ([#38](https://github.com/gulfemsolak/pet-adoption-site/pull/38)); TDD tag `evidence/tdd/PET-66-red` | Done |

## Requirement coverage

| Requirement | Covered by | Verification |
|-------------|-----------|--------------|
| APP-UR-01 | PET-10, PET-11, PET-66 | Receipt with reference number after valid submission (`SubmitPageTests`) |
| APP-UR-02 | PET-13 | Staff see Submitted / Under Review statuses (`ApplicationWorkflowPageTests`) |
| APP-SR-01 | PET-10, PET-11 | Valid data → one Submitted record; invalid data → errors, no record |
| APP-SR-02 | PET-12 | Duplicate Submitted / Under Review request rejected, original kept; concurrent case stores one record |
| APP-SR-03 | PET-13 | Defined transitions allowed, unsupported transitions return 409, terminal states preserved |
| APP-NFR-01 | PET-9 (requirement) | **Open** — timing run not yet recorded; see below |
| CR-01 / CR-02 | PET-14, PET-45 | Change log entries + SRS / traceability updates |

## Open items (not blocking the child cards)

| Item | Status | Owner / card |
|------|--------|--------------|
| `APP-NFR-01` timing run (100 sequential valid submissions, ≥ 95 within 2 s) | Planned in [`requirements-traceability-matrix.md`](./requirements-traceability-matrix.md#app-nfr-01-submission-performance); no automated timing test on `main` yet | PET-53 (Person 2) |
| PET-11 Red commit SHA (`2e9cf5e`) | Confirmed on 2026-12-21. The persistence test failed on Red and passed on Green `dd88973`. See the [TDD evidence](./tdd-evidence.md#preserved-red-commits). | Ayşe Yılmaz |

## Epic completion rule

PET-36 may move to **Done** when:

1. This index file is on `main`, and  
2. Every child row above remains **Done** with evidence on `main` (true as of 2026-12-16).

Open items are tracked on their own cards; children already Done are not reopened.

## Related working agreements

- [`SRS.md`](./SRS.md)
- [`requirements-traceability-matrix.md`](./requirements-traceability-matrix.md)
- [`requirements-change-log.md`](./requirements-change-log.md)
- [`application-status-workflow.md`](./application-status-workflow.md)
- [`board-policies.md`](./board-policies.md)

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-16 | Epic evidence index for PET-36 application + requirements children. | Ayşe Yılmaz |
