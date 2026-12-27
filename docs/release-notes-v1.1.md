# Release notes – v1.1 (PET-44 / OPS-07)

Adds the staff pre-placement review to the Online Pet Adoption Site, plus the
documentation and evidence updates merged since `v1.0`.

## Release identity

| Item | Value |
|---|---|
| Version | `v1.1` |
| Date | 2026-12-27 (notes written) |
| Base checked for this release | `383bcca4af7282c97c6e28f8d7469b47fc42acda` (merge of PR #90), push CI run [52151877388](https://github.com/gulfemsolak/pet-adoption-site/actions/runs/52151877388): `build-test`, `docker-image`, `deploy-test` all **success**; 167/167 tests |
| Tagged commit | The merge commit of this pull request; see the [GitHub release](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.1) |

## What is new since v1.0

**Pre-placement review** – [PET-21](https://aysegulyildizy.atlassian.net/browse/PET-21), [PR #90](https://github.com/gulfemsolak/pet-adoption-site/pull/90), Helin Harman.

- Staff record `Cleared` or `Not Cleared`, with a required reason, on the status page of an approved application. Saved reviews appear in the Application History.
- Placement is blocked without a `Cleared` review, and the page and the API explain why.

| Requirement | Change request | Status in the [change log](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/requirements-change-log.md) |
|---|---|---|
| PLC-SR-04 | CR-01 | Accepted in simulated customer review. Implemented and tested under PET-21 (2026-12-26). |
| PLC-SR-05 | CR-02 | Proposed for team review. Implemented and tested together with CR-01 under PET-21 (2026-12-26); no team decision is recorded yet. |

## Documentation and evidence updates since v1.0

Merged pull requests from `git log v1.0..main`; none of these change application code.

| PR | Update |
|---|---|
| [#81](https://github.com/gulfemsolak/pet-adoption-site/pull/81) | PET-44: post-release docs for v1.0 |
| [#82](https://github.com/gulfemsolak/pet-adoption-site/pull/82) | PET-59: architecture section of the report draft |
| [#83](https://github.com/gulfemsolak/pet-adoption-site/pull/83) | PET-76: remaining-scope table synced after v1.0 |
| [#84](https://github.com/gulfemsolak/pet-adoption-site/pull/84) | PET-59: requirements section of the report draft; PET-11 Red commit confirmed as `2e9cf5e` |
| [#85](https://github.com/gulfemsolak/pet-adoption-site/pull/85) | PET-59: tests and evidence section of the report draft |
| [#86](https://github.com/gulfemsolak/pet-adoption-site/pull/86) | PET-30, PET-32: TDD cycle and coverage evidence |
| [#87](https://github.com/gulfemsolak/pet-adoption-site/pull/87) | PET-8: stakeholder interview and requirements feedback |
| [#88](https://github.com/gulfemsolak/pet-adoption-site/pull/88) | PET-80: usability re-run |
| [#89](https://github.com/gulfemsolak/pet-adoption-site/pull/89) | PET-17: authorization TDD cycle |

## Known issues

- The [v1.0 list](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/release-notes-v1.0.md#known-issues-and-deferred-items) still applies, except the PET-11 Red commit item, which PR #84 resolved.
- New in v1.1: pre-placement reviews are kept in memory and are lost on restart.
