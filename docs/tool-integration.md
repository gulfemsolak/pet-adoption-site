# Tool Integration Diagram (PET-72 / NEW-09)

Recorded: 2026-12-02  
Owner: Person 4 – Ayşegül Yıldız

This note shows how planning, source control, CI, containers and the local test environment connect for the Online Pet Adoption Site course project.

## Integration overview

```mermaid
flowchart LR
  subgraph Plan["Planning"]
    Jira["Jira PET board<br/>aysegulyildizy.atlassian.net"]
  end

  subgraph SCM["Source control"]
    GH["GitHub repo<br/>gulfemsolak/pet-adoption-site"]
  end

  subgraph CI["Continuous integration"]
    GHA["GitHub Actions<br/>.github/workflows/ci.yml"]
  end

  subgraph Runtime["Environments"]
    Local["Local .NET 10<br/>global.json + xUnit"]
    Docker["Docker<br/>(planned; not in repo yet)"]
  end

  Dev["Developer"] -->|"PET-xx branch / commit / PR"| GH
  Dev -->|"card status + AC"| Jira
  GH -->|"GitHub for Atlassian<br/>PET- key in title/message"| Jira
  GH -->|"push / pull_request"| GHA
  GHA -->|"dotnet restore / build / test<br/>+ TestResults artifact"| GH
  Dev -->|"dotnet test locally"| Local
  GHA -.->|"future containerised<br/>build/test"| Docker
  Dev -.->|"future run API/DB"| Docker
```

## Connection table

| Tool | Role | How it connects | Evidence / location |
|------|------|-----------------|---------------------|
| **Jira** | Kanban board, WIP, due dates, acceptance criteria | Cards named `PET-xx`; Development panel shows linked PRs/commits | Board: [PET board](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1); WIP: [`kanban-board-config.md`](./kanban-board-config.md); linking: [`jira-github-integration.md`](./jira-github-integration.md) (PET-49 PR) |
| **GitHub** | Source of truth for code and PRs | Branch `PET-<card>-…`, commit/`PR` title with `PET-<card>` | Repo: [gulfemsolak/pet-adoption-site](https://github.com/gulfemsolak/pet-adoption-site); example linked PR: [#9 on PET-22](https://github.com/gulfemsolak/pet-adoption-site/pull/9) |
| **GitHub Actions** | Automated build and test gate | Workflow runs on `push` to `main` and on every pull request | [`.github/workflows/ci.yml`](../.github/workflows/ci.yml); README CI badge |
| **Local test environment** | Fast feedback before push | .NET SDK from `global.json`; `dotnet test` under `tests/PetAdoption.Tests` | [`global.json`](../global.json); [`tests/PetAdoption.Tests`](../tests/PetAdoption.Tests); TDD log: [`tdd-evidence.md`](./tdd-evidence.md) |
| **Docker** | Planned container packaging for API/DB and optional CI runners | Not yet present in the repository; architecture already names Docker as future tooling | [`architecture.md`](./architecture.md) (“Container & CI Tooling”); no `Dockerfile` / `docker-compose` on `main` as of 2026-12-02 |

## CI pipeline (current)

1. Checkout repository.
2. Install .NET SDK using `global.json`.
3. `dotnet restore` → `dotnet build -c Release` → `dotnet test` with TRX + coverage under `TestResults/`.
4. Upload `TestResults` as a workflow artifact (always, even on failure).

A pull request may move to **Done** only when this `build-test` job is green (see board Definition of Done once PET-70 is merged).

## Typical card flow through the tools

1. Owner pulls a Ready card in **Jira** → **In Progress**.
2. Creates `PET-<card>-…` branch on **GitHub**, implements and runs **local** `dotnet test`.
3. Opens a PR whose title includes `PET-<card>`; **GitHub Actions** runs `build-test`.
4. **GitHub for Atlassian** surfaces the PR on the Jira Development panel.
5. After review + green CI, merge to `main`; Jira card → **Done**.

## Gaps / next steps

| Gap | Impact | Follow-up |
|-----|--------|-----------|
| No Docker files yet | No containerised local/CI path | Add `Dockerfile` / compose when the team packages the API (or DB) for demos |
| Instructor Viewer empty on Jira | Course staff cannot read the board without an invite | Tracked under PET-22 notes in [`kanban-board-config.md`](./kanban-board-config.md) |

## Related cards

- PET-49 – Jira ↔ GitHub linking evidence
- PET-6 – CI workflow and README badge
- PET-22 – Kanban WIP limits
- PET-70 – Definition of Done / board policies
- PET-51 – metrics that consume board + CI signals
