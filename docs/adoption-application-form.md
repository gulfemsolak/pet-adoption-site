# APP-01 — Adoption application form

| Item | Details |
| --- | --- |
| Owner | Ayşe Yılmaz (Person 2) |
| Planned phase | W2 |
| Jira | PET-10 |
| Requirements | APP-UR-01 and APP-SR-01 in the [SRS](SRS.md) |
| Entry point | **Apply to adopt** in the site navigation opens `/Applications/Submit`. |

## Form specification

| Field | Control | Required | Server validation and error |
| --- | --- | --- | --- |
| Animal | Select list | Yes | An empty selection shows “Select an animal.” The ID must match an available animal in the catalog. Unknown, malformed, or ineligible IDs show “Select an animal currently available for adoption.” |
| Contact email | Email input | Yes | The form trims surrounding spaces. A blank value shows “Enter your email address.” An invalid address shows “Enter a valid email address.” The maximum is 254 characters. |
| Adoption reason | Multiline text | Yes | The form trims surrounding spaces. A blank value shows “Enter a reason for adopting.” The maximum is 1,000 characters. |

The server returns the same form for invalid submissions, with errors beside the relevant fields and the applicant's text preserved. It creates no application for an invalid submission. On success, it records the selected animal, email, reason, reference number, submission time and initial `Submitted` status. PET-66 / UI-03 redirects the applicant to the dedicated confirmation page at `/Applications/Confirmation/{id}`. The page displays the receipt, including the reference and the initial `Submitted` status. The submitting browser can refresh the receipt without resending the form. The **View application status** link shows the latest status.

For this W2 implementation, the email address entered on the form identifies the applicant (OQ-01). Only `Available` animals accept applications. `On Hold` animals are ineligible (OQ-04). The form uses the demo animal catalog.

PET-11 (APP-02) stores submitted applications in SQLite. The database is created in `App_Data/applications.db` under the API content root. To specify a different file, set `ApplicationStorage:Path` in configuration or use the `ApplicationStorage__Path` environment variable. The receipt is shown after the insert succeeds. Each application can be read from the same database after the host restarts.

PET-12 (APP-03 and APP-SR-02) rejects a second application for the same animal when the applicant already has a `Submitted` or `Under Review` application. The form trims the email and compares it without regard to case. The contact email field shows “You already have an active application for this animal.” The original application is preserved. SQLite checks eligibility and saves the new application in one statement, so simultaneous requests for the same applicant and animal can create at most one active application.

PET-13 covers status transitions. Person 4 owns placement.

## Successful applicant scenario

1. I open the site and select **Apply to adopt**.
2. I choose **Miso (cat)** from the available animals.
3. I enter `ada@example.test` and write “My household is ready to care for Miso.”
4. I select **Submit application**.
5. The confirmation page shows “Your application was submitted,” the initial status `Submitted`, and a reference number I can keep.
