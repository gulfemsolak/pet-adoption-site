# Quick-start user guide (PET-81 / NEW-13)

A short guide to **using** the Online Pet Adoption Site, for **applicants**
(people who want to adopt) and **shelter staff**. To install and start the
app, follow the [README setup guide](../README.md#setup-guide) first.

> **Fake data only.** This is a course project. Use made-up names and
> `@example.com` email addresses only, for example
> `test.applicant.ada@example.com`. Never enter a real name, email or phone number.

Page titles and button names below are written **in bold** exactly as they
appear in the app. They were checked in the running app on 2026-12-15
(commit `3ebce9a`; **Dashboard** and **Application History** on `dfeecc3`, re-checked after the DEF-006/DEF-007 fixes in PR #69).

## Open the site

| Where the app runs | Address |
|---|---|
| Your computer, started with `dotnet run` | <http://localhost:5195> |
| Your computer, started with Docker Compose | <http://localhost:8080> |
| The test environment (`scripts/deploy-test.sh`, see the [operations guide](operations-guide.md#test-environment)) | <http://localhost:8081> |

The site opens on **Animals**. The menu at the top is the same on every page:
**Animals**, **Apply**, **Staff Review**, **Placements**, **Dashboard**.

## For applicants

### 1. Browse the animals

1. Click **Animals** in the menu. The table lists each animal's name, species
   and a status badge: **Available** (green: you can apply), **On Hold**,
   **Adopted** or **Withdrawn**.
2. Click an animal's name to open its details page: **Species**, **Age** and
   **Description**. **Back to all animals** takes you back to the list.

The fake starting data has four animals: Test Cat Mia, Test Dog Zeytin and
Test Rabbit Bulut (Available) and Test Dog Karabas (On Hold).

### 2. Apply to adopt

1. Click **Apply**. The page is called **Adoption application**.
2. Fill in all three fields (all are required):
   - **Animal**: choose from the list.
   - **Contact email**: a fake `@example.com` address.
   - **Why would you like to adopt this animal?**: a short reason (up to 1,000 characters).
3. Click **Submit application**.
   - If something is missing, the page shows **Check the highlighted fields and
     submit the form again.** and a message next to each field, for example
     **Select an animal.**, **Enter your email address.** or **Enter a reason for adopting.**
   - **One active application per animal:** while your application for an
     animal is Submitted or Under Review, applying again with the same email
     for the same animal shows **You already have an active application for this animal.**
4. On success you see **Application confirmation** with your
   **Reference number** (for example `dc1303e1-1634-4257-ab00-8b5927dd3410`)
   and the status **Submitted**. **Write the reference down.**

### 3. Check your application status

1. On the confirmation page click **View application status**. The address
   is `/Applications/Status/<your reference>`; bookmark it.
2. **Application status** shows the **Reference number** and **Current status**:
   **Submitted** → **Under Review** → **Approved** or **Rejected**
   (or **Withdrawn**).
3. While the status is Submitted or Under Review you can click
   **Withdraw application**.

The status page opens only **in the browser you applied from**; anywhere
else the browser shows its own "HTTP ERROR 404" / "page not found" message. There is no form to look up a reference.
All private (incognito) windows of one browser share the same session, so on a
shared computer close every private window when you are done, and do not
share your status link.

## For staff

### 1. Sign in

1. Click **Staff Review** in the menu. You are taken to **Staff sign-in**.
2. Enter the **Staff access code** and click **Sign in**. You land on
   **Application review**.

**Where the code comes from:** there are no real accounts. The person who
starts the app chooses a fake code and passes it in as an environment
variable: `ApplicationReview__AccessCode=demo-only-code` for `dotnet run`, or
`STAFF_ACCESS_CODE=demo-only-code` for Docker Compose, `deploy-test.sh` and
`rollback-test.sh` (see README [Configuration](../README.md#3-configuration)).
If no code was set, the page only says **Staff access has not been configured.**
A wrong code shows **Staff sign-in is unavailable or the access code is incorrect.**

### 2. Add or edit an animal

1. When you are signed in, **Animals** shows an **Add animal** button.
2. **Add animal** form: **Name**, **Species**, **Age in years (0–30)** and
   **Description (optional)**. Click **Save animal** (or **Cancel**). New
   animals start as **Available**.
3. To change an animal, open its details page and click **Edit animal**.
   Change the fields and click **Save changes**. Saving keeps the animal's
   current status.

### 3. Review an application

1. **Application review** lists every application by **Reference** with its
   **Current status**, newest first. Click a reference.
2. On **Application status**:
   - Status **Submitted**: click **Start review**. The status becomes **Under Review**.
   - Status **Under Review**: type a **Decision reason**, then click
     **Approve** or **Reject**. A reason is required.
   - Status **Approved**: under **Record pre-placement review**, choose a
     **Review outcome** (**Cleared** or **Not Cleared**), type a **Review reason**
     and click **Save review**. Both are required. A new review replaces the
     earlier one.

### 4. Finalize a placement

Only an **Approved** application with a **Cleared** pre-placement review can be placed.

1. Click **Placements**. The page is called **Finalize placement**.
2. Enter the **Animal ID** and the **Application ID** (the reference). Both are
   long ids such as `5eed0000-0000-4000-8000-0000000000a2`.
3. Optional: tick **Also record staff approval before finalize (demo helper)**
   and fill in **Approval reason (optional)** to record the approval here.
   The pre-placement review is still required.
4. Click **Finalize placement**.
   - Success: **Placement confirmed for animal …** with a **Confirmed** badge.
   - **Application is not eligible. It must be Approved before finalization.**
   - **The pre-placement review is missing or incomplete. Staff must record it on
     the Application status page before finalization.**
   - **The pre-placement review outcome is Not Cleared. Only a Cleared review
     allows finalization.**
   - **This animal already has a confirmed placement.**
   - **Animal ID and Application ID must be non-empty GUIDs.**

### 5. Read the dashboard

Click **Dashboard** (staff only: without sign-in you are sent to **Staff
sign-in** first). The page is called **Staff Dashboard**:

- **Animal Status Counts**: how many animals are **Available**, **On Hold**,
  **Adopted** and **Withdrawn**, and **Total Animals**.
- **Pending Applications (n)**: every application that is still **Submitted**
  (not yet under review), newest first, with its **Application ID**,
  **Animal ID**, **Applicant Email** and **Submitted At (UTC)**. Click
  **Go to Staff Review** to start reviewing them.
- **View Application History** (or **History** in a row) opens
  **Application History**, a staff-only list of decisions with **User**,
  **Date / Time (UTC)**, **Decision** and **Reason**. Type an id in
  **Filter by Application ID:** and click **Filter**; **Clear filter** shows all.
  Every **Start review**, **Approve**, **Reject** and saved pre-placement review adds one entry (a failed
  attempt, for example without a reason, adds none). **User** shows the role
  (`Staff`), because everyone signs in with the same access code.

### 6. Sign out

Click **Sign out** at the bottom of **Application review**. You go back to
**Staff sign-in**. Staff sign-in also ends by itself after 8 hours.

## Known limitations (December 2026)

- **Apply** offers its own demo animals (**Miso (cat)**, **Poppy (dog)**),
  not the `Test …` animals listed under **Animals**.
- A confirmed placement does not change the animal's badge on **Animals**.
- Approve or Reject without a reason shows
  `A decision reason is required. (Parameter 'reason')`. Add a reason and try again.
- **Application History** is kept in memory: it is empty again after the app
  restarts, and it has no entries for decisions made before the restart.
- Pre-placement reviews are kept in memory: they are lost when the app restarts.
- Animals and placements are kept in memory: they go back to the fake starting
  data whenever the app restarts. Applications are kept.

## If something goes wrong

- The app does not start, a port is busy, or staff sign-in does not work: see
  README [Troubleshooting](../README.md#7-troubleshooting).
- Put everything back to the fake starting data: README
  [Reset the data](../README.md#reset-the-data).
- Report a bug: add it to the [defect log](defect-log.md) and tell the team.
