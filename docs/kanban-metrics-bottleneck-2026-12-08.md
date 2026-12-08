# Kanban Metrics + Bottleneck (PET-27 / KAN-02)

Snapshot taken: **2026-12-08 ~14:40 Europe/Istanbul**  
Measurement window: **2026-12-03 00:04 → 2026-12-08** (after PET-51 first snapshot)  
Owner: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

Baseline: [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md) (PET-51).  
WIP policy: [`kanban-board-config.md`](./kanban-board-config.md).  
Working-agreement change: [`board-policies.md`](./board-policies.md) (Review-queue rule).

## 1. WIP vs limits (before → after)

| Column | PET-51 (2026-12-03) | Now (2026-12-08) | Limit | Status now |
|--------|--------------------:|-----------------:|------:|------------|
| Ready | 0 | **0** | 6 | Under limit |
| In Progress | 3 | **1** (PET-27) | 5 | Under limit |
| Review | **6** | **2** | 3 | Under limit (was **over**) |

### Review cards now

| Key | Summary | Assignee | First Review |
|-----|---------|----------|--------------|
| PET-46 | Publish the final SRS and record customer approval | Ayşe Yılmaz | 2026-12-08 12:20 |
| PET-66 | Build adoption application form and confirmation page | Ayşe Yılmaz | 2026-12-08 12:20 |

Observation: Review is no longer above its WIP cap. Ready remains empty (pull from Backlog when capacity opens).

## 2. Throughput (this window)

Throughput = cards that first entered **Done** after the PET-51 snapshot clock (2026-12-03 00:04).

| Metric | Value |
|--------|------:|
| Done this window | **29** |

Keys include: PET-3, PET-5, PET-6, PET-9, PET-10, PET-11, PET-12, PET-13, PET-14, PET-17, PET-18, PET-19, PET-20, PET-29, PET-30, PET-33, PET-45, PET-47, PET-49, PET-51, PET-64, PET-65, PET-67, PET-70, PET-71, PET-72, PET-73, PET-74, PET-75.

## 3. Cycle time sample (Done in window, with In Progress recorded)

Cycle time = first **In Progress** → first **Done**.

| Key | First In Progress | Done | Cycle time |
|-----|-------------------|------|------------|
| PET-17 | 2026-12-02 23:33 | 2026-12-03 09:52 | ~10.3 h |
| PET-18 | 2026-12-03 08:30 | 2026-12-03 11:26 | ~2.9 h |
| PET-19 | 2026-12-03 11:20 | 2026-12-03 11:39 | ~0.3 h |
| PET-20 | 2026-12-03 09:53 | 2026-12-03 11:26 | ~1.5 h |
| PET-29 | 2026-12-06 16:20 | 2026-12-06 18:15 | ~1.9 h |
| PET-30 | 2026-12-06 19:57 | 2026-12-06 22:01 | ~2.1 h |
| PET-33 | 2026-12-03 12:27 | 2026-12-03 13:03 | ~0.6 h |
| PET-47 | 2026-12-03 11:39 | 2026-12-03 12:10 | ~0.5 h |
| PET-49 | 2026-12-02 23:25 | 2026-12-03 13:01 | ~13.6 h |
| PET-71 | 2026-12-02 23:40 | 2026-12-03 13:01 | ~13.4 h |
| PET-72 | 2026-12-03 00:01 | 2026-12-03 13:01 | ~13.0 h |
| PET-73 | 2026-12-03 12:10 | 2026-12-03 13:03 | ~0.9 h |
| PET-74 | 2026-12-03 12:28 | 2026-12-03 13:02 | ~0.6 h |
| PET-75 | 2026-12-02 23:58 | 2026-12-03 13:01 | ~13.1 h |

Longer cycle times (~13 h) cluster on cards that sat in **Review** overnight waiting for approve/merge — the same column pattern as the bottleneck below.

## 4. Work-item age (not Done)

Snapshot clock: 2026-12-08 ~14:40 +03.

| Key | Column | Assignee | Age basis | Age |
|-----|--------|----------|-----------|-----|
| PET-27 | In Progress | Ayşegül Yıldız | In Progress (this card) | minutes |
| PET-46 | Review | Ayşe Yılmaz | In Progress 2026-12-06 13:17 | ~2.1 d |
| PET-66 | Review | Ayşe Yılmaz | In Progress 2026-12-08 12:07 | ~2.5 h |

Backlog holds **39** cards (inventory; excluded from age table).

## 5. Blocked cards

None labelled `blocked` at snapshot time.

## 6. Bottleneck (named)

**Bottleneck:** the **Review** column — specifically a **queue of open PRs waiting for peer approve / conflict-free merge**.

Evidence from PET-51:

- Review held **6** cards against a WIP limit of **3** (only column over cap).
- Several cards spent most of their cycle time after leaving In Progress (approve wait), not in coding.

Card pattern: many teammates moved work into Review at once without clearing the existing Review WIP; some PRs also needed `main` conflict fixes before they could merge.

## 7. Improvement applied

Added a **Review-queue rule** to the team working agreement in [`board-policies.md`](./board-policies.md):

1. Do not move a card into **Review** while Review is already at its WIP limit (**3**).
2. Before entering Review: request the default reviewer on the open PR and resolve conflicts with `main` so the PR is mergeable.
3. Prefer finishing Review WIP before opening more Review-bound work.

### Effect check (vs PET-51)

| Signal | PET-51 | After improvement window | Result |
|--------|--------|--------------------------|--------|
| Review WIP | **6 / 3** (over) | **2 / 3** (under) | Recovered under limit |
| Ready WIP | 0 / 6 | 0 / 6 | Stable |
| In Progress WIP | 3 / 5 | 1 / 5 | Under limit |
| Throughput (Done in window) | 11 (short first window) | **29** (this longer window) | Flow continued while Review cleared |

The Review WIP breach is cleared; the working-agreement rule is the recorded decision so the same pile-up is less likely to recur.

## 8. Method notes

- Counts and changelogs via Jira REST at the timestamp above.
- Final delivery metrics pack remains **PET-28**.
- This card names one bottleneck, applies one improvement, and checks WIP/throughput effect.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-08 | Weekly metrics after PET-51; Review bottleneck + Review-queue rule. | Ayşegül Yıldız |
