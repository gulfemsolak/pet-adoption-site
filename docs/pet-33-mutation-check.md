# PET-33 mutation check (copy of `main`)

Recorded: **2026-12-26**  
Owner: Person 4 – Ayşegül Yıldız  
Card: [PET-33](https://aysegulyildizy.atlassian.net/browse/PET-33) (fault injection / TST-03)  
Base: `origin/main` at `6a7837e`

PET-33 already records injected *inputs* and defended outcomes in [`fault-injection.md`](./fault-injection.md). This follow-up shows the other half of the same card: a **small deliberate bug in a separate copy**, the existing test catching it, then the original code restored and the suite passing again.

The mutation was **not** committed. `main` stayed unchanged.

## Copy

```text
git worktree add --detach /tmp/pet-adoption-pet-33-copy origin/main
```

## Deliberate bug

File: `src/PetAdoption.Core/Placement/PlacementFinalizationService.cs`

The uniqueness guard was skipped after `TryAddConfirmedAsync`. If the repository refused a second confirmed placement, the service still returned the new record instead of throwing `DuplicateConfirmedPlacementException`.

```csharp
var wasAdded = await placementRepository.TryAddConfirmedAsync(
    placement,
    cancellationToken);

// mutation: ignore a refused write
_ = wasAdded;

return placement;
```

## Catching test

`PlacementFinalizationServiceTests.FinalizeAsync_WhenAnimalAlreadyHasConfirmedPlacement_RejectsDuplicate`

Command:

```text
dotnet test tests/PetAdoption.Tests/PetAdoption.Tests.csproj \
  --filter "FullyQualifiedName~PlacementFinalizationServiceTests.FinalizeAsync_WhenAnimalAlreadyHasConfirmedPlacement_RejectsDuplicate"
```

| Step | Copy state | Result | Log |
|------|------------|--------|-----|
| Baseline | Unmodified `main` copy | **Passed** 1/1 | (same suite as green) |
| Mutated | Duplicate throw removed | **Failed** 1/1 — `Assert.Throws() Failure: No exception was thrown` | [`evidence/pet-33/red.txt`](./evidence/pet-33/red.txt) |
| Restored | Original service file checked out | **Passed** 1/1 | [`evidence/pet-33/green.txt`](./evidence/pet-33/green.txt) |
| Full suite after restore | Same copy, still clean | **Passed** 145/145 | [`evidence/pet-33/green-full-suite.txt`](./evidence/pet-33/green-full-suite.txt) |

## What this shows

The uniqueness rule (one confirmed placement per animal, PET-24) is covered by an automated test. A one-line skip of that guard makes the test fail. Restoring the guard makes the same test, and the full suite, pass again.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-26 | Recorded copy-only mutation, failing test, restore, and green suite for PET-33. | Ayşegül Yıldız |
