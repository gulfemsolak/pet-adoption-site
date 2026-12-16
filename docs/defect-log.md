# Defect Log

| ID | Date found | Description | Severity | Found by | Card | Status | Fixed in |
|----|------------|-------------|----------|----------|------|--------|----------|
| DEF-001 | 2026-12-03 | Default API registers `UnconfiguredPlacementEligibilityPolicy`, so every finalize call returns `503 placement_eligibility_unavailable` until a real eligibility policy is wired. Staff cannot complete placements in the stock host. | High | Ayşegül YILDIZ (fault injection FI-05) | PET-33 | Closed | `10e3253` (PR #22) |
| DEF-002 | 2026-12-03 | Verified defence: empty `AnimalId`/`ApplicationId` are rejected with validation `400` (not a product bug; logged as tested failure outcome). | Low | Ayşegül YILDIZ | PET-33 | Closed (working as designed) | n/a — FI-01 |
| DEF-003 | 2026-12-03 | Verified defence: duplicate confirmed placement returns `409 duplicate_placement` under sequential and concurrent load. | Low | Ayşegül YILDIZ | PET-33 | Closed (working as designed) | n/a — FI-03 / FI-04 |
| DEF-004 | 2026-12-13 | CI pipeline failure (controlled exercise): `build-test` failed at the Test step because `PipelineExerciseTests` expected a wrong CI job name on purpose; `docker-image` was skipped. | Low | Gülfem Solak | PET-42 | Closed | `edd4da8` |
| DEF-005 | 2026-12-06 | Test project namespace mismatch during CI build (`PetAdoption.Domain.Audit` referenced instead of `PetAdoption.Core`). | Medium | Said Karahasanoğlu | PET-30 / PET-52 | Closed | PR #36 (`76ea51f`) |
| DEF-006 | 2026-12-15 | The Staff Dashboard (`/Dashboard`) opens without staff sign-in and lists pending applications with applicant emails, application ids and animal ids. | High | Gülfem Solak (PET-81 setup trial 2) | PET-79 | Closed | `0704e6d` (PR #69) |
| DEF-007 | 2026-12-15 | Application History (`/Applications/History`) stays empty after staff approve or reject an application: decisions are never written to `ApplicationHistoryService`. | Medium | Gülfem Solak (PET-81 setup trial 2) | PET-79 | Closed | `ccfe352` (PR #69) |

## DEF-001 reproduction

1. Run API from `main` with default DI (`AddPlacementApi`).
2. `POST /api/placements` with any non-empty animal/application GUIDs.
3. **Expected (after integration):** eligibility check against approved applications.
4. **Actual on `main` before PET-73:** `503` with `code=placement_eligibility_unavailable`.
5. **Fix verification:** PET-73 replaces default policy with `ApprovedApplicationEligibilityPolicy`; without an Approved decision the API returns `422 ineligible_application` instead of `503`.

**Verification (2026-12-16):** `PlacementApiTests.Finalize_WhenApplicationHasNoApproval_ReturnsUnprocessableEntity` starts the default host (`WebApplicationFactory<Program>`, no DI overrides) and asserts `422 ineligible_application`; PET-73's commit `10e3253` changed this test from the old `503 placement_eligibility_unavailable` expectation. `ApprovedApplicationEligibilityTests` (4 tests) cover the policy itself. All 5 pass on `main` at `954c17a` (`dotnet test -c Release`). `UnconfiguredPlacementEligibilityPolicy` still exists in `src/PetAdoption.Api/Placement/` but is no longer registered.

## DEF-002 / DEF-003 notes

These rows satisfy “record tested failures and outcomes” when no additional product bugs were found beyond DEF-001. Reproduction is the existing xUnit tests named in `docs/fault-injection.md`.

## DEF-004 CI failure

**Type:** Controlled exercise (no genuine failure on Person 1 branches by 13 Dec 2026). A search of the last 178 CI runs (`gh run list`) found failed runs only on `PET-30-application-history-audit`, which is not Person 1 work, so a deliberate failure was run as PET-42 allows.

| Item | Value |
|------|-------|
| Pull request | [#57 PET-42: capture one failing pipeline and the fix](https://github.com/gulfemsolak/pet-adoption-site/pull/57) |
| Failed commit (kept in history) | `8fdad95` — PET-42: exercise - add assertion that fails on purpose |
| Failed run | [CI run 49128390545](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49128390545) |
| Failing job / step | `build-test` › Test |
| Error line | `Failed PetAdoption.Tests.Ci.PipelineExerciseTests.CiWorkflow_KeepsTheRequiredBuildTestJobName` — `Assert.Contains() Failure: Sub-string not found` (Failed: 1, Passed: 119, Total: 120) |
| Cause | The test asserted that `ci.yml` contains the job name `build`, but the real job is `build-test` (wrong expected value on purpose). |
| `docker-image` job | **Skipped** — `needs: build-test` stopped packaging after the failure. |
| Fixing commit | `edd4da8` — PET-42: exercise - fix the deliberately failing assertion (the test now checks the real contract: `build-test` exists and `docker-image` needs it) |
| Next green run | [CI run 49128518646](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49128518646) — `build-test` pass, `docker-image` pass |

What this shows: a red test blocks the pull request check that branch protection requires, the image is not built from a failing commit, and the fix is a new commit (no force-push or squash), so the red run stays visible in the CI history.
## Defect Entry Template (TST-05)

Every new defect entry must document the following required fields:

- **Identifier:** Unique defect ID (`DEF-XXX`)
- **Severity:** `Critical`, `High`, `Medium`, or `Low`
- **Steps to Reproduce:** Ordered reproduction steps
- **Expected Result:** Expected system behavior per SRS / acceptance criteria
- **Actual Result:** Observed behavior during test execution
- **Status / Fixed in:** Current lifecycle state and fixing PR or commit

## DEF-005 reproduction

1. Place `ApplicationHistoryAudit.cs` outside `PetAdoption.Core` while referencing `PetAdoption.Domain.Audit` in `ApplicationHistoryAuditTests.cs`.
2. Trigger GitHub Actions `CI / build-test` (`dotnet build -c Release --no-restore`).
3. **Expected:** `PetAdoption.Tests` resolves `ApplicationHistoryService` and compiles cleanly.
4. **Actual:** Build failed with `error CS0234: The type or namespace name 'Domain' does not exist in the namespace 'PetAdoption'`.

## DEF-006 reproduction

Found on `main` at `dfeecc3` (Docker Compose, Development, fake seed data) during the PET-81 setup trial.

1. Start the app (`docker compose up --build -d`) and submit one fake application on **Apply** (for example `test.applicant.ada@example.com`).
2. In a browser that is **not** signed in as staff, open `/Dashboard`.
3. **Expected:** like **Application review** and **Application History**, the page is staff-only and sends you to **Staff sign-in** (`[Authorize(Roles = Staff,Admin)]`); applicant emails are never shown to the public.
4. **Actual:** HTTP 200. **Staff Dashboard** lists **Pending Applications** with **Application ID**, **Animal ID** and **Applicant Email** (`test.applicant.ada@example.com`).

### DEF-006 fix and verification

| Item | Value |
|------|-------|
| Cause | `Dashboard/IndexModel` had no `[Authorize]` attribute, unlike **Application review** and **Application History**; the existing tests called `/Dashboard` anonymously and expected the email. |
| Fix | `0704e6d` – `[Authorize(Roles = Staff,Admin)]` and `[ResponseCache(NoStore)]` on the dashboard page; the two tests that encoded the bug now sign in as staff first. |
| Red | `81605d1` – CI run [49622732048](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49622732048): `build-test` failed, Failed 1 (`Dashboard_WithoutStaffSignIn_RedirectsToStaffSignIn`: expected 302, got 200), Passed 137; `docker-image` skipped |
| Green | `0704e6d` – CI run [49623085920](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49623085920): `build-test`, `docker-image`, `deploy-test` pass; 138/138 |
| Tests | `StaffDashboardAndHistoryTests.Dashboard_WithoutStaffSignIn_RedirectsToStaffSignIn` (new), `Dashboard_ForSignedInStaff_DisplaysAnimalStatusCountsAndPendingApplications` (renamed, signs in), `SharedLayoutTests` `/Dashboard` cases (sign in first) |
| Hand check | 2026-12-15, `dotnet run` with a fake code: anonymous `/Dashboard` → `302` to `/Applications/StaffSignIn?ReturnUrl=%2FDashboard`, no email in the response; after sign-in the dashboard shows the counts and pending applications |

## DEF-007 reproduction

Found on `main` at `dfeecc3` during the PET-81 setup trial.

1. Sign in through **Staff Review** with the fake access code.
2. Open a seeded application that is **Under Review** (`5eed0000-0000-4000-8000-0000000000a2`), enter a **Decision reason** and click **Reject**.
3. The status changes to **Rejected**. Open **Dashboard → View Application History** (or `/Applications/History?applicationId=5eed0000-0000-4000-8000-0000000000a2`).
4. **Expected:** one entry with **User**, **Date / Time (UTC)**, **Decision** = Rejected and the **Reason**.
5. **Actual:** "No application history entries recorded yet." No code in `src/PetAdoption.Api` calls `ApplicationHistoryService.RecordDecision`, so the history page only ever reads an empty list.

### DEF-007 fix and verification

| Item | Value |
|------|-------|
| Cause | The PET-79 pages read `ApplicationHistoryService`, but no page wrote to it: Start review, Approve and Reject on **Application status** changed the status without calling `RecordDecision`. |
| Fix | `ccfe352` – `StatusModel` (page layer only, no `PetAdoption.Core` change) calls `RecordDecision` after a successful staff action, with the application id, the new status (`Under Review` / `Approved` / `Rejected`), the decision reason, the UTC time and the role as actor (the access-code sign-in has no user name). Failed actions (409, 400) and the applicant's Withdraw add no entry. |
| Red | `f83258a` – CI run [49623632539](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49623632539): `build-test` failed, Failed 2 (`RejectWithReason_AddsHistoryEntryWithUserTimeDecisionAndReason`, `Approve_AddsApprovedEntry`), Passed 140 |
| Green | `ccfe352` – CI run [49623927293](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49623927293): `build-test`, `docker-image`, `deploy-test` pass; 142/142 |
| Tests | `tests/PetAdoption.Tests/Applications/ApplicationHistoryRecordingTests.cs` (4 tests, incl. `FailedDecision_DoesNotAddEntry`, `ApplicantWithdraw_DoesNotAddEntryOrFail`) |
| Hand check | 2026-12-15, `dotnet run` with a fake code: Reject `…a2` with a reason → **Application History** shows `Staff`, `2026-12-15 19:12`, `Rejected`, the reason |
| Limitation | History is kept in memory (singleton) and is lost when the app restarts; persistence is out of scope for v1.0. |
