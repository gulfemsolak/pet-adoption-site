# Kickoff decisions (PET-54 / TEAM-01)

Recorded: **2026-12-16** (written up from the first team meeting decisions; card was unassigned until accounts were confirmed)  
Recorder: Person 4 – Ayşegül Yıldız  
Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)  
Repo: [gulfemsolak/pet-adoption-site](https://github.com/gulfemsolak/pet-adoption-site)

## Acceptance checklist

| Criterion | Status |
|-----------|--------|
| Person numbers written down (no guessing missing accounts) | Done — table below |
| Stack decision recorded (repo uses C# / .NET) | Done — section below |
| Delivery format agreed with instructor recorded, or open question listed | Done — section below |
| Jira assignees left empty until accounts supplied | Done at kickoff; accounts later confirmed and assignees applied on cards |

## 1. Person numbers

| Person | Name | GitHub | Main ownership |
|--------|------|--------|----------------|
| **P1** | Gülfem Solak | `gulfemsolak` | Animals, delivery/release, Docker, CI/ops |
| **P2** | Ayşe Yılmaz | `ayseyilmz` | Applications, requirements / SRS |
| **P3** | Helin Harman | `helinHarman` | Auth/decisions, architecture, UML |
| **P4** | Ayşegül Yıldız | `aysegulyildizz` | Placement, Kanban / board policies, metrics |
| **P5** | Said Karahasanoğlu | `saidkarahasanoglu` | History/audit, dashboard, tests / evidence index |

Accounts are confirmed on the Jira project (Administrators / Members) and as GitHub collaborators on the shared repo.

## 2. Implementation stack

| Choice | Decision |
|--------|----------|
| Language / runtime | **C#** on **.NET 10** (SDK pinned in [`global.json`](../global.json)) |
| App shape | ASP.NET Core web app + API (`PetAdoption.Api`) and domain library (`PetAdoption.Core`) |
| Tests | xUnit under `tests/PetAdoption.Tests` |
| CI | GitHub Actions [`.github/workflows/ci.yml`](../.github/workflows/ci.yml) |
| Persistence (course) | Local / SQLite for applications; in-memory placements where specified |
| Containers | Docker + Compose added for run/deploy evidence (Person 1) |

This matches what the repository shipped from week 1 onward.

## 3. Delivery format (instructor)

| Item | Decision / status |
|------|-------------------|
| Source of truth | Public/team GitHub repo `gulfemsolak/pet-adoption-site`; all work via PR to `main` |
| Planning evidence | Jira Kanban board with WIP limits; instructor should have at least **Viewer** access |
| Hand-in pack | Docs under `docs/` (SRS, metrics, TDD, evidence index, setup/release notes) + green CI on `main` |
| Review rule | One approving peer review + green `build-test` before merge; default reviewer Gülfem (Gülfem’s PRs → Ayşe) |
| AI authorship | No Cursor/AI co-author on git commits; AI use only in [`ai-usage-log.md`](./ai-usage-log.md) |

**Open follow-up (from PET-22 / board config):** instructor Viewer role on Jira was still empty when first checked (2026-12-02). If not added yet, add the instructor under Project settings → People, then update [`kanban-board-config.md`](./kanban-board-config.md).

## 4. Working rules agreed at kickoff (still in force)

- One active **In Progress** card per person.
- WIP: Ready **6**, In Progress **5**, Review **3**.
- Branch / commit / PR titles include `PET-<key>`.
- Do not move unfinished work to Done.

Detail: [`board-policies.md`](./board-policies.md), [`kanban-board-config.md`](./kanban-board-config.md).

## Change history

| Date | Change | Author |
|------|--------|--------|
| 2026-12-16 | Kickoff decisions written up for PET-54 (person map, stack, delivery). | Ayşegül Yıldız |
