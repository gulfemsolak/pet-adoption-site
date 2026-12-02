# Software Requirements Specification

| ID | Type | Description | Priority | Source |
|----|------|-------------|----------|--------|
| PLC-UR-01 | User requirement | As authorized shelter staff, I want to finalize an eligible adoption placement so that the animal can be recorded as placed in its new home. | High | Person 4 / PET-50 |
| PLC-SR-01 | System requirement | The system shall finalize a placement only when the referenced application satisfies the placement eligibility policy. | High | Person 4 / PET-23 |
| PLC-SR-02 | System requirement | The system shall atomically enforce at most one confirmed placement for each animal. | Critical | Person 4 / PET-24 |
| PLC-SR-03 | System requirement | The system shall permit a pending placement to become confirmed or cancelled and shall reject transitions from either terminal state. | High | Person 4 / PET-26 |
| PLC-NFR-01 | Non-functional requirement | In a test of 20 concurrent confirmation attempts for one animal, exactly one attempt shall create a confirmed placement and the stored data shall contain no duplicate confirmed placement. | Critical | Person 4 / PET-25 |
