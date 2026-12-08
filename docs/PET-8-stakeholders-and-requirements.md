# PET-8 — Stakeholders and Adoption Requirements

**Project:** Online Pet Adoption Site  
**Work reference:** REQ-01  
**Owner:** Ayşe Yılmaz (Person 2)  
**Phase:** Week 1

## Stakeholders

| Stakeholder | Role | Main need |
| --- | --- | --- |
| Applicant | Selects an animal and submits an adoption application. | Know what information to provide and whether the application was received. |
| Shelter Staff | Reviews applications and records decisions. | See the information needed to review applications and record the reason for each decision. |
| Shelter Manager | Defines adoption policies and oversees final placements. | Ensure staff follow a consistent process and each animal has at most one finalized placement. |

## Requirements Discovery Notes

| Topic | Proposed requirement |
| --- | --- |
| Application form | Collect a contact method and a short statement explaining why the applicant wants to adopt the selected animal. |
| Submission | Show a confirmation after successful submission and set the initial application status to `Submitted`. |
| Duplicate applications | Prevent the same applicant from submitting a second active application for the same animal and display a clear message. |
| Staff decisions | Allow only authorized staff to approve or reject an application and record the reason for the decision. |
| Final placement | Allow at most one finalized placement per animal. Treat application approval and final placement as separate steps. |

## Project Constraints

- Applications and placements may move only between defined statuses.
- Automated adoption decisions, identity verification, and payments are outside project scope.

## Open Questions

| ID | Question | Related task |
| --- | --- | --- |
| OQ-01 | Which form fields are mandatory, and can contact details be reused from the applicant's profile? | PET-10 |
| OQ-02 | Can an applicant reapply for the same animal after a rejection or withdrawal? | PET-12 |
| OQ-03 | At which stages can an applicant withdraw an application? | PET-13 |
| OQ-04 | Can applicants apply for an animal marked `On Hold`? | PET-10 |

## Follow-up

Use these notes as input for PET-9, the initial SRS. Track open questions until the team agrees on the corresponding rules.

See the [PET-65 scenario walkthrough and requirements review](PET-65-elicitation-and-review.md) for the second elicitation technique and the OQ-02 decision.
