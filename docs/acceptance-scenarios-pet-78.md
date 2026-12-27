# Main Workflow Acceptance Scenarios (PET-78 / NEW-14)

Owner: Person 4 – Ayşegül Yıldız  
Recorded: **2026-12-08**  
Automated in CI via [`MainWorkflowAcceptanceTests`](../tests/PetAdoption.Tests/Acceptance/MainWorkflowAcceptanceTests.cs).

| # | Scenario | Requirement IDs | Test method |
|---|----------|-----------------|-------------|
| 1 | apply → review → approve → pre-placement review (PET-21) → place | APP-UR-01, APP-SR-03, PLC-UR-01, PLC-SR-01, PLC-SR-04 | `Scenario_ApplyReviewApprovePlace_ConfirmsPlacement` |
| 2 | competing placement (second finalize conflicts) | PLC-SR-02, PLC-NFR-01 | `Scenario_CompetingPlacement_SecondRequestConflicts` |
| 3 | unauthorized decision denied; status unchanged | AUTH-SR-02, AUTH-UR-01 | `Scenario_UnauthorizedDecision_IsDeniedAndLeavesStatusUnchanged` |

Acceptance criteria: all three tests pass in GitHub Actions `build-test`; each scenario names requirement IDs in the test summary above and in XML doc comments on the test class.
