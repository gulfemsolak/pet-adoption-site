# Placement Specification

## Form-based specification

| Field | Value |
|-------|-------|
| ID | PLC-FS-01 |
| Name | Finalize placement |
| Actor | Authorized shelter staff |
| Preconditions | The animal and application exist; the application satisfies the placement eligibility policy (Approved, with a `Cleared` pre-placement review that has a reason); the animal has no confirmed placement. |
| Inputs | Animal ID, application ID, confirmation timestamp |
| Processing | Create a pending placement, move it to Confirmed, and atomically store it only if no confirmed placement exists for the animal. |
| Success result | One confirmed placement is stored and returned. The animal-status integration may then move the animal to Adopted. |
| Failure results | Reject an ineligible application, a missing, incomplete or `Not Cleared` pre-placement review, duplicate confirmed placement, empty identifier, or invalid placement-state transition. |
| Postconditions | At most one confirmed placement exists for the animal. |

## Scenario: conflicting second placement

1. Authorized staff finalizes an eligible application for an animal.
2. The system stores one confirmed placement.
3. Staff or another request attempts to confirm a different application for
   the same animal.
4. The repository's atomic uniqueness operation rejects the second write.
5. The system returns a duplicate-placement error and retains the first
   confirmed placement unchanged.

## Ownership boundaries

- Person 1 owns animal statuses. Placement requests the `Adopted` transition;
  it does not define a second animal-status model.
- Person 2 owns application submission and application statuses. Placement
  consumes an eligibility policy instead of redefining those states.
- Person 3 owns staff authorization, approval decisions, and the additional
  review gate. Those rules are supplied through the eligibility policy.
- Person 4 owns placement states, finalization, uniqueness, and concurrent
  placement integrity.

## Current persistence limitation

`InMemoryPlacementRepository` enforces atomic uniqueness inside one running
application process and supports the concurrency test. It is not durable. When
the team adds the database adapter, that adapter must enforce a unique
constraint on confirmed placement by animal; an application-level
check-then-insert is not sufficient across multiple processes.
