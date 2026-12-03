# Fault Injection (PET-33 / TST-03)

Recorded: 2026-12-03  
Owner: Person 4 – Ayşegül Yıldız  
Harness: `dotnet test` placement suites on `main` (`77ee022`)

## Scenarios

| ID | Fault injected | Entry point | Expected defence | Actual outcome | Result |
|----|----------------|-------------|------------------|----------------|--------|
| FI-01 | Finalize with empty `AnimalId` | `POST /api/placements` | `400` validation problem | `400` (`PlacementApiTests.Finalize_WhenAnimalIdIsEmpty_ReturnsValidationProblem`) | Pass / defended |
| FI-02 | Finalize ineligible application | `PlacementFinalizationService` / API | Reject as ineligible (`422` / domain exception) | `IneligiblePlacementApplicationException` → API `422` `ineligible_application` | Pass / defended |
| FI-03 | Second confirmed placement on same animal | Domain + API | Conflict / unique confirmed placement | `DuplicateConfirmedPlacementException` → API `409` `duplicate_placement` | Pass / defended |
| FI-04 | 20 concurrent finalize attempts, one animal | Domain + API | Exactly one confirmed | 1 created + 19 duplicate (unit + API tests) | Pass / defended |
| FI-05 | Default API eligibility not configured | `POST /api/placements` with stock DI | Placement blocked until review integration exists | `503` `placement_eligibility_unavailable` (`UnconfiguredPlacementEligibilityPolicy`) | See DEF-001 |

Automated evidence lives in:

- `PlacementApiTests`
- `PlacementFinalizationServiceTests`
- `ConcurrentPlacementFinalizationTests`

## Notes

- No new production code was required for PET-33; the card records injected failures and outcomes.
- DEF-001 documents that the default API host cannot finalize placements until an eligibility policy is configured (addressed on PET-73).
