# Final Kanban Metrics and Board Evidence (PET-28 / KAN-03)

Prepared: **2026-12-08 Europe/Istanbul**  
Owner: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

This pack is the delivery-facing metrics summary for course evidence. It consolidates:

- First snapshot: [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md) (PET-51)
- Bottleneck + improvement: [`kanban-metrics-bottleneck-2026-12-08.md`](./kanban-metrics-bottleneck-2026-12-08.md) (PET-27; PR open at write time)
- WIP policy: [`kanban-board-config.md`](./kanban-board-config.md)
- Working agreement: [`board-policies.md`](./board-policies.md)

Board capture: [`evidence/kanban-board-2026-12-08.png`](./evidence/kanban-board-2026-12-08.png)

> Note: PET-28 is the final evidence pack. Figures below are as of **2026-12-08**. If the board changes before hand-in, refresh the WIP table and re-capture the board screenshot; keep this file’s change history.

## 1. Final WIP vs limits

| Column | Count (2026-12-08) | Limit | Status |
|--------|-------------------:|------:|--------|
| Backlog | **37** | none | Inventory |
| Ready | **0** | 6 | Under limit |
| In Progress | **1** (PET-28) | 5 | Under limit |
| Review | **3** | 3 | **At limit** |
| Done | **40** | none | — |

### Review cards at capture

| Key | Summary | Assignee |
|-----|---------|----------|
| PET-27 | Track Weekly Kanban Metrics and Resolve Bottleneck | Ayşegül Yıldız |
| PET-46 | Publish the final SRS and record customer approval | Ayşe Yılmaz |
| PET-66 | Build adoption application form and confirmation page | Ayşe Yılmaz |

Compared with PET-51 (Review **6 / 3**, over limit), Review is now within its WIP cap.

## 2. Throughput summary

| Window | Done cards | Notes |
|--------|----------:|-------|
| PET-51 window (≈2026-12-01 → 2026-12-03 00:04) | **11** | First board week |
| PET-27 window (2026-12-03 00:04 → 2026-12-08) | **29** | After first snapshot |
| Cumulative Done on board at capture | **40** | Includes earlier Done cards |

Throughput stayed healthy while the Review queue was drained from over-cap to at-cap.

## 3. Cycle time (project pattern)

Cycle time = first **In Progress** → first **Done** (board policy).

- Short same-day finishes are common when Review is free (often under ~3 h once coding starts).
- Longer cycles (~10–14 h) in the PET-27 sample clustered on cards that waited overnight in **Review** for approve/merge — the named bottleneck pattern.
- Some early cards lack In Progress transitions (bulk Done); those remain **n/a** in earlier tables and are not re-estimated here.

Representative sample (from PET-27 evidence): PET-19 ~0.3 h; PET-30 ~2.1 h; PET-49 / PET-71 / PET-72 / PET-75 ~13 h (Review wait).

## 4. Work-item age (active at capture)

| Key | Column | Assignee | Notes |
|-----|--------|----------|-------|
| PET-28 | In Progress | Ayşegül Yıldız | This delivery pack |
| PET-27 | Review | Ayşegül Yıldız | Metrics/bottleneck PR open |
| PET-46 | Review | Ayşe Yılmaz | In Progress since 2026-12-06 (~2 d age) |
| PET-66 | Review | Ayşe Yılmaz | Moved to Review 2026-12-08 |

Backlog age is not treated as active cycle work (inventory only).

## 5. Blocked items and resolutions

| Item | When | Resolution |
|------|------|------------|
| PET-73 labelled `blocked` (needed Approved apps) | PET-51 snapshot | Unblocked after Person 3 decision work landed; PET-73 Done via eligibility PR |
| No cards labelled `blocked` at 2026-12-08 capture | — | — |

Blocked-work rule remains in [`board-policies.md`](./board-policies.md).

## 6. Board evidence

- Screenshot: [`evidence/kanban-board-2026-12-08.png`](./evidence/kanban-board-2026-12-08.png)  
  Shows columns Ready / In Progress / Review WIP indicators and live cards (incl. PET-28 In Progress; Review at 3/3).
- Live board URL recorded above for instructor verification.
- Column limits match PET-22 evidence (Ready 6, In Progress 5, Review 3).

## 7. Process outcome (link to PET-27)

| Bottleneck | Improvement | Effect at final capture |
|------------|-------------|-------------------------|
| Review queue (open PRs waiting approve / conflict-free merge) | Review-queue rule in working agreement | Review **3/3** (at limit), no longer over cap; Ready/In Progress under limits |

## 8. Method notes

- Counts via Jira REST issue search by status at capture time.
- Cycle-time/age details reuse PET-51 and PET-27 changelog tables rather than inventing new estimates.
- Refresh this pack before final hand-in if column counts or Review membership change materially.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-08 | Initial final metrics pack + board screenshot for PET-28. | Ayşegül Yıldız |
