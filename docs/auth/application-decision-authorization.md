# PET-47 / AUTH-03 — Application Review & Decision Authorization Table

**Owner:** Person 3 — Helin HARMAN  
**Phase:** W3  
**Work References:** `PET-47` / `AUTH-03`

## Authorization Decision Table (Application Review & Decision)

| Role | Approve Application | Reject Application | View Decision Reason | Unauthorized / Restricted Cases & Notes |
| :--- | :---: | :---: | :---: | :--- |
| **Applicant** | Denied | Denied | Restricted (own application decision reason if disclosed) | **Unauthorized** to approve or reject any application (including own application); **unauthorized** to view decision reasons of other applicants' applications. |
| **Staff** | Allowed (with non-empty reason) | Allowed (with non-empty reason) | Allowed | Decision without a valid/non-empty reason is rejected; terminal decision states (`Approved`, `Rejected`, `Withdrawn`) cannot be reversed via decision actions. |
| **Admin** | Allowed (with non-empty reason) | Allowed (with non-empty reason) | Allowed | Decision without a valid/non-empty reason is rejected; terminal decision states (`Approved`, `Rejected`, `Withdrawn`) cannot be reversed via decision actions. |

## Scope & Rules Notes

- **Scope boundary:** Covers application decision authorization (`AUTH-03`) alongside the staff decision workflow; does not implement decision logic or define placement state transitions.
- **Explicit denials:** Any `Applicant` attempt to call or trigger approve/reject actions is denied (`Unauthorized`).
- **Pre-placement review (`PET-21`):** only `Staff` or `Admin` may record the `Cleared` / `Not Cleared` review outcome, with a non-empty reason; an `Applicant` or unauthenticated caller is denied and the stored review is unchanged.
