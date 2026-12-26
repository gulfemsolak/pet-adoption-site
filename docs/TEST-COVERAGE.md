# Automated Tests & Code Coverage Guide (PET-32 / TST-02)

## 1. Prerequisites
- .NET SDK matching `global.json` (.NET 10.0)
- Optional local HTML/Markdown report tool:
  ```bash
  dotnet tool install --global dotnet-reportgenerator-globaltool
  ```

## 2. Run the tests with coverage

Same test command as the "Test with Coverage" step in
[`ci.yml`](../.github/workflows/ci.yml), run from the repository root:

```bash
dotnet restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build --logger trx --collect:"XPlat Code Coverage" --results-directory TestResults
```

Optional HTML report (delete an old `TestResults` folder first, otherwise
earlier runs are merged in):

```bash
reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:"CoverageReport" -reporttypes:"Html;TextSummary"
```

## 3. Scope, target and measured result

- **Scope:** `PetAdoption.Core` holds the business logic, so the target applies to it. `PetAdoption.Api` is measured too and is included in the overall figure.
- **Exclusions configured:** none.
- **Target:** at least 80% line coverage in `PetAdoption.Core`. CI reports coverage but does not fail the build below the target.

Measured on 2026-12-26 on `main` at
[`825261c`](https://github.com/gulfemsolak/pet-adoption-site/commit/825261c)
with .NET SDK 10.0.404: **145 tests, 145 passed**.

| Assembly | Line coverage | Branch coverage |
|---|---|---|
| `PetAdoption.Core` | **92.9%** (301/324) | 79.1% (87/110) |
| Overall (Core + Api) | 92.6% (1071/1157) | 80.0% (361/451) |

Figures come from `coverage.cobertura.xml`. The CI report shows 92.5% line and
79.8% branch (357/447) overall for the same commit, because ReportGenerator
truncates percentages and counts branches slightly differently.

**Result:** the Core line coverage target is met. CI run for the same commit:
[51643938134](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/51643938134).
