# Git commit attribution

Course evidence and GitHub contribution graphs must reflect **human teammates only**.

## Rule

- Commits and pull requests are authored only by the human owner of the work (e.g. `aysegulyildizz` / Ayşegül).
- Never add Cursor (or any AI agent) as:
  - `Co-authored-by` in a commit message
  - a GitHub PR co-author / contributor
  - a requested reviewer or assignee for attribution
- If Cursor injects `Co-authored-by: Cursor <cursoragent@cursor.com>`, strip it **before push**.
- Record AI help only in [`ai-usage-log.md`](./ai-usage-log.md), not in git authorship.

## Workflow checklist (every PR)

1. `git log -1 --format=%B` — confirm no Cursor trailer.
2. Push the branch.
3. Open the PR **without** Cursor co-author metadata.
4. Request the human reviewer (default: Gülfem; Gülfem’s work → Ayşe).
5. Move the Jira issue to **Review**.

## Past history

Commits already merged to `main` with Cursor trailers are left as-is (rewriting shared `main` history is unsafe for the team). New commits and open PRs must follow this rule.
