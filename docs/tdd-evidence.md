# TDD Evidence

Owner of this log format: Person 4 – Ayşegül Yıldız (PET-75 / NEW-12)  
Recorded: 2026-12-02  
Updated: 2026-12-03 (merge main — add PET-73 cycle)

Each row is one Red → Green (→ Refactor) cycle. Commit SHAs link to GitHub so authorship is verifiable (`git show <sha> --format='%an %ae'`).

## How to read a row

| Column | Meaning |
|--------|---------|
| **Red failure (what was missing)** | Behaviour the Red test proved was absent |
| **Red output** | Commit that introduced the failing test, and/or CI/log pointer |
| **Green output** | Commit that made the suite pass for that behaviour |
| **Refactor** | Follow-up cleanup commit, or note if deferred |
| **Author** | Human teammate who owns the cycle (no AI co-author) |

## Completed cycles

| Card | Test | Red failure (what was missing) | Red output | Green output | Refactor | Author |
|------|------|--------------------------------|------------|--------------|----------|--------|
| PET-11 | `SubmitPageTests.ValidSubmission_PersistsApplicationAfterHostStops` | A valid submission returned a receipt, but the application disappeared when the host stopped. | `daa1b56` - restart test failed because there was no database file. | `94cf6dd` - restart test passed and verified the receipt reference, animal ID, applicant email, reason, timestamp and Submitted status after creating a new host. | `70e9f78` - test host configuration isolated in a dedicated factory. | Ayşe Yılmaz (P2) |
| PET-12 | `SubmitPageTests` | Duplicate submissions received success redirects, including when two hosts shared one database. | `cd913d9` - both active-state rejection cases and the concurrent case failed. | `acee878` - all submission cases passed. | `1561167` - shared test setup for seeded applications. | Ayşe Yılmaz (P2) |
| PET-13 | `ApplicationWorkflowPageTests` | Applicants could not see or withdraw applications, and staff review and decision transitions had no application status page. | `7b98f84` - three workflow cases failed because workflow routes were missing. | `461fc35` - all three workflow cases passed. | `fd403c7` - verified permissions, decision reason validation, restart persistence, and the complete transition matrix. | Ayşe Yılmaz (P2) |
| PET-66 | `SubmitPageTests.ValidSubmission_StoresApplicationAndShowsReceiptWithoutResubmission` | A valid POST redirected to the blank submission form instead of a dedicated confirmation page. | `90803de` - the redirect-path assertion failed. | `470207a` - the receipt shows Submitted, survives refresh, and requires the submitting browser's receipt cookie. Duplicate errors remain on the form. | No separate refactor was required. | Ayşe Yılmaz (P2) |
| PET-26 | `PlacementStateTransitionTests` | Pending placement could not enforce Confirm/Cancel rules; invalid transitions were not rejected with `InvalidPlacementTransitionException`. | Commit [`5abd93b`](https://github.com/gulfemsolak/pet-adoption-site/commit/5abd93b) — failing tests added before domain API existed (`dotnet test` fails: type/member missing). | [`b36b056`](https://github.com/gulfemsolak/pet-adoption-site/commit/b36b056) | [`2a7f53b`](https://github.com/gulfemsolak/pet-adoption-site/commit/2a7f53b) | Ayşegül YILDIZ (P4) |
| PET-23 / PET-24 | `PlacementFinalizationServiceTests` | No finalization path: eligible apps were not confirmed; ineligible apps and duplicate confirmed placements were not rejected. | [`57822ee`](https://github.com/gulfemsolak/pet-adoption-site/commit/57822ee) — failing service tests. | [`a7dd94c`](https://github.com/gulfemsolak/pet-adoption-site/commit/a7dd94c) | Deferred until persistent repository integration | Ayşegül YILDIZ (P4) |
| PET-25 | `ConcurrentPlacementFinalizationTests` | Concurrent confirmations for one animal could both succeed; uniqueness was not atomic under competition. | [`c250eb8`](https://github.com/gulfemsolak/pet-adoption-site/commit/c250eb8) — failing concurrency test. | [`3b8b49f`](https://github.com/gulfemsolak/pet-adoption-site/commit/3b8b49f) | Deferred until durable DB unique constraint | Ayşegül YILDIZ (P4) |
| PET-23 | `PlacementApiTests` | HTTP API did not expose finalize placement or map domain errors to status codes. | [`e056eb1`](https://github.com/gulfemsolak/pet-adoption-site/commit/e056eb1) — failing API integration tests. | [`0072afb`](https://github.com/gulfemsolak/pet-adoption-site/commit/0072afb) | API DTO/DI kept in Placement adapters | Ayşegül YILDIZ (P4) |
| PET-73 | `ApprovedApplicationEligibilityTests` | Placement could finalize without a staff **Approved** decision; eligibility was unconfigured / not tied to Person 3 decisions. | Red locally (compile fail before policy/store existed) | [`10e3253`](https://github.com/gulfemsolak/pet-adoption-site/commit/10e3253) | Eligibility reads `DecisionOutcome.Approved` via decision store | Ayşegül YILDIZ (P4) |
| PET-3 | `AnimalServiceTests` | Animals could not be created or edited; missing name/species or age outside 0–30 was not rejected with `AnimalValidationException`, and unknown ids did not raise `AnimalNotFoundException`. | [`60dd004`](https://github.com/gulfemsolak/pet-adoption-site/commit/60dd004) — 15 failing tests against stubs (`dotnet test`: Failed 15, Passed 29, Total 44; `NotImplementedException`). | [`56bee53`](https://github.com/gulfemsolak/pet-adoption-site/commit/56bee53) — `dotnet test`: Passed 44, Total 44. | [`efc2f33`](https://github.com/gulfemsolak/pet-adoption-site/commit/efc2f33) — validation extracted into one `Validate`/`BuildValidAnimal` path; 44/44 green. | Gülfem Solak (P1) |
| PET-5 | `AnimalStatusTransitionTests` | Animals had no status: new animals were not `Available`, staff transitions were not enforced, invalid ones (e.g. Withdrawn → OnHold, Adopted → Available) were not rejected, and `Adopted` could not be restricted to placement finalization. | [`cd7ca40`](https://github.com/gulfemsolak/pet-adoption-site/commit/cd7ca40) — 25 failing tests against stubs (`dotnet test`: Failed 25, Passed 44, Total 69; `NotImplementedException`). | [`10b5d46`](https://github.com/gulfemsolak/pet-adoption-site/commit/10b5d46) — `dotnet test`: Passed 69, Total 69. | [`7054d25`](https://github.com/gulfemsolak/pet-adoption-site/commit/7054d25) — rules moved into one `AnimalStatusTransitions` table; 69/69 green. | Gülfem Solak (P1) |
| PET-4 | `AnimalQueryTests`, `AnimalApiTests` (**Person 1 integration test**) | Animals could not be listed or fetched: there was no list/get query and `GET /api/animals` and `GET /api/animals/{id}` returned 501, so Available-only listing, the empty list and the 404 for an unknown Id were missing. | [`caba9a5`](https://github.com/gulfemsolak/pet-adoption-site/commit/caba9a5) — 9 failing tests against stubs (`dotnet test`: Failed 9, Passed 92, Total 101; `NotImplementedException` and HTTP 501). | [`e24fe21`](https://github.com/gulfemsolak/pet-adoption-site/commit/e24fe21) — `dotnet test`: Passed 101, Total 101. | [`f4fb45e`](https://github.com/gulfemsolak/pet-adoption-site/commit/f4fb45e) — dev seed moved behind one `SeedFakeAnimalsInDevelopmentAsync` check, shared `Problem` helper, simpler status filter; 101/101 green. | Gülfem Solak (P1) |

## Team coverage (all five members)

Acceptance (PET-75): every teammate must have **at least one** cycle in the table above (or in the open slots below once filled).

| Person | Member | First domain TDD card (planned) | Cycle status |
|--------|--------|----------------------------------|--------------|
| P1 | Gülfem Solak | PET-3 Animal create/edit, PET-5 Animal status, PET-4 Animal listing/detail (above) | **Complete** — PET-3, PET-5 and PET-4 Red/Green/Refactor cycles recorded; PET-4 `AnimalApiTests` is P1's API integration test |
| P2 | Ayşe Yılmaz | PET-11 Application submission | **Complete** - restart test covers persistence. |
| P3 | Helin Harman | PET-17 Authorization / PET-18 decisions | **Open** — add Red/Green row when first failing domain test lands |
| P4 | Ayşegül Yıldız | PET-23…26, PET-73 (above) | **Complete** — five cycles recorded |
| P5 | Said Karahasanoğlu | PET-30 Audit / PET-31 dashboard domain tests | **Open** — add Red/Green row when first failing domain test lands |

Bootstrap note: `SmokeTests` ([`3c795b4`](https://github.com/gulfemsolak/pet-adoption-site/commit/3c795b4), Gülfem) only proves the runner starts; it is **not** counted as a domain Red/Green cycle for PET-75.

### Template for a new row

```markdown
| PET-xx | `TestClassName` | <one sentence: missing behaviour at Red> | [`redsha`](https://github.com/gulfemsolak/pet-adoption-site/commit/redsha) | [`greensha`](https://github.com/gulfemsolak/pet-adoption-site/commit/greensha) | <refactor sha or note> | <Full name> (P#) |
```

### PET-11 local verification

The .NET 10 build succeeded. VSTest's localhost connection was blocked in this environment (socket error 10013), so the compiled xUnit tests were invoked in-process. Red: 72/75 passed. Green and Refactor: 73/75 passed, including all six submission cases. The same two placement-page tests failed in both snapshots because the local process could not write ASP.NET Core data-protection keys.

### PET-12 local verification

The .NET 10 build succeeded. Compiled xUnit tests were invoked in-process because VSTest could not connect over localhost in this environment. Red: 78/83 passed. Green and Refactor: 81/83 passed, including all 14 submission cases. The same two placement-page cases failed in both runs due to ASP.NET Core data-protection key write permissions.

### PET-13 local verification

The .NET 10 build succeeded. The compiled xUnit tests were invoked in-process because localhost VSTest connections are blocked in this environment. Red: 81/86 passed. Green: 84/86 passed. Refactor: 85/87 passed, including all application workflow and submission cases. The same two placement-page cases failed in each run due to ASP.NET Core data-protection key write permissions.

### PET-66 local verification

The .NET 10 build succeeded. The xUnit cases were invoked in-process because VSTest loopback is restricted in this environment. Red: the targeted receipt case failed on its route assertion. Green: 85 of 87 cases passed, including all submission and workflow cases. Two existing placement-page cases failed due to local ASP.NET Core data-protection key write permissions.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-02 | PET-75: added Red-failure explanation + Red/Green output columns; team coverage table for all five members. | Ayşegül Yıldız |
| 2026-12-03 | Merged `main`: kept attributable format; added PET-73 eligibility cycle. | Ayşegül Yıldız |
| 2026-12-03 | PET-3: added animal create/edit Red/Green/Refactor cycle; P1 coverage marked Complete. | Gülfem Solak |
| 2026-12-03 | PET-5: added animal status transition Red/Green/Refactor cycle. | Gülfem Solak |
| 2026-12-04 | PET-11: recorded submission persistence Red, Green and Refactor. | Ayşe Yılmaz |
| 2026-12-04 | PET-12: recorded duplicate application Red, Green and Refactor. | Ayşe Yılmaz |
| 2026-12-04 | PET-13: recorded application status workflow Red, Green and Refactor. | Ayşe Yılmaz |
| 2026-12-06 | PET-66: recorded dedicated confirmation page Red and Green evidence. | Ayşe Yılmaz |
| 2026-12-09 | PET-4: added animal listing/detail Red/Green/Refactor cycle (Person 1 API integration test). | Gülfem Solak |
