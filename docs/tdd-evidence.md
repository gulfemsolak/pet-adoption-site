# TDD Evidence

| Card | Test | Red (commit) | Green (commit) | Refactor (commit) | Author |
|------|------|--------------|----------------|-------------------|--------|
| PET-26 | `PlacementStateTransitionTests` | `5abd93b` | `b36b056` | `2a7f53b` | Ayşegül YILDIZ |
| PET-23 / PET-24 | `PlacementFinalizationServiceTests` | `57822ee` | `a7dd94c` | Planned after repository integration | Ayşegül YILDIZ |
| PET-25 | `ConcurrentPlacementFinalizationTests` | `c250eb8` | `3b8b49f` | Planned after persistent repository integration | Ayşegül YILDIZ |
| PET-23 | `PlacementApiTests` | `e056eb1` | `0072afb` | API endpoint, DTO and DI boundaries kept in Placement API adapters | Ayşegül YILDIZ |
| PET-73 | `ApprovedApplicationEligibilityTests` | Red locally (compile fail before policy/store) | pending-after-commit | Eligibility reads Person 3 `DecisionOutcome.Approved` via decision store | Ayşegül YILDIZ |
