# Board review — PET-56 / TEAM-03 (13 December slot)

Held: **2026-12-08 Europe/Istanbul** (early record for the W2 Sunday board-review card)  
Recorder: Person 4 – Ayşegül Yıldız (team coordinator pull; card was unassigned)  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

WIP policy: [`kanban-board-config.md`](./kanban-board-config.md) — Ready 6, In Progress 5, Review 3.

## 1. Column counts vs WIP limits

| Column | Count (2026-12-08) | Limit | Status |
|--------|-------------------:|------:|--------|
| Backlog | 33+ | none | Inventory |
| Ready | 1 (PET-56 during pull) | 6 | Under limit |
| In Progress | 0–1 | 5 | Under limit |
| Review | **4** | **3** | **Over limit (+1)** |
| Done | 43+ | none | — |

### Review cards at review time

| Key | Summary | Assignee | Open PR |
|-----|---------|----------|---------|
| PET-27 | Weekly metrics + Review-queue bottleneck | Ayşegül | [#39](https://github.com/gulfemsolak/pet-adoption-site/pull/39) |
| PET-28 | Final Kanban metrics pack | Ayşegül | [#40](https://github.com/gulfemsolak/pet-adoption-site/pull/40) |
| PET-46 | Final SRS + customer approval | Ayşe | (Ayşe’s PR) |
| PET-66 | Application form + confirmation | Ayşe | merged / card still in Review |

## 2. Blocked cards older than one day

No cards labelled `blocked` at review time. Discussed: keep using the blocked-work rule in [`board-policies.md`](./board-policies.md) when a dependency stalls more than half a day.

## 3. Improvement decision (written on the card)

**Decision:** Do not move additional cards into **Review** until Review is back to ≤3. Prefer Gülfem approve/merge of PET-27/PET-28 and clearing PET-46/PET-66 before opening more Review-bound work. This reinforces the PET-27 Review-queue rule and the PET-77 mergeability check.

## 4. Pull-request review rota (this week)

| Role | Person |
|------|--------|
| Default reviewer for team PRs | **Gülfem** |
| Reviewer for Gülfem’s PRs | **Ayşe** |
| Open Ayşegül PRs waiting | #39 (PET-27), #40 (PET-28) — leave for Gülfem; do not self-merge |

Rota checked: yes. No change to the default reviewer assignment.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-08 | Board review recorded for PET-56 with WIP comparison, blocked check, improvement, rota. | Ayşegül Yıldız |
