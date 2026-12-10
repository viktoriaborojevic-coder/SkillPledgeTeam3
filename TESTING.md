# SkillPledge manual testing

## How to test

From the repository root, run the app with its Development launch profile:

```powershell
dotnet run --project SkillPledgeTeam3 --launch-profile http
```

Open [http://localhost:5018](http://localhost:5018). This profile sets `ASPNETCORE_ENVIRONMENT=Development`; startup applies migrations and seeds demo data in Development. On Windows, the checked-in connection string targets LocalDB. On macOS, configure `ConnectionStrings:DefaultConnection` with your local SQL Server connection string using .NET user secrets before running.

Demo accounts (both use the password set in `Data/DbSeeder.cs`):

| Email | Password |
|---|---|
| `amina@skillpledge.local` | `Demo!2026` |
| `leo@skillpledge.local` | `Demo!2026` |

To reset the demo data, first verify that the configured connection string targets a disposable local development database and that you are willing to lose **all** data in it. From the repository root, drop that database, then run the Development profile again:

```powershell
dotnet ef database drop --project SkillPledgeTeam3
dotnet run --project SkillPledgeTeam3 --launch-profile http
```

The drop command is destructive; do not run it against a shared, production, or otherwise valuable database. This guide does not run either command.

## Browser checks

Use the seeded projects and accounts unless a step says to register a fresh, unique account. For ownership checks, Amina owns “Community Garden Watering Plan” and “Student Food Exchange”; Leo owns “Accessible Campus Navigation” and “Local Heritage Story Walk”. Perform each check and fill in **Result** and **Issue** during testing.

### US1 — Register and log in

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T01 | Sign out, register with a new unique email and valid password, then log in with those credentials. | Registration succeeds and the new account can log in. |  |  |
| T02 | Try to register with an email already used by a demo account. | Registration is rejected with a validation message; the existing account is not replaced. |  |  |
| T03 | Sign in as `amina@skillpledge.local` with an incorrect password. | Login is rejected and an error is shown. |  |  |
| T04 | Submit the registration form with required values blank. | The form is not accepted and validation errors are shown. |  |  |

### US2 — Post a project

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T05 | Sign in, open **Projects** → **Post a project**, enter a title, description, future deadline and at least one skill, then submit. | The project is created as Open and its details page shows the submitted information and skills. |  |  |
| T06 | Submit the project form with the title, description and deadline blank. | The project is not created and required-field validation is shown. |  |  |
| T07 | Submit a new project with today’s date or a past deadline. | The project is not created and the deadline validation says it must be in the future. |  |  |
| T08 | Submit a project without selecting any skill. | The project is not created and a skill-selection validation message is shown. |  |  |

### US3 — Browse open projects

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T09 | Sign out and open **Projects**. | The project list is publicly available and contains open projects, with links to their details. |  |  |
| T10 | Filter by a skill present on a seeded open project. | Only open projects needing that skill are listed. |  |  |
| T11 | Search for text that matches no project title or description, optionally combined with a skill filter. | “No projects found” is displayed; no non-matching project appears. |  |  |

### US4 — Edit or delete my project

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T12 | Sign in as Amina, open one of her projects, edit its title or description, and save. | The change is saved and shown on the project details page. |  |  |
| T13 | From a project you own, open **Delete project**, then choose **Cancel** or **Cancel and return to project**. | The project remains available and is not deleted. |  |  |
| T14 | Sign in as Amina and confirm deletion of one of her projects from the delete page. | The project is deleted and no longer appears in the open-project list. |  |  |
| T15 | Sign in as Leo and enter Amina’s project edit and delete URLs directly, using the project ID from its details URL. | Both owner-only actions are forbidden; Amina’s project remains unchanged. |  |  |
| T16 | While signed in, open an edit or delete URL with a nonexistent project ID; then sign out and request an edit URL for an existing project. | A nonexistent project returns Not Found; the signed-out request redirects to login rather than allowing an edit. |  |  |

### US5 — Offer knowledge (pledge)

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T17 | Sign in as Leo, open Amina’s “Community Garden Watering Plan”, choose a skill it needs, enter 5 hours and submit. | The pledge is saved and appears on the project details page with the selected skill and hours. |  |  |
| T18 | On an eligible project, submit a pledge with 0 hours. | The pledge is rejected and the 1–200 hour validation is shown. |  |  |
| T19 | On an eligible project, submit a pledge with 201 hours. | The pledge is rejected and the 1–200 hour validation is shown. |  |  |
| T20 | Submit a pledge without choosing a skill, or tamper with the request to use a skill the project does not need. | The pledge is rejected; no pledge with a missing or unneeded skill is saved. |  |  |
| T21 | Try to pledge to your own project; then try a project whose status is not Open, such as “Accessible Campus Navigation” as Amina. | Neither pledge is created; the page explains that pledging to your own project or a non-open project is not allowed. |  |  |
| T22 | Sign in as a user who has already pledged a skill to a project and submit the same skill again; then sign out and try the pledge page. | The duplicate is rejected; the signed-out user is redirected to login. |  |  |

### US6 — Skills covered progress

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T23 | After a clean demo reset, view “Community Garden Watering Plan” details and the open-project list. | Its seeded Data analysis pledge is reflected as 1 of 3 skills covered and as a covered skill; the same progress is visible in both places. |  |  |
| T24 | Create a project with at least two required skills and no pledges, then view its details. | Progress shows 0 covered skills and 0%; no required skill is marked covered. |  |  |
| T25 | Use a project owned by a third account; have two different non-owners pledge the same required skill and view its progress. | That skill counts once toward coverage, not once per pledge; the percentage stays within 0–100%. |  |  |

### US7 — Search by skill

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T26 | Open **Projects**, choose a skill from **Skill needed**, and apply the filter. | Every listed project is Open and needs the selected skill. |  |  |
| T27 | Combine a skill filter with search text that matches a project needing a different skill. | The combined filters return no projects and show “No projects found”. |  |  |
| T28 | Apply a skill filter, then select **Clear**. | The filter is removed and the open-project list returns without the selected skill restriction. |  |  |

### US8 — My projects and pledges

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T29 | Sign in as Amina and open **My SkillPledge**. | The dashboard lists her projects and her pledge to Leo’s project, with project, pledge and pledged-hour totals for her account only. |  |  |
| T30 | Sign in as Leo and open **My SkillPledge**. | The dashboard lists Leo’s projects and his pledge to Amina’s project; Amina’s projects and pledge are not included in Leo’s totals. |  |  |
| T31 | Register and sign in with a fresh account that has no projects or pledges, then open the dashboard. | The totals are zero and the empty-state messages for projects and pledges are shown. |  |  |
| T32 | Sign out and request `/Dashboard` directly. | The signed-out request redirects to login; dashboard data is not shown. |  |  |
| T33 | On the dashboard, choose **Withdraw** for your own pledge and cancel the browser confirmation. | The pledge remains on the dashboard and project details. |  |  |
| T34 | Repeat the withdrawal and confirm it. | The pledge is removed and the dashboard pledge count and pledged hours update. |  |  |

## Backlog criteria not verifiable from repository

No detailed US1–US8 backlog or acceptance-criteria document was found in the repository; the README contains only the project name. The user-story titles in the task and the behavior visible in the code are therefore the comparison limit. The checks above cover observed behavior, not a claim that every intended acceptance criterion is satisfied.

- **Missing:** No specific behavior can be classified as missing from a title alone; no detailed criterion was available to compare against.
- **Partial:** No specific criterion can be reliably classified as partially implemented without the expected outcomes.
- **Unclear:** Detailed acceptance criteria for all eight stories are unavailable. Corresponding baseline areas exist in `Areas/Identity` (Identity UI configured in `Program.cs`), `ProjectsController` and project views, `PledgesController` and pledge views, `ProjectRules` and `_SkillsProgress.cshtml`, `ProjectsController.Index` search/filtering, and `DashboardController` / `Views/Dashboard/Index.cshtml`. Whether those areas meet additional backlog details cannot be determined from the repository.
