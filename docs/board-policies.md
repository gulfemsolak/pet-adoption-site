# Definition of Done and Board Policies (PET-70 / NEW-07)

Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

Recorded: 2026-12-02  
Owner: Person 4 – Ayşegül Yıldız  
Change log: any later edit must add a dated entry under [Change history](#change-history).

Companion WIP numbers live in [`kanban-board-config.md`](./kanban-board-config.md).

## Why Kanban suits this project

- The course runs a short, fixed calendar (three weeks) with overlapping design, code, CI and evidence work.
- Work arrives and finishes at uneven rates; a pull-based board with WIP limits keeps unfinished work visible instead of hiding it in a sprint backlog.
- Placement, UI and integration cards often block on teammates’ merges; Kanban’s explicit **Blocked** handling and cycle-time tracking fit that dependency pattern better than fixed-length sprints.

## What a card is

A card is one Jira work item (`PET-xx`) that:

- Has a clear owner (assignee) and a parent epic when applicable.
- Names a single outcome (code, docs, diagram, or board evidence).
- Carries acceptance criteria before it enters **Ready**.
- Is developed on a branch named `PET-<card>-…` with commits and a PR that include the issue key so GitHub for Jira can link them.

## Workflow start and end

| Milestone | Definition |
|-----------|------------|
| **Workflow start (cycle-time start)** | The moment the card first moves into **In Progress**. |
| **Workflow end (cycle-time end)** | The moment the card moves into **Done** after the PR is merged (or the evidence is accepted for non-code cards). |
| **Review start** | PR opened and reviewer requested; card belongs in **Review**. |

Throughput counts cards that enter **Done** in the measurement window. Work-item age is calendar time since workflow start for cards still not Done.

## Column entry and exit rules

| Column | Enter when | Exit when | WIP |
|--------|------------|-----------|-----|
| **Backlog** | Idea or plan item exists; may lack full acceptance criteria. | Prioritised and acceptance criteria written → **Ready**. | none |
| **Ready** | Acceptance criteria exist; dependencies known; not started. | Owner pulls it → **In Progress** (one active card per person). | **6** |
| **In Progress** | Owner is actively working the card. | PR opened / ready for peer check → **Review**, or returned to Ready if paused. | **5** |
| **Review** | PR (or evidence pack) awaits peer approval. | Approved + CI green + merged (or evidence accepted) → **Done**; changes requested → back to **In Progress**. | **3** |
| **Done** | Merged to `main` (or board/doc evidence accepted) and acceptance criteria met. | Terminal for this card. | none |

Default reviewer: **Gülfem** for everyone’s PRs; Gülfem’s PRs are reviewed by **Ayşe**. AI tools are never listed as git co-authors or PR contributors; course AI use is recorded only in [`ai-usage-log.md`](./ai-usage-log.md).

### Review-queue rule (PET-27 process improvement)

PET-51 showed **Review** as the only column over its WIP cap (6 cards vs limit 3). To keep that bottleneck from returning:

1. **Respect Review WIP hard:** do not move a card into **Review** while Review already has **3** cards. Finish or return one Review card first.
2. **Enter Review only when mergeable:** the PR must already request the default reviewer, and conflicts with `main` must be resolved (or clearly owned) before the card leaves In Progress.
3. **Prefer draining Review:** when Review is near its limit, teammates prioritise approve/merge or conflict fixes over opening additional Review-bound PRs.

Effect check and metrics: [`kanban-metrics-bottleneck-2026-12-08.md`](./kanban-metrics-bottleneck-2026-12-08.md).

## Definition of Done (team)

A card may move to **Done** only when all of the following hold:

1. Acceptance criteria on the Jira card are satisfied.
2. For code cards: branch uses the `PET-<card>` key; PR template filled; **one approving review**; **CI `build-test` green**; merged to `main` (no direct pushes).
3. For domain logic: TDD evidence updated in `docs/tdd-evidence.md` when the card required it.
4. For documentation / board cards: the agreed file lives under `docs/` (or the linked board evidence) and is referenced from README or the related card.
5. Jira Development panel shows the linked PR/commits when the GitHub integration applies.
6. No known Critical defect for that card remains open in `docs/defect-log.md`.

## Blocked-work rule

- If the owner cannot progress for more than half a working day (missing review, dependency on another card, access issue), mark the card **Blocked** in Jira (label `blocked` or a Blocked flag) and leave a short comment naming the blocker and the owner who can unblock it.
- Blocked cards still count toward the **In Progress** WIP limit so the bottleneck stays visible.
- Remove the blocked mark as soon as work can resume; do not open a second In Progress card for the same person while one remains blocked, unless the team explicitly agrees to swap.

### PR mergeability check (PET-77 process improvement #2)

Repeated conflicts on `docs/ai-usage-log.md` left open PRs unmergeable and burned Review capacity. After every PR open or branch update against `main`:

1. **Check mergeability** (`gh pr view --json mergeable` or merge-tree vs `origin/main`).
2. **Resolve before review:** if conflicted, merge/rebase `main` and fix — for the AI-usage log, **keep both sides** (all dated rows).
3. **Re-verify** the PR is mergeable, then request or continue peer review.

Before/after evidence: [`process-improvement-2-2026-12-08.md`](./process-improvement-2-2026-12-08.md).

## Related evidence

- WIP limits and instructor access notes: [`kanban-board-config.md`](./kanban-board-config.md)
- Jira ↔ GitHub linking evidence: PET-49 (`docs/jira-github-integration.md` once that PR is merged)
- Metrics snapshots (Week 2+): PET-51, PET-27, PET-28
<<<<<<< HEAD
- Bottleneck / Review-queue improvement: PET-27 (`kanban-metrics-bottleneck-2026-12-08.md`)
=======
- Process improvement #2 (PR mergeability): PET-77 (`process-improvement-2-2026-12-08.md`)
>>>>>>> origin/main

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-02 | Initial Definition of Done and board policies recorded for PET-70. | Ayşegül Yıldız |
<<<<<<< HEAD
| 2026-12-08 | PET-27: added Review-queue rule after Review WIP bottleneck. | Ayşegül Yıldız |
=======
| 2026-12-08 | PET-77: added PR mergeability check after AI-usage-log conflicts. | Ayşegül Yıldız |
>>>>>>> origin/main
