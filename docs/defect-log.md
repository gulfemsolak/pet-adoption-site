# Defect Log

| ID | Date found | Description | Severity | Found by | Card | Status | Fixed in |
|----|------------|-------------|----------|----------|------|--------|----------|
| DEF-001 | 2026-12-03 | Default API registers `UnconfiguredPlacementEligibilityPolicy`, so every finalize call returns `503 placement_eligibility_unavailable` until a real eligibility policy is wired. Staff cannot complete placements in the stock host. | High | Ayşegül YILDIZ (fault injection FI-05) | PET-33 | Open (fix on PET-73) | pending PET-73 merge |
| DEF-002 | 2026-12-03 | Verified defence: empty `AnimalId`/`ApplicationId` are rejected with validation `400` (not a product bug; logged as tested failure outcome). | Low | Ayşegül YILDIZ | PET-33 | Closed (working as designed) | n/a — FI-01 |
| DEF-003 | 2026-12-03 | Verified defence: duplicate confirmed placement returns `409 duplicate_placement` under sequential and concurrent load. | Low | Ayşegül YILDIZ | PET-33 | Closed (working as designed) | n/a — FI-03 / FI-04 |
| DEF-004 | 2026-12-13 | CI pipeline failure (controlled exercise): `build-test` failed at the Test step because `PipelineExerciseTests` expected a wrong CI job name on purpose; `docker-image` was skipped. | Low | Gülfem Solak | PET-42 | Closed | `edd4da8` |
| DEF-005 | 2026-12-06 | Test project namespace mismatch during CI build (`PetAdoption.Domain.Audit` referenced instead of `PetAdoption.Core`). | Medium | Said Karahasanoğlu | PET-30 / PET-52 | Closed | PR #36 (`76ea51f`) |
| DEF-006 | 2026-12-15 | The Staff Dashboard (`/Dashboard`) opens without staff sign-in and lists pending applications with applicant emails, application ids and animal ids. | High | Gülfem Solak (PET-81 setup trial 2) | PET-79 | Open | – |
| DEF-007 | 2026-12-15 | Application History (`/Applications/History`) stays empty after staff approve or reject an application: decisions are never written to `ApplicationHistoryService`. | Medium | Gülfem Solak (PET-81 setup trial 2) | PET-79 | Open | – |

## DEF-001 reproduction

1. Run API from `main` with default DI (`AddPlacementApi`).
2. `POST /api/placements` with any non-empty animal/application GUIDs.
3. **Expected (after integration):** eligibility check against approved applications.
4. **Actual on `main`:** `503` with `code=placement_eligibility_unavailable`.
5. **Fix verification:** PET-73 replaces default policy with `ApprovedApplicationEligibilityPolicy`; without an Approved decision the API returns `422 ineligible_application` instead of `503`.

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

## DEF-007 reproduction

Found on `main` at `dfeecc3` during the PET-81 setup trial.

1. Sign in through **Staff Review** with the fake access code.
2. Open a seeded application that is **Under Review** (`5eed0000-0000-4000-8000-0000000000a2`), enter a **Decision reason** and click **Reject**.
3. The status changes to **Rejected**. Open **Dashboard → View Application History** (or `/Applications/History?applicationId=5eed0000-0000-4000-8000-0000000000a2`).
4. **Expected:** one entry with **User**, **Date / Time (UTC)**, **Decision** = Rejected and the **Reason**.
5. **Actual:** "No application history entries recorded yet." No code in `src/PetAdoption.Api` calls `ApplicationHistoryService.RecordDecision`, so the history page only ever reads an empty list.
