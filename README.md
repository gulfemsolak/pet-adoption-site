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
├── docs/                           # SRS, change log, defect log, TDD evidence, AI usage log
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
