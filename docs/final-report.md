# Online Pet Adoption Site

**Final Project Report — working draft**

**Team:** Gülfem Solak (delivery), Ayşe Yılmaz (requirements), Helin Harman (architecture), Ayşegül Yıldız (process and coordination), Said Karahasanoğlu (testing)

**Draft date:** 26 December 2026

**Repository:** [GitHub](https://github.com/gulfemsolak/pet-adoption-site) · **Project board:** [Jira](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)

**Latest published version:** [v1.0](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.0) (`7ab476a`). The submission version will be recorded after [PET-21 / PR #90](https://github.com/gulfemsolak/pet-adoption-site/pull/90) is merged and a new release is published.

## 2. Product scope

Shelter staff need a consistent way to publish available animals, track adoption applications, and avoid confirming two placements for the same animal. Applicants can browse animals, submit an application, check its status, and withdraw an active request. Staff and administrators can review applications, record decisions with reasons, and finalize eligible placements. A staff dashboard and application history make pending work and prior decisions visible. Advanced reporting and exports, applicant profile editing and attachments, and further approval stages were deferred to keep the MVP manageable. See the [SRS scope](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/SRS.md#scope-and-feasibility).

## 3. Requirements and changes

Ayşe’s SRS baseline links each requirement to Jira, design and verification. A scenario walkthrough clarified the required fields (animal, email and reason), which animals accept applications, and when applicants can withdraw. Valid requests receive a reference number and are stored in SQLite; invalid requests receive field errors, and a second active request for the same applicant and animal is rejected.

[CR-01](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/requirements-change-log.md#cr-01-pre-placement-review) was accepted in the simulated shelter-manager review: staff must complete an additional review before confirming placement. [CR-02](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/requirements-change-log.md#cr-02-pre-placement-review-outcome-and-reason) proposes a `Cleared` or `Not Cleared` outcome with a non-blank reason; only `Cleared` satisfies the proposed gate. The v1.0 policy checks application approval; PET-21 adds the separate gate and is pending merge in this draft. The [simulated customer decision](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/customer-approval.md) accepted the SRS baseline, not the running application unconditionally.

## 4. Architecture and key decisions

Helin’s design separates the .NET 10 Razor Pages and HTTP endpoints (`PetAdoption.Api`) from domain rules (`PetAdoption.Core`) and xUnit verification (`PetAdoption.Tests`). Keeping authorization and workflow rules in Core makes them testable without running the site. Store interfaces separate those rules from SQLite and in-memory implementations. `IPlacementEligibilityPolicy` gives the review gate a single place to enforce eligibility. Only Staff or Admin can approve or reject an application under review, and a reason is required.

**Figure 1. Application lifecycle** (adapted from the [UML state diagrams](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/uml/state-diagrams.md#1-adoption-application-state-diagram)).

```mermaid
stateDiagram-v2
    [*] --> Submitted
    Submitted --> UnderReview : Staff or Admin starts review
    Submitted --> Withdrawn : Applicant withdraws
    UnderReview --> Approved : Staff or Admin approves with reason
    UnderReview --> Rejected : Staff or Admin rejects with reason
    UnderReview --> Withdrawn : Applicant withdraws
    Approved --> [*]
    Rejected --> [*]
    Withdrawn --> [*]
```

See the [architecture notes](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/architecture.md) and [review and placement sequence diagrams](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/uml/sequence-diagram.md).

## 5. Process and learning

Ayşegül tracked Kanban WIP against limits of Ready 6, In Progress 5 and Review 3. The first snapshot showed six cards in Review, twice its limit; Ready and In Progress were below theirs. The team shifted attention to approving and unblocking existing PRs and added an early mergeability check after recurring conflicts in the shared AI usage log. Automated acceptance scenarios were added to cover the workflows that mattered most. The [Kanban metrics](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/kanban-final-metrics-2026-12-08.md) record the board snapshot and process improvements.

## 6. Testing outcomes

Said’s test evidence covers the application lifecycle, duplicate active submissions, competing placement attempts, and denial of unauthorized decisions. CI publishes xUnit results and coverage. PET-33 separately confirmed that the existing uniqueness test failed when the duplicate-placement guard was removed in an isolated copy; restoring it made the test and the full baseline suite pass (**145/145** on `6a7837e`). The submission test total will be taken from CI on the newly tagged release, not from the baseline or the unmerged PR.

In the 26 December [usability evaluation](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/usability-evaluation.md), all three participants completed the reject task with no critical navigation errors and a mean time of **25.6 seconds** against a **45-second** target. All three completed the approve task too, but one time was missing, so only the reject task was counted as a pass for `NFR-USA-01`.

## 7. Delivery and release

Gülfem’s delivery workflow uses reviewed pull requests and GitHub Actions to build and test the code, build a SHA-tagged Docker image, and deploy that same image to a test container for smoke checks. `/health` reports the commit version. A rollback rehearsal restored the last known good image in three seconds and preserved the data volume. The setup guide was tried on macOS and Ubuntu and independently checked on Windows. The [v1.0 release notes](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/release-notes-v1.0.md) record this baseline; the submission release and its CI run will be linked after publication.

## 8. Limitations

- The MVP excludes advanced reporting, profile editing, attachments and additional approval stages. It was verified in a test deployment.
- The usability sample was small, consisted of engineering students rather than shelter staff, and participants completed rejection after practicing the same path for approval.
- Submission timing (`APP-NFR-01`) and full authorization coverage (`AUTH-NFR-01`) are still listed as pending in the [traceability matrix](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/requirements-traceability-matrix.md). Before export, recheck those items, the PET-21 implementation and CR-02 decision status against the release.

## 9. Links

- [Evidence index](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/EVIDENCE-INDEX.md)
- [Setup guide](https://github.com/gulfemsolak/pet-adoption-site/blob/main/README.md#setup-guide) and [quick-start user guide](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/quick-start-user-guide.md)
- [Team section drafts](https://github.com/gulfemsolak/pet-adoption-site/blob/main/docs/report-and-presentation-draft-pet-59.md) and [GitHub releases](https://github.com/gulfemsolak/pet-adoption-site/releases)
