[![CI](https://github.com/gulfemsolak/pet-adoption-site/actions/workflows/ci.yml/badge.svg)](https://github.com/gulfemsolak/pet-adoption-site/actions/workflows/ci.yml)

# Online Pet Adoption Site

A web application for an animal shelter (simulated client) that connects the
shelter's animals with people looking to adopt a pet. This is a
university Software Engineering team project, built by a team of 5 using Kanban.

## Repository structure

```
.
├── PetAdoption.sln
├── global.json                     # Pins the .NET SDK version
├── src/
│   ├── PetAdoption.Core/           # Domain model and business rules (no web dependencies)
│   └── PetAdoption.Api/            # ASP.NET Core Web API (references Core)
├── tests/
│   └── PetAdoption.Tests/          # xUnit tests (references Core)
├── docs/                           # SRS, Kanban/DoD policies, change/defect/TDD/AI logs
└── .github/
    ├── workflows/ci.yml            # Build and test on push to main and on pull requests
    └── pull_request_template.md
```

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download) (the version is pinned in `global.json`)
- Git

## Build, test and run locally

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/PetAdoption.Api
```

With the API running, check it is up:

```bash
curl http://localhost:5195/health
# {"status":"ok"}
```

## Getting started for team members

1. Install the .NET SDK version listed in `global.json` (currently 10.0.404; any
   later 10.0.x feature band also works). Check with `dotnet --version`.
2. Clone the repository:
   ```bash
   git clone https://github.com/gulfemsolak/pet-adoption-site.git
   cd pet-adoption-site
   ```
3. Build and test, both must pass:
   ```bash
   dotnet build
   dotnet test
   ```
4. Create a branch for your card from an up-to-date `main`:
   ```bash
   git switch main && git pull
   git switch -c PET-<card>-short-description
   ```
5. Commit using `PET-<card>: message`, push your branch and open a pull request.
   Fill in every field of the PR template.
6. Ask the next person in the team's review order to review and approve the PR.
   It can be merged once it has one approval and the `build-test` check is green.

## Workflow

### Branch naming

```
PET-<card>-short-description
```

Example: `PET-12-add-pet-listing`

### Commit message format

```
PET-<card>: message
```

Example: `PET-12: add pet listing endpoint`

### Rules

- **No direct pushes to `main`.**
- Every change goes through a pull request.
- A pull request needs **one approving review** and a **green CI run** (`build-test`) before it can be merged.
- Domain logic is developed with TDD (Red-Green-Refactor); record evidence in `docs/tdd-evidence.md`.
- Board policies and Definition of Done: `docs/board-policies.md`.
- Do **not** add Cursor (or any AI agent) as a git co-author, PR contributor, or reviewer. See `docs/git-commit-attribution.md`.
