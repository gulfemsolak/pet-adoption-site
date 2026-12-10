# Report sections and presentation draft — PET-59 / TEAM-06

Coordinator draft: **2026-12-08**  
Owner pull: Person 4 – Ayşegül Yıldız (unassigned team card)  
Target draft: **31 December**; last check **1 January**.

Each person owns their section. This file stores the structure and Person 4’s Kanban content; teammates replace their “Owner draft” stubs before hand-in.

## Ownership map

| Person | Report section | Presentation beat | Status |
|--------|----------------|-------------------|--------|
| P1 Gülfem | Delivery and release | Deploy, CI, Docker, setup | Stub — link PET-6/7/41… when ready |
| P2 Ayşe | Final requirements | SRS, CR-01/02, customer approval | Stub — [`SRS.md`](./SRS.md), [`customer-approval.md`](./customer-approval.md) |
| P3 Helin | Architecture | Components, UML, auth table | Stub — [`architecture.md`](./architecture.md), `docs/uml/` |
| **P4 Ayşegül** | **Kanban metrics** | WIP, bottleneck, improvements | **Draft below** |
| P5 Said | Tests and evidence index | Strategy, defects, index | Stub — [`test-strategy-and-risk-list.md`](./test-strategy-and-risk-list.md), PET-34 |

Integrated pack: [`integrated-progress-report.md`](./integrated-progress-report.md) (PET-76).

## Person 4 — Kanban metrics (draft for report)

### What we measured

- First snapshot (PET-51): Review **6/3** over WIP; Ready/In Progress under limits.
- Week-3 bottleneck (PET-27): named **Review queue** (open PRs waiting approve / conflict-free merge); added Review-queue working-agreement rule.
- Improvement #2 (PET-77): **PR mergeability check** after open, especially `docs/ai-usage-log.md` conflicts; before/after on PRs #39–#41.
- Final pack (PET-28): board capture + consolidated metrics (PR #40, awaiting merge at draft time).
- Acceptance automation (PET-78): three CI scenarios for apply→review→approve→place, competing place, unauthorized decision.

### Presentation talking points (≈3 minutes)

1. Kanban fit for a short overlapping course calendar; WIP caps Ready 6 / In Progress 5 / Review 3.
2. Bottleneck was Review, not coding — show PET-51 6/3 → recovery after rules.
3. Two improvements: Review-queue rule + AI-log mergeability check.
4. Point to board URL + metrics docs as instructor evidence.

### Evidence links

- [`kanban-board-config.md`](./kanban-board-config.md)
- [`board-policies.md`](./board-policies.md)
- [`kanban-metrics-snapshot-2026-12-02.md`](./kanban-metrics-snapshot-2026-12-02.md)
- [`process-improvement-2-2026-12-08.md`](./process-improvement-2-2026-12-08.md)
- PET-27 / PET-28 PRs when merged to `main`

## Person 1 / 2 / 3 / 5 — owner stubs

Paste ½–1 page each here (or link a dedicated file) before 31 December. Do not mark PET-59 Done until every row in the ownership map has a real draft or an explicit “deferred with reason” note agreed by the team.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-08 | Structure + Person 4 Kanban section and presentation beats. | Ayşegül Yıldız |
