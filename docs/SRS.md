# Software Requirements Specification

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| PLC-UR-01 | User requirement | As authorized shelter staff, I want to finalize an eligible adoption placement so that the animal can be recorded as placed in its new home. | High | Person 4 / PET-50 |
| PLC-SR-01 | System requirement | The system shall finalize a placement only when the referenced application satisfies the placement eligibility policy. | High | Person 4 / PET-23 |
| PLC-SR-02 | System requirement | The system shall atomically enforce at most one confirmed placement for each animal. | Critical | Person 4 / PET-24 |
| PLC-SR-03 | System requirement | The system shall permit a pending placement to become confirmed or cancelled and shall reject transitions from either terminal state. | High | Person 4 / PET-26 |
| PLC-NFR-01 | Non-functional requirement | In a test of 20 concurrent confirmation attempts for one animal, exactly one attempt shall create a confirmed placement and the stored data shall contain no duplicate confirmed placement. | Critical | Person 4 / PET-25 |

## Adoption Application Requirements

**Work reference:** PET-9 / REQ-02  
**Source:** PET-8 stakeholder and requirements notes

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| APP-UR-01 | User requirement | As an applicant, I want to submit an application for a selected animal and receive confirmation that it was received. | High | PET-8 / PET-11 |
| APP-UR-02 | User requirement | As a shelter staff member, I want to see each application's status so that I can identify which applications still need review. | High | PET-8 / PET-13 |
| APP-SR-01 | System requirement | The system shall store a valid application for an eligible animal with the initial status `Submitted` and confirm receipt. If validation fails, the system shall display the errors and store no application. | High | PET-8 / PET-10 / PET-11 |
| APP-SR-02 | System requirement | If the same applicant already has a `Submitted` or `Under Review` application for the same animal, the system shall reject the new submission, display a duplicate-application message, and retain the existing application. | High | PET-8 / PET-12 |
| APP-SR-03 | System requirement | The system shall support `Submitted`, `Under Review`, `Approved`, `Rejected`, and `Withdrawn` as application statuses. It shall reject transitions outside the defined workflow and retain the current status. Only authorized shelter staff may approve or reject an application. | High | PET-8 / PET-13 |
| APP-NFR-01 | Non-functional requirement | In the CI test environment, at least 95 of 100 sequential valid submissions for distinct applicant–animal pairs shall return a successful response within 2 seconds each, measured from request to response. | Medium | PET-9 / REQ-02 |

### Open Decisions

| ID | Question | Follow-up |
|----|----------|-----------|
| OQ-01 | Which form fields are mandatory, and can contact details be reused from the applicant's profile? | PET-10 |
| OQ-02 | Can an applicant reapply after rejection or withdrawal? Should an `Approved` application block a new submission while placement is pending? | PET-12 |
| OQ-03 | At which stages can an applicant withdraw an application? | PET-13 |
| OQ-04 | Can applicants submit an application for an animal marked `On Hold`? | PET-10 |
