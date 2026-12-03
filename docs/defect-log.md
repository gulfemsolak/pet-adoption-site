# Defect Log

| ID | Date found | Description | Severity | Found by | Card | Status | Fixed in |
|----|------------|-------------|----------|----------|------|--------|----------|
| DEF-001 | 2026-12-03 | Default API registers `UnconfiguredPlacementEligibilityPolicy`, so every finalize call returns `503 placement_eligibility_unavailable` until a real eligibility policy is wired. Staff cannot complete placements in the stock host. | High | Ayşegül YILDIZ (fault injection FI-05) | PET-33 | Open (fix on PET-73) | pending PET-73 merge |
| DEF-002 | 2026-12-03 | Verified defence: empty `AnimalId`/`ApplicationId` are rejected with validation `400` (not a product bug; logged as tested failure outcome). | Low | Ayşegül YILDIZ | PET-33 | Closed (working as designed) | n/a — FI-01 |
| DEF-003 | 2026-12-03 | Verified defence: duplicate confirmed placement returns `409 duplicate_placement` under sequential and concurrent load. | Low | Ayşegül YILDIZ | PET-33 | Closed (working as designed) | n/a — FI-03 / FI-04 |

## DEF-001 reproduction

1. Run API from `main` with default DI (`AddPlacementApi`).
2. `POST /api/placements` with any non-empty animal/application GUIDs.
3. **Expected (after integration):** eligibility check against approved applications.
4. **Actual on `main`:** `503` with `code=placement_eligibility_unavailable`.
5. **Fix verification:** PET-73 replaces default policy with `ApprovedApplicationEligibilityPolicy`; without an Approved decision the API returns `422 ineligible_application` instead of `503`.

## DEF-002 / DEF-003 notes

These rows satisfy “record tested failures and outcomes” when no additional product bugs were found beyond DEF-001. Reproduction is the existing xUnit tests named in `docs/fault-injection.md`.
