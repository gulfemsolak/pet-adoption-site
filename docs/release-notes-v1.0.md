# Release notes – v1.0 (PET-44 / OPS-07)

> Newer release: [v1.1 release notes](release-notes-v1.1.md).

First release of the Online Pet Adoption Site course project: animals,
adoption applications with staff review, placement, a staff dashboard,
Docker packaging, a test deployment with rollback, and a setup guide that was
tried on macOS and Linux.

## Release identity

| Item | Value |
|---|---|
| Version | `v1.0` (annotated git tag; the matching GitHub release has these notes) |
| Date | 2026-12-15 (notes written); tagged 2026-12-17 |
| Tagged commit | `7ab476a` (merge of PR #80 "PET-44: final release notes before v1.0"; `main` at `a1435b5` plus these notes). Push CI run [50030852991](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/50030852991): `build-test`, `docker-image`, `deploy-test` all **success**. [GitHub release v1.0](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.0) |
| Base checked for this release | `a1435b5` (merge of PR #79), push CI run [49862273952](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49862273952): `build-test`, `docker-image`, `deploy-test` all **success**; 145/145 tests (`dotnet test -c Release`) |
| Docker image | `pet-adoption-api:7ab476a573aaee6f6aef93751beeb6fa1d56728f`, built by the CI `docker-image` job of run 50030852991 with `APP_VERSION` set to that SHA (not pushed to a registry); `/health` reports the same SHA as `version`. Locally: `git checkout v1.0 && scripts/deploy-test.sh` |
| Jira board | [Online Pet Adoption Site board](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1) |

Updated on `main` after tagging; the `v1.0` tag holds the notes as tagged.

## Quality evidence

| Evidence | Result | Where |
|---|---|---|
| Automated tests | 145 passing on `main` (unit, page/API integration, 3 acceptance scenarios, ANM-NFR-01 timing) | CI `build-test`, [`tdd-evidence.md`](tdd-evidence.md) |
| TDD | Red → Green (→ Refactor) cycles per person. The Red commits in the TDD log are on `main`; PET-79's Red/Green commits from before its rebase are kept reachable by their tags. `evidence/tdd/…` tags exist only for PET-3, PET-4, PET-5, PET-7, PET-61, PET-62 and PET-79 (DEF-006, DEF-007); the other cards' tags are not pushed yet. PET-11 (recorded SHA not found, see Known issues) and PET-73 (Red run locally) have no separate Red commit. | [`tdd-evidence.md` → Preserved Red commits](tdd-evidence.md#preserved-red-commits) |
| ANM-NFR-01 (animal list ≤ 2 s) | **Pass** – 100/100 within 2 s. Local (macOS, PET-7): median 0.15 ms, p95 0.31 ms, max 2.25 ms. CI runner (run [49130000759](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/49130000759)): p95 2.29 ms, max 12.31 ms. Trial 2 (Ubuntu): p95 0.36 ms, max 3.20 ms. | [`SRS.md`](SRS.md), [`deployment-log.md`](deployment-log.md) |
| NFR-USA-01 (usability) | Pass, 3/3 participants, average 25.6 s in the reject task; re-run on 2026-12-26, one approve time not recorded (PET-80) | [`usability-evaluation.md`](usability-evaluation.md) |
| Test deployment | Every PR and `main` push deploys the CI image and smoke tests it (`deploy-test` job) | [`deployment-log.md`](deployment-log.md), [`operations-guide.md`](operations-guide.md) |
| Rollback | Rehearsed: broken `/health` stopped by the health gate, **restored in 3 s** (total outage 66 s, data volume kept). Trial 2 rollback: 1 s. | [`rollback-rehearsal.md`](rollback-rehearsal.md) |
| Defects | DEF-001 … DEF-007 with reproduction steps | [`defect-log.md`](defect-log.md) |

## Setup guide verification

| Trial | Who / machine | Result |
|---|---|---|
| Trial 1 (PET-63) | Gülfem Solak, macOS 26.7.3 / Apple M2, 2026-12-13 | All steps passed after 6 fixes |
| Trial 2 (PET-81) | Gülfem Solak (took over from Said; author of the guide), clean Ubuntu 24.04.5 LTS with an empty Docker cache, 2026-12-15 | All steps 1–7 in about 33 min after 8 fixes |
| Independent check | Ayşe Yılmaz, Windows 11 Pro 26H2 (build 26300.9974), 2026-12-16 | README steps 1–5 passed (Option A) in about 11 min; smoke test run in MSYS2 UCRT64 Bash instead of Git Bash – signed row in [`setup-guide-trials.md`](setup-guide-trials.md#independent-check) (PR #79) |

Details: [`setup-guide-trials.md`](setup-guide-trials.md). Using the site:
[`quick-start-user-guide.md`](quick-start-user-guide.md).

## Completed cards by person

Built from the titles of the merged pull requests (PR numbers in brackets).
Checked against the Jira board on 2026-12-16: every card below is Done. Done
cards without a pull request (PET-2, PET-21, PET-31, PET-53) are not listed.

| Person | Cards |
|---|---|
| P1 – Gülfem Solak | [PET-1](https://aysegulyildizy.atlassian.net/browse/PET-1) (#2), [PET-6](https://aysegulyildizy.atlassian.net/browse/PET-6) (#6), [PET-3](https://aysegulyildizy.atlassian.net/browse/PET-3) (#25), [PET-5](https://aysegulyildizy.atlassian.net/browse/PET-5) (#26), [PET-60](https://aysegulyildizy.atlassian.net/browse/PET-60) (#49), [PET-4](https://aysegulyildizy.atlassian.net/browse/PET-4) (#50), [PET-41](https://aysegulyildizy.atlassian.net/browse/PET-41) (#51), [PET-61](https://aysegulyildizy.atlassian.net/browse/PET-61) (#52/#53), [PET-42](https://aysegulyildizy.atlassian.net/browse/PET-42) (#57), [PET-62](https://aysegulyildizy.atlassian.net/browse/PET-62) (#58), [PET-7](https://aysegulyildizy.atlassian.net/browse/PET-7) (#59), [PET-43](https://aysegulyildizy.atlassian.net/browse/PET-43) (#60), [PET-63](https://aysegulyildizy.atlassian.net/browse/PET-63) (#61/#62), [PET-81](https://aysegulyildizy.atlassian.net/browse/PET-81) (#66), [PET-44](https://aysegulyildizy.atlassian.net/browse/PET-44) (#68/#80) |
| P2 – Ayşe Yılmaz | [PET-8](https://aysegulyildizy.atlassian.net/browse/PET-8) (#4), [PET-9](https://aysegulyildizy.atlassian.net/browse/PET-9) (#5), [PET-10](https://aysegulyildizy.atlassian.net/browse/PET-10) (#27), [PET-64](https://aysegulyildizy.atlassian.net/browse/PET-64) (#28), [PET-11](https://aysegulyildizy.atlassian.net/browse/PET-11) (#29), [PET-12](https://aysegulyildizy.atlassian.net/browse/PET-12) (#30), [PET-13](https://aysegulyildizy.atlassian.net/browse/PET-13) (#31), [PET-14](https://aysegulyildizy.atlassian.net/browse/PET-14) (#32), [PET-45](https://aysegulyildizy.atlassian.net/browse/PET-45) (#33), [PET-65](https://aysegulyildizy.atlassian.net/browse/PET-65) (#34), [PET-46](https://aysegulyildizy.atlassian.net/browse/PET-46) (#37), [PET-66](https://aysegulyildizy.atlassian.net/browse/PET-66) (#38) |
| P3 – Helin Harman | [PET-15](https://aysegulyildizy.atlassian.net/browse/PET-15) (#7), [PET-16](https://aysegulyildizy.atlassian.net/browse/PET-16) (#8), [PET-67](https://aysegulyildizy.atlassian.net/browse/PET-67) (#11), [PET-17](https://aysegulyildizy.atlassian.net/browse/PET-17) (#17), [PET-18](https://aysegulyildizy.atlassian.net/browse/PET-18) (#18), [PET-20](https://aysegulyildizy.atlassian.net/browse/PET-20) (#19), [PET-19](https://aysegulyildizy.atlassian.net/browse/PET-19) (#20), [PET-47](https://aysegulyildizy.atlassian.net/browse/PET-47) (#21), [PET-48](https://aysegulyildizy.atlassian.net/browse/PET-48) (#54), [PET-68](https://aysegulyildizy.atlassian.net/browse/PET-68) (#55), [PET-69](https://aysegulyildizy.atlassian.net/browse/PET-69) (#56) |
| P4 – Ayşegül Yıldız | [PET-23](https://aysegulyildizy.atlassian.net/browse/PET-23) (#3), [PET-24](https://aysegulyildizy.atlassian.net/browse/PET-24) (#3), [PET-25](https://aysegulyildizy.atlassian.net/browse/PET-25) (#3), [PET-26](https://aysegulyildizy.atlassian.net/browse/PET-26) (#3), [PET-50](https://aysegulyildizy.atlassian.net/browse/PET-50) (#3), [PET-22](https://aysegulyildizy.atlassian.net/browse/PET-22) (#9), [PET-49](https://aysegulyildizy.atlassian.net/browse/PET-49) (#10), [PET-70](https://aysegulyildizy.atlassian.net/browse/PET-70) (#12), [PET-71](https://aysegulyildizy.atlassian.net/browse/PET-71) (#13), [PET-75](https://aysegulyildizy.atlassian.net/browse/PET-75) (#14), [PET-72](https://aysegulyildizy.atlassian.net/browse/PET-72) (#15), [PET-51](https://aysegulyildizy.atlassian.net/browse/PET-51) (#16), [PET-73](https://aysegulyildizy.atlassian.net/browse/PET-73) (#22), [PET-33](https://aysegulyildizy.atlassian.net/browse/PET-33) (#23), [PET-74](https://aysegulyildizy.atlassian.net/browse/PET-74) (#24), [PET-27](https://aysegulyildizy.atlassian.net/browse/PET-27) (#39), [PET-28](https://aysegulyildizy.atlassian.net/browse/PET-28) (#40), [PET-76](https://aysegulyildizy.atlassian.net/browse/PET-76) (#41), [PET-77](https://aysegulyildizy.atlassian.net/browse/PET-77) (#42), [PET-78](https://aysegulyildizy.atlassian.net/browse/PET-78) (#43), [PET-56](https://aysegulyildizy.atlassian.net/browse/PET-56) (#45), [PET-57](https://aysegulyildizy.atlassian.net/browse/PET-57) (#46), [PET-58](https://aysegulyildizy.atlassian.net/browse/PET-58) (#47), [PET-59](https://aysegulyildizy.atlassian.net/browse/PET-59) (#48), [PET-54](https://aysegulyildizy.atlassian.net/browse/PET-54) (#73), [PET-55](https://aysegulyildizy.atlassian.net/browse/PET-55) (#74) |
| P5 – Said Karahasanoğlu | [PET-29](https://aysegulyildizy.atlassian.net/browse/PET-29) (#35), [PET-30](https://aysegulyildizy.atlassian.net/browse/PET-30) (#36), [PET-52](https://aysegulyildizy.atlassian.net/browse/PET-52) (#63), [PET-80](https://aysegulyildizy.atlassian.net/browse/PET-80) (#64), [PET-79](https://aysegulyildizy.atlassian.net/browse/PET-79) (#65), [PET-32](https://aysegulyildizy.atlassian.net/browse/PET-32) (#70), [PET-34](https://aysegulyildizy.atlassian.net/browse/PET-34) (#71) |

PET-81 was reassigned from Said to Gülfem on 15 Dec.

## Fixed defects

Found in setup trial 2 (PET-81), logged in PR #67 and fixed test-first in
PR #69 (PET-79).

| Defect | Fix | Source |
|---|---|---|
| DEF-006 (High): `/Dashboard` opened without staff sign-in and showed applicant emails | Fixed in `0704e6d` (PR #69): the dashboard page now requires the staff role | [`defect-log.md`](defect-log.md), [`tdd-evidence.md`](tdd-evidence.md) |
| DEF-007 (Medium): Application History stayed empty; decisions were not recorded | Fixed in `ccfe352` (PR #69): staff status changes are written to Application History | [`defect-log.md`](defect-log.md), [`tdd-evidence.md`](tdd-evidence.md) |

## Known issues and deferred items

| Item | Source |
|---|---|
| **Apply** lists its own demo animals, not the animals under **Animals**; a confirmed placement does not change the animal's badge | [`quick-start-user-guide.md`](quick-start-user-guide.md#known-limitations-december-2026) |
| Decision without a reason shows the technical suffix `(Parameter 'reason')` | Quick-start guide, Trial 2 |
| Animals and placements are in memory and reset on restart; only applications are stored (SQLite) | README "Docker reference → Notes" |
| A failing deploy takes the test environment down for up to 66 s (no blue/green switch) | [`rollback-rehearsal.md`](rollback-rehearsal.md) |
| PET-11 Red commit `daa1b56` in the TDD log does not exist in the repository (candidate `2e9cf5e`, owner to confirm) | [`tdd-evidence.md`](tdd-evidence.md#preserved-red-commits) |
| Deferred features: advanced reporting, analytics exports and multi-field search; self-service applicant profile editing and attachments; multi-stage approval workflows | [`SRS.md` → MVP and Deferred Features](SRS.md#minimum-viable-product-mvp-and-deferred-features) |
