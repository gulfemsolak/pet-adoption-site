# Placement integrity and Kanban — epic evidence (PET-38)

Recorded: **2026-12-16**  
Owner: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

This epic groups Person 4’s placement domain work and the Kanban / process delivery cards. It does not add product code; it records that every child card already has evidence on `main` (code, tests, or `docs/`).

## Scope (from Jira)

Placement finalization, one confirmed home per animal, valid transitions, the Kanban board and metrics.

## Child cards

| Key | Summary | Evidence | Board (2026-12-16) |
|-----|---------|----------|--------------------|
| PET-50 | Write the placement requirements and consistency specification | [`placement-specification.md`](./placement-specification.md) ([#3](https://github.com/gulfemsolak/pet-adoption-site/pull/3)) | Done |
| PET-23 | Implement Placement Finalization Workflow | `src/PetAdoption.Core/Placement/`, API adapters, tests ([#3](https://github.com/gulfemsolak/pet-adoption-site/pull/3)) | Done |
| PET-24 | Prevent Duplicate Confirmed Placements | Same domain + uniqueness tests ([#3](https://github.com/gulfemsolak/pet-adoption-site/pull/3)) | Done |
| PET-25 | Handle Concurrent Applications and Placement Attempts | `ConcurrentPlacementFinalizationTests` ([#3](https://github.com/gulfemsolak/pet-adoption-site/pull/3)) | Done |
| PET-26 | Validate Placement State Transitions | `PlacementStateTransitionTests` ([#3](https://github.com/gulfemsolak/pet-adoption-site/pull/3)) | Done |
| PET-73 | Connect placement eligibility to approved applications | Eligibility policy + tests ([#22](https://github.com/gulfemsolak/pet-adoption-site/pull/22)) | Done |
| PET-74 | Build placement finalize page and status badges | Finalize page + badges ([#24](https://github.com/gulfemsolak/pet-adoption-site/pull/24)) | Done |
| PET-22 | Configure Jira Kanban Board and WIP Limits | [`kanban-board-config.md`](./kanban-board-config.md) ([#9](https://github.com/gulfemsolak/pet-adoption-site/pull/9)) | Done |
| PET-70 | Record the Definition of Done and board policies | [`board-policies.md`](./board-policies.md) ([#12](https://github.com/gulfemsolak/pet-adoption-site/pull/12)) | Done |
| PET-71 | Import the 3-week plan into Jira and clean up the board | [`board-plan-import.md`](./board-plan-import.md) ([#13](https://github.com/gulfemsolak/pet-adoption-site/pull/13)) | Done |
| PET-49 | Connect Jira work items to GitHub commits and pull requests | [`jira-github-integration.md`](./jira-github-integration.md) ([#10](https://github.com/gulfemsolak/pet-adoption-site/pull/10)) | Done |
| PET-72 | Draw the tool integration diagram | [`tool-integration.md`](./tool-integration.md) ([#15](https://github.com/gulfemsolak/pet-adoption-site/pull/15)) | Done |
| PET-51 | Record the first Kanban metrics snapshot | [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md) ([#16](https://github.com/gulfemsolak/pet-adoption-site/pull/16)) | Done |
| PET-27 | Track Weekly Kanban Metrics and Resolve Bottleneck | [`kanban-metrics-bottleneck-2026-12-08.md`](./kanban-metrics-bottleneck-2026-12-08.md) ([#39](https://github.com/gulfemsolak/pet-adoption-site/pull/39)) | Done |
| PET-28 | Prepare Final Kanban Metrics and Board Evidence | [`kanban-final-metrics-2026-12-08.md`](./kanban-final-metrics-2026-12-08.md), [`evidence/kanban-board-2026-12-08.png`](./evidence/kanban-board-2026-12-08.png) ([#40](https://github.com/gulfemsolak/pet-adoption-site/pull/40)) | Done |
| PET-75 | Make the TDD evidence attributable | [`tdd-evidence.md`](./tdd-evidence.md) ([#14](https://github.com/gulfemsolak/pet-adoption-site/pull/14)) | Done |
| PET-76 | Coordinate the integrated progress report | [`integrated-progress-report.md`](./integrated-progress-report.md) ([#41](https://github.com/gulfemsolak/pet-adoption-site/pull/41)) | Done |
| PET-77 | Record process improvement #2 with before/after evidence | [`process-improvement-2-2026-12-08.md`](./process-improvement-2-2026-12-08.md) ([#42](https://github.com/gulfemsolak/pet-adoption-site/pull/42)) | Done |
| PET-78 | Automate three acceptance scenarios for the main workflow | [`acceptance-scenarios-pet-78.md`](./acceptance-scenarios-pet-78.md) ([#43](https://github.com/gulfemsolak/pet-adoption-site/pull/43)) | Done |

## Epic completion rule

PET-38 may move to **Done** when:

1. This index file is on `main`, and  
2. Every child row above remains **Done** with evidence on `main` (already true as of 2026-12-16).

Until the index merges, the epic stays open; children already Done are not reopened.

## Related working agreements

- [`board-policies.md`](./board-policies.md)  
- [`kanban-board-config.md`](./kanban-board-config.md)  
- [`placement-specification.md`](./placement-specification.md)

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-16 | Epic evidence index for PET-38 placement + Kanban children. | Ayşegül Yıldız |
