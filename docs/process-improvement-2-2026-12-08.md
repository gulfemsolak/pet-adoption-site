# Process Improvement #2 (PET-77 / NEW-11)

Recorded: **2026-12-08 Europe/Istanbul**  
Owner: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

Related: improvement #1 (Review-queue rule) is PET-27 — [`kanban-metrics-bottleneck-2026-12-08.md`](./kanban-metrics-bottleneck-2026-12-08.md) / [`board-policies.md`](./board-policies.md).  
Working-agreement change for this card: **PR mergeability check** in [`board-policies.md`](./board-policies.md).

## Problem (before)

After opening PRs, several Person 4 branches were **not mergeable** because `docs/ai-usage-log.md` conflicted with newer rows on `main` (each card appends its own AI-usage line). That left Review cards waiting on “update branch / fix conflicts” instead of approve+merge — the same Review-wait pattern named in PET-27.

| Evidence | Before state |
|----------|--------------|
| PET-27 branch merge with `main` | `CONFLICT (content)` in `docs/ai-usage-log.md` |
| PET-28 branch merge with `main` | Same `ai-usage-log.md` content conflict |
| Review column (PET-28 capture / board) | At WIP limit while conflicted PRs still needed cleanup |
| Reviewer signal | Merge blocked until conflict resolved even when CI/review otherwise ready |

## Improvement applied

Add a **PR mergeability check** to the working agreement:

1. Immediately after opening (or updating) a PR, check GitHub `mergeable` / merge-tree against `main`.
2. If conflicted, resolve before asking for review — prefer keeping **both** sides of `docs/ai-usage-log.md` (append all rows; do not drop teammates’ AI entries).
3. Re-check mergeability after the fix push so Review only holds conflict-free PRs.

## After evidence

| Check | Result (2026-12-08 after fix pushes) |
|-------|--------------------------------------|
| [PR #39](https://github.com/gulfemsolak/pet-adoption-site/pull/39) PET-27 | `mergeable: true` |
| [PR #40](https://github.com/gulfemsolak/pet-adoption-site/pull/40) PET-28 | `mergeable: true` |
| [PR #41](https://github.com/gulfemsolak/pet-adoption-site/pull/41) PET-76 | `mergeable: true` (checked right after open) |

Board WIP at improvement record time (UI):

| Column | Count | Limit |
|--------|------:|------:|
| Ready | 0 | 6 |
| In Progress | 2 (+ this card moved to In Progress) | 5 |
| Review | 3 | 3 |

Effect: conflicted Person 4 PRs are cleared to mergeable; new opens (PET-76) get the same check so Review WIP is not spent on unmergeable AI-log conflicts.

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-08 | Record process improvement #2: PR mergeability / AI-log conflict check with before/after links. | Ayşegül Yıldız |
