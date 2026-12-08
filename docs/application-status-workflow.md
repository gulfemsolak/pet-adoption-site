# Application status workflow

PET-13 / APP-04 covers APP-UR-02 and APP-SR-03. New applications start as `Submitted`. The workflow uses the transitions in the [application state diagram](uml/state-diagrams.md).

| Current status | Next status | Authorized actor |
| --- | --- | --- |
| Submitted | Under Review | Staff or Admin |
| Submitted | Withdrawn | Applicant who submitted the application |
| Under Review | Approved or Rejected | Staff or Admin through the PET-18 decision service |
| Under Review | Withdrawn | Applicant who submitted the application |

Approved, Rejected and Withdrawn are terminal. Unsupported transitions return HTTP 409 and preserve the current record. SQLite updates the status only if it still matches the expected state. A simultaneous decision and withdrawal therefore cannot both change the same application. The existing PET-18 service checks staff authorization and the decision reason before the status update is applied. Placement states are managed separately.

## Status access

- After submission, the receipt offers **View application status**. The submitting browser receives a protected session cookie scoped to that application. The reference number by itself grants no access. Staff can still find older applications in the review queue.
- **Application review** lists the current status and reference for each stored application. It requires an authenticated Staff or Admin role. The local sign-in page issues a Staff session only after a valid access code. The demo uses a shared staff code for W3 rather than separate staff accounts.
- For local Visual Studio use, put a random code in the ignored `src/PetAdoption.Api/App_Data/application-review.local.json` file under `ApplicationReview.LocalAccessCode`. The file is loaded in Development. An environment setting named `ApplicationReview__AccessCode` takes precedence. Staff sign-in is disabled when no code is configured.
- The placement demo can still seed decisions for its sample IDs. If a real application ID is supplied, recording the approval requires an authenticated Staff or Admin session and a valid transition.

## Verify in Visual Studio

1. Run `PetAdoption.Api` and submit a fresh application. Open **View application status** and confirm `Submitted`.
2. Open **Application review**, sign in with the configured staff code, and select that reference. Select **Start review** and confirm `Under Review`.
3. Enter a decision reason and choose **Approve** or **Reject**. Confirm the resulting status. Submit a separate application to exercise the other outcome.
4. In the original submitting browser, open a different application that is still active and choose **Withdraw application**. Confirm `Withdrawn`.
5. Open an application status link in a separate browser without the owner or staff session and confirm it returns HTTP 404.
