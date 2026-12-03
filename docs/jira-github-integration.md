# Jira–GitHub Integration (PET-49)

Recorded: 2026-12-02  
Owner: Person 4 – Ayşegül Yıldız

## Goal

Commits and pull requests that mention a `PET-` key appear on the matching Jira work item.

## Setup in place

- App: **GitHub for Atlassian** (installed on the Atlassian site)
- Jira project: `PET` (`Online Pet Adoption Site`)
- GitHub repository: `gulfemsolak/pet-adoption-site`

## Naming rules (team)

- Branch: `PET-<card>-short-description`
- Commit: `PET-<card>: message`
- Pull request title: `PET-<card>: …`

## Verification evidence

Checked on 2026-12-02 on [PET-22](https://aysegulyildizy.atlassian.net/browse/PET-22):

- The **Development** panel lists pull request **#9**
- Title shown: `PET-22: record Kanban board WIP limits`
- Link: https://github.com/gulfemsolak/pet-adoption-site/pull/9

This satisfies the acceptance criterion that a PR whose title contains the card key appears on that card.

## How to re-check

1. Open any card that has a matching PR or commit message with its key.
2. Expand **Development** on the work item.
3. Confirm the PR/commit is listed.

## Reviewer convention (team decision, 2026-12-02)

- Default reviewer for all PRs: **Gülfem Solak**
- Reviewer for Gülfem’s PRs: **Ayşe Yılmaz**
