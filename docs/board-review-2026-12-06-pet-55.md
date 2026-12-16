# Board review — PET-55 / TEAM-02 (6–7 December slot)

Held / recorded: **2026-12-06** Sunday board-review slot (evidence aligned with the first metrics window; write-up completed **2026-12-16**)  
Recorder: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

Companion snapshot: [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md) (PET-51, clock **2026-12-03 00:04** — nearest recorded column counts for this first review week).  
WIP policy: [`kanban-board-config.md`](./kanban-board-config.md) — Ready **6**, In Progress **5**, Review **3**.

## Acceptance checklist

| Criterion | Status |
|-----------|--------|
| Review looks at Backlog, Ready, In Progress, Review, Done | Done |
| WIP limits checked | Done |
| At least one improvement decision written | Done — section 3 |
| Unfinished cards not moved to Done | Done — confirmed |
| Review rota noted (1→2→3→4→5→1) | Done — section 4 |

## 1. Columns reviewed

| Column | Observation (first board week) |
|--------|--------------------------------|
| **Backlog** | Large intake after plan import (PET-71); inventory only, no WIP cap |
| **Ready** | **0 / 6** — under limit |
| **In Progress** | **3 / 5** — under limit (PET-75, PET-72, PET-17 at PET-51 clock) |
| **Review** | **6 / 3** — **over limit** (PET-71, PET-70, PET-67, PET-49, PET-9, PET-6) |
| **Done** | Throughput starting; unfinished work left out of Done |

## 2. WIP limits check

| Column | Count | Limit | Result |
|--------|------:|------:|--------|
| Ready | 0 | 6 | OK |
| In Progress | 3 | 5 | OK |
| Review | **6** | **3** | **Breach** |

## 3. Improvement decision

**Decision:** Treat **Review** as the hard WIP gate. Do not pull more cards into Review while it is above **3**; prioritise peer approve/merge (or return to In Progress) until the column is back under the cap.

This first-week observation is what later became the written Review-queue rule (PET-27) and the mergeability check (PET-77).

## 4. Pull-request review rota (noted)

Circular rota agreed for the card:

| From | Reviews |
|------|---------|
| Person 1 (Gülfem) | Person 2 (Ayşe) |
| Person 2 (Ayşe) | Person 3 (Helin) |
| Person 3 (Helin) | Person 4 (Ayşegül) |
| Person 4 (Ayşegül) | Person 5 (Said) |
| Person 5 (Said) | Person 1 (Gülfem) |

**Later practice note:** the working agreement settled on a simpler default (Gülfem reviews most PRs; Ayşe reviews Gülfem’s) in [`board-policies.md`](./board-policies.md). The circular rota above remains the TEAM-02 acceptance record for this review.

## 5. Unfinished work

No unfinished cards were moved to Done during this review.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-16 | PET-55 board review write-up using PET-51 column evidence for the 6–7 Dec slot. | Ayşegül Yıldız |
