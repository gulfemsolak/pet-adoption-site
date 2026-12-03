# 3-week plan import and board cleanup (PET-71 / NEW-16)

Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

Recorded: 2026-12-02  
Owner: Person 4 – Ayşegül Yıldız  
Source plan: team 3-week PDF / Jira import CSV (Week 1 due 2026-12-06).

## Acceptance checklist

| Criterion | Status | Evidence |
|-----------|--------|----------|
| New cards created from the plan CSV | Done | PET-60 … PET-81 created (UI-*, NEW-* plan rows mapped to PET keys). |
| Existing cards updated (assignee, labels, due date, summary) | Done | Week labels `w1`/`w2`/`w3`, person labels, due dates and assignees applied from the plan. |
| PET-23, PET-24, PET-25, PET-26, PET-50 moved to **Done** with PR links | Done | All five are **Done**. Placement implementation landed via [PR #3](https://github.com/gulfemsolak/pet-adoption-site/pull/3) (`development_aysegul`), which includes the PET-23/24/25/26/50 commits on `main`. |
| Old week labels (`w4`, `w5`) removed | Done | Jira search `labels in (w4, w5)` returns **0** issues (checked 2026-12-02). |

## Created plan cards (sample mapping)

Plan IDs were imported as new PET tasks, including Ayşegül’s Week 1 leftovers:

| Plan ID | Jira key | Summary |
|---------|----------|---------|
| NEW-07 | PET-70 | Record the Definition of Done and board policies |
| NEW-16 | PET-71 | Import the 3-week plan into Jira and clean up the board |

Full Week 1–3 assignments remain on the board under labels `w1`, `w2`, `w3`.

## Placement cards already Done

| Key | Summary | Status | Link / commits |
|-----|---------|--------|----------------|
| PET-23 | Implement Placement Finalization Workflow | Done | PR #3 / commits `57822ee`, `a7dd94c`, `e056eb1`, `0072afb` |
| PET-24 | Prevent Duplicate Confirmed Placements | Done | Same PR #3 / shared with PET-23 commits |
| PET-25 | Handle Concurrent Applications and Placement Attempts | Done | PR #3 / `c250eb8`, `3b8b49f`, `2cc3575` |
| PET-26 | Validate Placement State Transitions | Done | PR #3 / `5abd93b`, `b36b056`, `2a7f53b` |
| PET-50 | Write the placement requirements and consistency specification | Done | PR #3 / `b4c403b`, `dcdd465` |

## Related Week 1 Ayşegül cards

| Key | Status at record time | Notes |
|-----|----------------------|-------|
| PET-22 | Review / Done path | WIP evidence in `kanban-board-config.md`; PR #9 |
| PET-49 | Review (PR open) | Jira–GitHub evidence; PR #10 |
| PET-70 | In Progress (PR open) | `board-policies.md`; PR #12 |
| PET-71 | This card | This document |

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-02 | Recorded import/cleanup verification for PET-71. | Ayşegül Yıldız |
