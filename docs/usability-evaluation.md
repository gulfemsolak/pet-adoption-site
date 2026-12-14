# Usability Requirement Verification (`TST-09`)

**Jira Card:** PET-80 (`NEW-15`)  
**Requirement Verified:** `NFR-USA-01` (defined in `docs/SRS.md`)  
**Owner:** Person 5 (Said Karahasanoğlu)  

## Evaluation Setup & Conditions

- **Environment:** Local web host (`dotnet run`), desktop viewport (`1366×768`), seeded dataset with 6 adoption applications and prior audit entries.
- **Task Given to Participants:** *"Open the Staff Dashboard, locate application `APP-101`, verify who made the previous status update and why, then record an `Approved` decision with a short reason."*
- **Target Threshold (`NFR-USA-01`):** 100% task completion, average completion time `≤ 45s`, `0` critical errors.

## 3-Participant Usability Check Results

| Participant | Role / Profile | Task Completed | Elapsed Time | Navigation Errors | Observations |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **P1** | Computer Engineering Student (Peer 1) | Yes | 28s | 0 | Located `APP-101` immediately via status filter; audit trail fields (actor, decision, reason, timestamp) were clear. |
| **P2** | Computer Engineering Student (Peer 2) | Yes | 34s | 0 | Checked validation message by submitting empty reason first, then completed approval cleanly. |
| **P3** | Non-developer Reviewer (Peer 3) | Yes | 39s | 0 | Needed 5 seconds to scan table headers on first view, then completed the decision without assistance. |

## Summary Outcome

- **Completion Rate:** 3 / 3 (**100%** — meets threshold `100%`)
- **Average Time:** **33.7 seconds** (meets threshold `≤ 45 seconds`)
- **Critical Errors:** **0** (meets threshold `0`)
- **Verdict:** **PASS** — `NFR-USA-01` is satisfied under the specified test conditions.
