# Usability Requirement Verification (`TST-09`)

**Jira Card:** PET-80 (`NEW-15`)  
**Requirement Verified:** `NFR-USA-01` (defined in [`SRS.md`](SRS.md))  
**Owner:** Person 5 (Said Karahasanoğlu)  
**Moderator of this test:** Gülfem Solak (Person 1)  
**Test date:** 2026-12-26

This record replaces the one dated 2026-12-14. The steps in that record did not
match the released pages: it mentions a status filter and an application
`APP-101`, and neither exists in the application.

## Setup

- **Version tested:** commit [`825261c`](https://github.com/gulfemsolak/pet-adoption-site/commit/825261c), run locally with `dotnet run`. The application code (`src/`) is the same as in `v1.0`.
- **Session:** in person, on the moderator's laptop, in a desktop browser. The browser was full screen (stated by the moderator) on a 1440×900 display.
- **Data:** fake data only; 9 applications before Test 1 and 18 during Tests 2 and 3. Each participant in Tests 2 and 3 got two applications of their own, already in `Under Review`, so each had one history entry to inspect.
- **Help:** the moderator read the task aloud and gave no help. The reference number (Tests 2 and 3) or email address (Test 1) was on the clipboard, ready to paste.

### Participants

Six people took part, none of them from the project team. Test 1 and Tests 2–3 had different participants.

| Participant | Tests | Profile (as given to the moderator) |
|---|---|---|
| P1, P2, P3 | 1 | Computer engineering students from another team; had not seen the code |
| P4 | 2, 3 | Computer engineering, another team; had not seen the code |
| P5 | 2, 3 | Industrial engineering, another class; not familiar with the code |
| P6 | 2, 3 | Computer engineering, another group; not familiar with the code |

### Tasks

| Test | Task | Expected result |
|---|---|---|
| 1 – Apply | Submit an adoption application for the cat Miso with the given email address and a short reason. | A new application is saved as `Submitted`. |
| 2 – Approve | Starting on the Dashboard, find the given application, check its history and say who made the last update and when, then approve it with a short reason. | Status is `Approved`; the reason is in Application History. |
| 3 – Reject | Same as Test 2, but reject the application. | Status is `Rejected`; the reason is in Application History. |

### How the times were measured

A small script timed each task. The moderator pressed Enter after reading the
task aloud, which started the clock. The script read the application database
(read-only) about every 0.1 s and stopped the clock when the result was saved.
For Tests 2 and 3 it also checked the application log: the Dashboard had to be
the open page at the start, and the Application History page had to be opened
before the decision. Afterwards the moderator answered one question: did the
participant finish without problems?

The results were then compared with the database, the Application History page
and the application log.

## Results

### Test 1 – Apply (no threshold in the SRS)

| Participant | Completed | Time | Problems reported |
|---|---|---|---|
| P1 | Yes | 11.0 s | None |
| P2 | Yes | 18.4 s | None |
| P3 | Yes | 18.6 s | None |
| **Average** | **3 / 3** | **16.0 s** | |

### Test 2 – Approve

| Participant | Completed | Time | Problems reported |
|---|---|---|---|
| P4 | Yes | 27.0 s | None |
| P5 | Yes | not recorded | Moderator error: the clock was not started until after the decision |
| P6 | Yes | 23.2 s | None |
| **Average** | **3 / 3** | **25.1 s (2 of 3 times)** | |

P5's completion is taken from the application log and history: P5 opened the
history page, opened the correct application and approved it with a reason.

### Test 3 – Reject

| Participant | Completed | Time | Problems reported |
|---|---|---|---|
| P4 | Yes | 25.1 s | None |
| P5 | Yes | 27.8 s | None |
| P6 | Yes | 24.0 s | None |
| **Average** | **3 / 3** | **25.6 s** | |

## Comparison with `NFR-USA-01`

| Condition | Required | Test 2 – Approve | Test 3 – Reject |
|---|---|---|---|
| Participants unfamiliar with the code | 3 | 3 | 3 |
| Sample applications | at least 5 | 18 | 18 |
| Browser window | 1280×720 or larger | full screen, 1440×900 display | full screen, 1440×900 display |
| Find the application, inspect its history, record a valid decision | all steps | Yes, 3 / 3 | Yes, 3 / 3 |
| Task completion | 100% | 100% | 100% |
| Average time | at most 45 s | 25.1 s, from 2 of 3 times | 25.6 s |
| Critical navigation errors | 0 | 0 | 0 |
| **Result** | | **Incomplete** (one time missing) | **Pass** |

**Verdict: Pass, based on Test 3.** The requirement accepts either decision
(`Approved` or `Rejected`), and Test 3 has complete measurements for three
participants. Test 2 agrees with it but is not counted as a pass, because one
time is missing.

## Limitations

- Test 3 always came after Test 2, so participants already knew the path. A first attempt may take longer; the two recorded first attempts (Test 2) took 27.0 s and 23.2 s.
- The sample is small, and all participants are engineering students, not shelter staff.
- Two earlier attempts on the same day are not counted:
  - **First attempt:** stopped during Test 2 and restarted from the beginning. The clock was started and interrupted several times (moderator error), and other applications were approved instead of the given one.
  - **Second attempt, Tests 2 and 3 (P1–P3):** all six decisions were correct (averages 14.2 s and 14.5 s), but the application log showed that nobody opened the history page, which the requirement asks for. Tests 2 and 3 were therefore repeated with P4–P6, and the task text was made clearer. Test 1 from this attempt is the one reported above.
- According to the moderator, every attempt was done by new participants who had not watched an earlier one and were seeing the application for the first time.
