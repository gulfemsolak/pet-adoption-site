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
| PET-11 | `SubmitPageTests.ValidSubmission_PersistsApplicationAfterHostStops` | A valid submission returned a receipt, but the application disappeared when the host stopped. | `2e9cf5e` - restart test failed because there was no database file. | `dd88973` - restart test passed and verified the receipt reference, animal ID, applicant email, reason, timestamp and Submitted status after creating a new host. | `a7fd082` - test host configuration isolated in a dedicated factory. | Ayşe Yılmaz (P2) |
| PET-12 | `SubmitPageTests` | Duplicate submissions received success redirects, including when two hosts shared one database. | `cd913d9` - both active-state rejection cases and the concurrent case failed. | `acee878` - all submission cases passed. | `1561167` - shared test setup for seeded applications. | Ayşe Yılmaz (P2) |
| PET-13 | `ApplicationWorkflowPageTests` | Applicants could not see or withdraw applications, and staff review and decision transitions had no application status page. | `7b98f84` - three workflow cases failed because workflow routes were missing. | `461fc35` - all three workflow cases passed. | `fd403c7` - verified permissions, decision reason validation, restart persistence, and the complete transition matrix. | Ayşe Yılmaz (P2) |
| PET-66 | `SubmitPageTests.ValidSubmission_StoresApplicationAndShowsReceiptWithoutResubmission` | A valid POST redirected to the blank submission form instead of a dedicated confirmation page. | `90803de` - the redirect-path assertion failed. | `470207a` - the receipt shows Submitted, survives refresh, and requires the submitting browser's receipt cookie. Duplicate errors remain on the form. | No separate refactor was required. | Ayşe Yılmaz (P2) |
| PET-26 | `PlacementStateTransitionTests` | Pending placement could not enforce Confirm/Cancel rules; invalid transitions were not rejected with `InvalidPlacementTransitionException`. | Commit [`5abd93b`](https://github.com/gulfemsolak/pet-adoption-site/commit/5abd93b) — failing tests added before domain API existed (`dotnet test` fails: type/member missing). | [`b36b056`](https://github.com/gulfemsolak/pet-adoption-site/commit/b36b056) | [`2a7f53b`](https://github.com/gulfemsolak/pet-adoption-site/commit/2a7f53b) | Ayşegül YILDIZ (P4) |
| PET-23 / PET-24 | `PlacementFinalizationServiceTests` | No finalization path: eligible apps were not confirmed; ineligible apps and duplicate confirmed placements were not rejected. | [`57822ee`](https://github.com/gulfemsolak/pet-adoption-site/commit/57822ee) — failing service tests. | [`a7dd94c`](https://github.com/gulfemsolak/pet-adoption-site/commit/a7dd94c) | Deferred until persistent repository integration | Ayşegül YILDIZ (P4) |
| PET-25 | `ConcurrentPlacementFinalizationTests` | Concurrent confirmations for one animal could both succeed; uniqueness was not atomic under competition. | [`c250eb8`](https://github.com/gulfemsolak/pet-adoption-site/commit/c250eb8) — failing concurrency test. | [`3b8b49f`](https://github.com/gulfemsolak/pet-adoption-site/commit/3b8b49f) | Deferred until durable DB unique constraint | Ayşegül YILDIZ (P4) |
| PET-23 | `PlacementApiTests` | HTTP API did not expose finalize placement or map domain errors to status codes. | [`e056eb1`](https://github.com/gulfemsolak/pet-adoption-site/commit/e056eb1) — failing API integration tests. | [`0072afb`](https://github.com/gulfemsolak/pet-adoption-site/commit/0072afb) | API DTO/DI kept in Placement adapters | Ayşegül YILDIZ (P4) |
| PET-73 | `ApprovedApplicationEligibilityTests` | Placement could finalize without a staff **Approved** decision; eligibility was unconfigured / not tied to Person 3 decisions. | Red locally (compile fail before policy/store existed) | [`10e3253`](https://github.com/gulfemsolak/pet-adoption-site/commit/10e3253) | Eligibility reads `DecisionOutcome.Approved` via decision store | Ayşegül YILDIZ (P4) |
| PET-17 | `AuthorizationTests` (4 tests, 5 cases) | There was no role check: `EnsureAuthorized` was only a stub, so Applicant and unknown roles were not rejected with `UnauthorizedAccessException` on staff-only operations, and allowed roles could not pass. | [`1b26b47`](https://github.com/gulfemsolak/pet-adoption-site/commit/1b26b47) — 5 failing cases against a stub (`dotnet test`: Failed 5, Passed 14, Total 19; `NotImplementedException`). | [`df8838c`](https://github.com/gulfemsolak/pet-adoption-site/commit/df8838c) — role rules implemented in `PetAdoption.Core`; `dotnet test`: Passed 19, Total 19. | No separate refactor commit. | Helin Harman (P3) |
| PET-21 | `PrePlacementReviewTests`, `PrePlacementReviewPageTests` | An approved application could be placed without the additional staff review: no review could be recorded, and a missing or Not Cleared review did not block the placement or explain why. | [`1671bbd`](https://github.com/gulfemsolak/pet-adoption-site/commit/1671bbd) — tests against a stub (`dotnet test`: Failed 23, Passed 144, Total 167). Two of the 23 are the PET-78 acceptance scenarios, which now include the review step. | [`941a393`](https://github.com/gulfemsolak/pet-adoption-site/commit/941a393) — review service, status page form and eligibility gate; `dotnet test`: Passed 167, Total 167. | No separate refactor commit. | Helin Harman (P3) |
| PET-3 | `AnimalServiceTests` | Animals could not be created or edited; missing name/species or age outside 0–30 was not rejected with `AnimalValidationException`, and unknown ids did not raise `AnimalNotFoundException`. | [`60dd004`](https://github.com/gulfemsolak/pet-adoption-site/commit/60dd004) — 15 failing tests against stubs (`dotnet test`: Failed 15, Passed 29, Total 44; `NotImplementedException`). | [`56bee53`](https://github.com/gulfemsolak/pet-adoption-site/commit/56bee53) — `dotnet test`: Passed 44, Total 44. | [`efc2f33`](https://github.com/gulfemsolak/pet-adoption-site/commit/efc2f33) — validation extracted into one `Validate`/`BuildValidAnimal` path; 44/44 green. | Gülfem Solak (P1) |
| PET-5 | `AnimalStatusTransitionTests` | Animals had no status: new animals were not `Available`, staff transitions were not enforced, invalid ones (e.g. Withdrawn → OnHold, Adopted → Available) were not rejected, and `Adopted` could not be restricted to placement finalization. | [`cd7ca40`](https://github.com/gulfemsolak/pet-adoption-site/commit/cd7ca40) — 25 failing tests against stubs (`dotnet test`: Failed 25, Passed 44, Total 69; `NotImplementedException`). | [`10b5d46`](https://github.com/gulfemsolak/pet-adoption-site/commit/10b5d46) — `dotnet test`: Passed 69, Total 69. | [`7054d25`](https://github.com/gulfemsolak/pet-adoption-site/commit/7054d25) — rules moved into one `AnimalStatusTransitions` table; 69/69 green. | Gülfem Solak (P1) |
| PET-4 | `AnimalQueryTests`, `AnimalApiTests` (**Person 1 integration test**) | Animals could not be listed or fetched: there was no list/get query and `GET /api/animals` and `GET /api/animals/{id}` returned 501, so Available-only listing, the empty list and the 404 for an unknown Id were missing. | [`caba9a5`](https://github.com/gulfemsolak/pet-adoption-site/commit/caba9a5) — 9 failing tests against stubs (`dotnet test`: Failed 9, Passed 92, Total 101; `NotImplementedException` and HTTP 501). | [`e24fe21`](https://github.com/gulfemsolak/pet-adoption-site/commit/e24fe21) — `dotnet test`: Passed 101, Total 101. | [`f4fb45e`](https://github.com/gulfemsolak/pet-adoption-site/commit/f4fb45e) — dev seed moved behind one `SeedFakeAnimalsInDevelopmentAsync` check, shared `Problem` helper, simpler status filter; 101/101 green. | Gülfem Solak (P1) |
| PET-79 (DEF-006) | `StaffDashboardAndHistoryTests.Dashboard_WithoutStaffSignIn_RedirectsToStaffSignIn` | An anonymous request to `/Dashboard` returned 200 and showed applicant emails instead of redirecting to Staff sign-in. | [`81605d1`](https://github.com/gulfemsolak/pet-adoption-site/commit/81605d1) — CI run [49622732048](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49622732048): Failed 1, Passed 137, Total 138 (expected 302, got 200). | [`0704e6d`](https://github.com/gulfemsolak/pet-adoption-site/commit/0704e6d) — staff-only attributes on the dashboard page; CI run [49623085920](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49623085920): 138/138. | No refactor needed. | Gülfem Solak (P1, fixing P5 code) |
| PET-79 (DEF-007) | `ApplicationHistoryRecordingTests` | Start review, Approve and Reject did not write Application History entries, so the history page stayed empty. | [`f83258a`](https://github.com/gulfemsolak/pet-adoption-site/commit/f83258a) — CI run [49623632539](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49623632539): Failed 2, Passed 140, Total 142 (0 history entries). | [`ccfe352`](https://github.com/gulfemsolak/pet-adoption-site/commit/ccfe352) — `StatusModel` records successful staff actions; CI run [49623927293](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49623927293): 142/142. | No refactor needed (one short block in `RunStaffAction`). | Gülfem Solak (P1, fixing P5 code) |
| PET-30 | `ApplicationHistoryAuditTests` (2 tests) | There was no application history service: a staff decision could not be recorded and read back with its actor, timestamp, decision and reason, and nothing refused the Applicant role when recording or reading history (`UnauthorizedAccessException` expected). | [`fd3c1d9`](https://github.com/gulfemsolak/pet-adoption-site/commit/fd3c1d9) — compile failure, not a failing assertion: `CS0234`, the `Domain` namespace does not exist in `PetAdoption`. | [`4189240`](https://github.com/gulfemsolak/pet-adoption-site/commit/4189240) added the service, but the solution **did not build** there (same `CS0234`): the file was in `src/PetAdoption.Domain`, which has no project file. After the namespace changes [`8db3afc`](https://github.com/gulfemsolak/pet-adoption-site/commit/8db3afc) and [`847f042`](https://github.com/gulfemsolak/pet-adoption-site/commit/847f042) (still not building), the tests first pass at [`76ea51f`](https://github.com/gulfemsolak/pet-adoption-site/commit/76ea51f), which adds the service to `PetAdoption.Core` — `dotnet test`: Passed 89, Total 89, including both PET-30 tests. | [`716a5e0`](https://github.com/gulfemsolak/pet-adoption-site/commit/716a5e0) — reason and application ID normalisation tidied; made before the first passing build, so it was not covered by a green run at that commit. [`bc77499`](https://github.com/gulfemsolak/pet-adoption-site/commit/bc77499) removed the unused `PetAdoption.Domain` file; 89/89 green. | Said Karahasanoğlu (P5) |

## Team coverage (all five members)

Acceptance (PET-75): every teammate must have **at least one** cycle in the table above (or in the open slots below once filled).

| Person | Member | First domain TDD card (planned) | Cycle status |
|--------|--------|----------------------------------|--------------|
| P1 | Gülfem Solak | PET-3 Animal create/edit, PET-5 Animal status, PET-4 Animal listing/detail (above) | **Complete** — PET-3, PET-5 and PET-4 Red/Green/Refactor cycles recorded; PET-4 `AnimalApiTests` is P1's API integration test |
| P2 | Ayşe Yılmaz | PET-11 Application submission | **Complete** - restart test covers persistence. |
| P3 | Helin Harman | PET-17 Authorization, PET-21 Pre-placement review (above) / PET-18 decisions | **Complete** — PET-17 and PET-21 Red/Green cycles recorded |
| P4 | Ayşegül Yıldız | PET-23…26, PET-73 (above) | **Complete** — five cycles recorded |
| P5 | Said Karahasanoğlu | PET-30 Audit (above) / PET-31 dashboard domain tests | **Complete** — PET-30 cycle recorded; tests first pass at `76ea51f` |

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

## Preserved Red commits

Checked on 2026-12-15 for PET-44 (release v1.0) against `origin/main` at
`562febc`: every Red SHA in the table above was looked up with
`git rev-parse` and `git merge-base --is-ancestor <sha> origin/main`.
Each reachable one gets an annotated tag `evidence/tdd/<card>-red`, so the
Red commit stays reachable even if a branch is deleted.

| Card | Red SHA (from the table above) | Author | Reachable from `main`? | Evidence tag |
|------|-------------------------------|--------|------------------------|--------------|
| PET-11 | `2e9cf5e` | Ayşe Yılmaz (P2) | Yes; verified on 2026-12-21. The persistence test failed on Red and passed on Green (`dd88973`). See [PR #29](https://github.com/gulfemsolak/pet-adoption-site/pull/29). | `evidence/tdd/PET-11-red` |
| PET-12 | `cd913d9` | Ayşe Yılmaz (P2) | Yes | `evidence/tdd/PET-12-red` |
| PET-13 | `7b98f84` | Ayşe Yılmaz (P2) | Yes | `evidence/tdd/PET-13-red` |
| PET-66 | `90803de` | Ayşe Yılmaz (P2) | Yes | `evidence/tdd/PET-66-red` |
| PET-26 | `5abd93b` | Ayşegül Yıldız (P4) | Yes | `evidence/tdd/PET-26-red` |
| PET-23 / PET-24 | `57822ee` | Ayşegül Yıldız (P4) | Yes | `evidence/tdd/PET-23-24-red` |
| PET-25 | `c250eb8` | Ayşegül Yıldız (P4) | Yes | `evidence/tdd/PET-25-red` |
| PET-23 (API) | `e056eb1` | Ayşegül Yıldız (P4) | Yes | `evidence/tdd/PET-23-api-red` |
| PET-73 | – ("Red locally", no commit) | Ayşegül Yıldız (P4) | **No SHA recorded** | – |
| PET-3 | `60dd004` | Gülfem Solak (P1) | Yes | `evidence/tdd/PET-3-red` |
| PET-5 | `cd7ca40` | Gülfem Solak (P1) | Yes | `evidence/tdd/PET-5-red` |
| PET-4 | `caba9a5` | Gülfem Solak (P1) | Yes | `evidence/tdd/PET-4-red` |
| PET-21 | `1671bbd` | Helin Harman (P3) | Yes; `dotnet test`: Failed 23, Passed 144, Total 167. | `evidence/tdd/PET-21-red` |

### Red commits on `main` that are not in the cycles table yet

Found with `git log origin/main` (commit messages with "failing", "red" or
test-only commits before a Green commit). Each was checked out in a separate
worktree and `dotnet test` was run at that commit: all are Red. They also get
an evidence tag. The owners should add a full cycle row above (the PET-30 and
PET-17 rows were added on 2026-12-26).

| Card | Red SHA | Author | `dotnet test` at that commit | Evidence tag |
|------|---------|--------|------------------------------|--------------|
| PET-17 | `1b26b47` "test(PET-17): add authorization tests and SRS section for AUTH-01" (Green: `df8838c`) | Helin Harman (P3) | Failed 5, Passed 14, Total 19 | `evidence/tdd/PET-17-red` |
| PET-30 | `fd3c1d9` "PET-30: add failing unit tests for application history and audit (Red)" (Green: `4189240`) | Said Karahasanoğlu (P5) | Build failed: `CS0234 … 'Domain' does not exist in the namespace 'PetAdoption'` | `evidence/tdd/PET-30-red` |
| PET-61 | `73b2994` "PET-61: add failing tests for animal pages" | Gülfem Solak (P1) | Failed 9, Passed 110, Total 119 | `evidence/tdd/PET-61-red` |
| PET-62 | `3838654` "PET-62: add tests for idempotent fake data seeding" | Gülfem Solak (P1) | Build failed: `CS0234 … 'Seed' does not exist`, `CS0246 … 'FakeDataSeeder' could not be found` | `evidence/tdd/PET-62-red` |
| PET-7 | `1efa401` "PET-7: add failing tests for versioned health and safe error logging" | Gülfem Solak (P1) | Failed 4, Passed 121, Total 125 | `evidence/tdd/PET-7-red` |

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
| 2026-12-15 | PET-44: added "Preserved Red commits" – reachability check of every Red SHA, evidence tag names, PET-11 SHA marked missing, five verified Red commits not yet in the table. | Gülfem Solak |
| 2026-12-15 | PET-79: added DEF-006 (dashboard sign-in) and DEF-007 (history recording) Red/Green cycles. | Gülfem Solak |
| 2026-12-21 | Confirmed the PET-11 Red, Green and Refactor SHAs from PR #29 and reran the persistence test at Red and Green. | Ayşe Yılmaz |
| 2026-12-26 | PET-30: recorded Said Karahasanoğlu's application history Red/Green/Refactor cycle after re-running the tests at each commit; P5 coverage marked Complete. | Gülfem Solak |
| 2026-12-26 | PET-17: recorded the authorization Red/Green cycle after re-running the tests at both commits; P3 coverage marked Complete. | Helin Harman |
| 2026-12-26 | PET-21: added the pre-placement review Red/Green cycle. | Helin Harman |
| 2026-12-27 | PET-44: pushed the PET-21 and PET-11 Red evidence tags and added PET-21 to "Preserved Red commits". | Gülfem Solak |
