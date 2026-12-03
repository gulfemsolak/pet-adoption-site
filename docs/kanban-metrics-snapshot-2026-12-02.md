# Kanban Metrics Snapshot (PET-51 / PET-05)

Snapshot taken: **2026-12-03 00:04 Europe/Istanbul**  
Measurement window: **2026-12-01 → 2026-12-03** (first board week; project cards were bulk-created 2026-12-01)  
Owner: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

Companion WIP policy: [`kanban-board-config.md`](./kanban-board-config.md). Bottleneck deep-dive is deferred to the week-4 card (per PET-51 scope).

## 1. WIP vs limits

| Column | Count | Limit | Status |
|--------|------:|------:|--------|
| Ready | **0** | 6 | Under limit |
| In Progress | **3** | 5 | Under limit |
| Review | **6** | 3 | **Over limit (+3)** |

### In Progress cards

| Key | Summary | Assignee | First entered In Progress |
|-----|---------|----------|---------------------------|
| PET-75 | Make the TDD evidence attributable | Ayşegül Yıldız | 2026-12-02 23:58 |
| PET-72 | Draw the tool integration diagram | Ayşegül Yıldız | 2026-12-03 00:01 |
| PET-17 | Implement Staff and Applicant Authorization | Helin Harman | 2026-12-02 23:33 |

### Review cards

| Key | Summary | Assignee |
|-----|---------|----------|
| PET-71 | Import the 3-week plan into Jira and clean up the board | Ayşegül Yıldız |
| PET-70 | Record the Definition of Done and board policies | Ayşegül Yıldız |
| PET-67 | Write the scope and feasibility section | Helin Harman |
| PET-49 | Connect Jira work items to GitHub commits and PRs | Ayşegül Yıldız |
| PET-9 | Write Initial Software Requirements Specification | Ayşe Yılmaz |
| PET-6 | Add the first CI build-and-test check | Gülfem Solak |

Observation (fact only; analysis later): Review is the only column above its WIP cap at snapshot time.

## 2. Throughput

Throughput = cards that entered **Done** in the measurement window.

| Metric | Value |
|--------|------:|
| Done this window | **11** |

Keys: PET-1, PET-2, PET-8, PET-15, PET-16, PET-22, PET-23, PET-24, PET-25, PET-26, PET-50.

## 3. Cycle time (Done cards)

Cycle time = first transition into **In Progress** → first transition into **Done** (board policy).  
Several early cards were moved to Done without a recorded In Progress transition (bulk Done / skipped column); those rows are marked **n/a**.

| Key | First In Progress | Done | Cycle time |
|-----|-------------------|------|------------|
| PET-1 | 2026-12-02 17:52 | 2026-12-02 18:11 | ~0.3 h |
| PET-2 | 2026-12-02 17:52 | 2026-12-02 18:36 | ~0.7 h |
| PET-8 | n/a | 2026-12-02 17:31 | n/a |
| PET-15 | 2026-12-02 22:16 | 2026-12-02 23:02 | ~0.8 h |
| PET-16 | 2026-12-02 22:38 | 2026-12-02 23:02 | ~0.4 h |
| PET-22 | 2026-12-02 23:11 | 2026-12-02 23:45 | ~0.6 h |
| PET-23 | n/a | 2026-12-02 23:00 | n/a |
| PET-24 | n/a | 2026-12-02 23:00 | n/a |
| PET-25 | n/a | 2026-12-02 23:00 | n/a |
| PET-26 | n/a | 2026-12-02 23:00 | n/a |
| PET-50 | n/a | 2026-12-02 23:00 | n/a |

Recorded cycle times (n = 5): approx. **0.3–0.8 hours**. Short values reflect same-day finish after late column discipline was applied.

## 4. Work-item age (not Done)

Age for active workflow cards = calendar time since first **In Progress** entry (or since creation if never entered In Progress). Snapshot clock: 2026-12-03 00:04 +03.

| Key | Column | Assignee | Age basis | Age |
|-----|--------|----------|-----------|-----|
| PET-75 | In Progress | Ayşegül Yıldız | In Progress 23:58 | ~6 min |
| PET-72 | In Progress | Ayşegül Yıldız | In Progress 00:01 | ~3 min |
| PET-17 | In Progress | Helin Harman | In Progress 23:33 | ~31 min |
| PET-71 | Review | Ayşegül Yıldız | In Progress 23:40 | ~24 min |
| PET-70 | Review | Ayşegül Yıldız | In Progress 23:35 | ~29 min |
| PET-67 | Review | Helin Harman | In Progress 23:19 | ~45 min |
| PET-49 | Review | Ayşegül Yıldız | In Progress 23:25 | ~39 min |
| PET-9 | Review | Ayşe Yılmaz | no In Progress event; created 2026-12-01 | ~1.3 d |
| PET-6 | Review | Gülfem Solak | In Progress 18:34 | ~5.5 h |

Backlog holds **61** cards (no Ready queue yet). Those items are inventory, not active cycle-time work; they are excluded from the age table above.

## 5. Blocked cards

| Key | Label | Reason (comment) |
|-----|-------|------------------|
| PET-73 | `blocked` | Needs Approved applications from Persons 2/3 before eligibility integration |

## 6. Method notes

- Counts taken via Jira REST (`/rest/agile/1.0/board/1/configuration` + issue search/changelog) at the timestamp above.
- Ready limit 6 / In Progress 5 / Review 3 match PET-22 evidence.
- This card records the snapshot only; week-4 bottleneck analysis is out of scope here.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-03 | First weekly metrics snapshot for PET-51. | Ayşegül Yıldız |
