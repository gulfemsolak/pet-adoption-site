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

## Stakeholder Interview

### Interview Details

- **Date:** 26 December 2026
- **Interviewer:** Ayşe Yılmaz (Person 2)
- **Participant:** Participant representing a Shelter Adoption Coordinator
- **Method:** Semi-structured interview via WhatsApp
- **Purpose:** To understand stakeholder expectations regarding the adoption process and identify potential system requirements.

### Interview Questions and Responses

**Q1. How should the adoption process work from beginning to end?**

Applicants should browse available animals and choose an animal they feel connected to. They should then complete an application form and wait for approval from authorized shelter staff. Once approved, the adoption process should be finalized.

**Q2. What information should be required from applicants, and why?**

Applicants should provide their full name, phone number, residential address and age. Information about existing pets and previous pet ownership experience should also be collected to determine whether the applicant can provide suitable living conditions.

**Q3. What should applicants be informed about after submitting an application, and how?**

Applicants should be able to check whether their application has been accepted or rejected. They should be informed promptly through the website or via SMS.

**Q4. Should applicants be allowed to reapply for the same animal after rejection or withdrawal? Why?**

Yes, because living conditions and personal circumstances may change over time. However, repeated applications should not prevent or delay the animal's adoption.

**Q5. Until which stage should applicants be allowed to withdraw their application?**

Applicants should be allowed to withdraw their application until the animal is handed over to them, as their decisions and circumstances may change over time.

**Q6. Should new applications be accepted for an animal that is temporarily on hold?**

Even if formal applications are temporarily closed, expressions of interest could be collected. This would help the shelter find another suitable adopter quickly if the animal returns to the shelter.

**Q7. What should be checked after approval and before handing over the animal?**

The shelter should check compatibility with existing pets, vaccination records and health conditions. The safety and hygiene of the living environment should also be evaluated. Finally, the adopter should be informed about the animal's health, vaccinations and any special care requirements.

### Interview Findings

The interview identified the following stakeholder expectations:

- A clear and structured adoption workflow.
- Collection of relevant applicant information.
- Application status tracking and timely notifications.
- Reapplication opportunities after rejection or withdrawal.
- Application withdrawal options.
- Management of interest in temporarily unavailable animals.
- Final suitability checks before animal handover.

### Requirements Review

The interview findings were compared with the existing project requirements.

| Related Question | Interview Feedback | Current Project Decision |
| --- | --- | --- |
| OQ-01 | Collect personal and pet ownership information. | The current application form requires animal selection, contact email and adoption reason. |
| OQ-02 | Allow reapplication when circumstances change. | Reapplication is allowed after rejection or withdrawal, subject to availability and duplicate application rules. |
| OQ-03 | Allow withdrawal until animal handover. | Withdrawal is currently allowed only during Submitted and Under Review statuses. |
| OQ-04 | Collect expressions of interest for animals on hold. | Only Available animals accept new applications. An interest list may be considered as a future enhancement. |

The interview findings provide additional stakeholder feedback for requirements validation. Suggestions outside the current project scope are recorded for future consideration.

## Follow-up

Use these notes as input for PET-9, the initial SRS. Track open questions until the team agrees on the corresponding rules.

See the [PET-65 scenario walkthrough and requirements review](PET-65-elicitation-and-review.md) for the second elicitation technique and the OQ-02 decision.
