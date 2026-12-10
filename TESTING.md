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

Use the seeded projects and accounts unless a step says to register a fresh, unique account. For ownership checks, Amina owns “Community Garden Watering Plan” and “Student Food Exchange”; Leo owns “Accessible Campus Navigation” and “Local Heritage Story Walk”. Reset the disposable demo database before repeating cases that rely on the original seed after a destructive test. Perform each check and fill in **Result** and **Issue** during testing.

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
| T11 | Search for text that matches no project title or description. | “No projects found” is displayed; no non-matching project appears. |  |  |
| T12 | In the seeded list, check the project statuses and confirm “Accessible Campus Navigation” and “Local Heritage Story Walk” are not listed. | In-progress and completed projects are excluded from the open-project list. |  |  |
| T13 | Open `/Projects/Details/2147483647`. | Not Found is returned for the unknown project ID. |  |  |

### US4 — Edit or delete my project

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T14 | Sign in as Amina, open one of her projects, edit its title or description, and save. | The change is saved and shown on the project details page. |  |  |
| T15 | From a project you own, open **Delete project**, then choose **Cancel** or **Cancel and return to project**. | The project remains available and is not deleted. |  |  |
| T16 | Sign in as Amina and confirm deletion of one of her projects from the delete page. | The project is deleted and no longer appears in the open-project list. |  |  |
| T17 | Sign in as Leo and enter Amina’s project edit and delete URLs directly, using the project ID from its details URL. | Both owner-only actions are forbidden; Amina’s project remains unchanged. |  |  |
| T18 | While signed in, open an edit or delete URL with a nonexistent project ID; then sign out and request an edit URL for an existing project. | A nonexistent project returns Not Found; the signed-out request redirects to login rather than allowing an edit. |  |  |
| T19 | If you have an owned project whose deadline is already in the past, edit its title but leave the deadline unchanged, then save. | The edit succeeds and the existing past deadline is retained. |  |  |
| T20 | Edit an owned project with a future deadline, change the deadline to today or an earlier date, and save. | The edit is rejected with “The deadline must be in the future”; no changes are saved. |  |  |

### US5 — Offer knowledge (pledge)

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T21 | Sign in as Leo, open Amina’s “Community Garden Watering Plan”, choose a skill it needs, enter 5 hours and submit. | The pledge is saved and appears on the project details page with the selected skill and hours. |  |  |
| T22 | On an eligible project, submit a pledge with 0 hours. | The pledge is rejected and the 1–200 hour validation is shown. |  |  |
| T23 | On an eligible project, submit a pledge with 201 hours. | The pledge is rejected and the 1–200 hour validation is shown. |  |  |
| T24 | Submit a pledge without choosing a skill, or tamper with the request to use a skill the project does not need. | The pledge is rejected; no pledge with a missing or unneeded skill is saved. |  |  |
| T25 | As a project owner, open `/Pledges/Create?id=<your-project-id>`; then as Amina open `/Pledges/Create?id=<Accessible-Campus-Navigation-id>`. | Neither pledge can be submitted. The owner sees “You cannot pledge to your own project”; Amina sees “This project is not open for pledges”. |  |  |
| T26 | Sign in as a user who has already pledged a skill to a project and submit the same skill again; then sign out and try the pledge page. | The duplicate is rejected; the signed-out user is redirected to login. |  |  |
| T27 | For an Open project whose deadline has passed, use an authenticated browser session to POST directly to `/Pledges/Create` with that project ID, one of its required skills, valid hours, and a valid antiforgery token. | The submission is rejected with “The deadline has passed”; no pledge is saved. |  |  |
| T28 | As the pledge owner, note your pledge ID. Sign in as another user and POST to `/Pledges/Withdraw` using that ID and a valid antiforgery token. | The request is forbidden and the pledge remains. |  |  |
| T29 | On project details, choose **Withdraw** for your own pledge and cancel the browser confirmation. | The pledge remains on the project details page. |  |  |
| T30 | On project details, choose **Withdraw** for your own pledge and confirm it. | The pledge is removed and the browser returns to that project's details page. |  |  |
| T31 | Using the browser's network/devtools controls, submit a withdrawal POST for your own pledge without its antiforgery token. | The request is rejected and the pledge remains. |  |  |
| T32 | Sign out and open the details page for an Open, not-expired project. Click **Log in to offer your knowledge**. | The Login page opens with a return path to the pledge form for that project. |  |  |
| T33 | On a project with pledges from two different users, sign in as each pledger and inspect the project details. | Each user sees **Withdraw** only on their own pledge row; other users' pledge rows have no Withdraw action. |  |  |

### US6 — Skills covered progress

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T34 | After a clean demo reset, view “Community Garden Watering Plan” details and the open-project list. | Its seeded Data analysis pledge is reflected as 1 of 3 skills covered and as a covered skill; the same progress is visible in both places. |  |  |
| T35 | Create a project with at least two required skills and no pledges, then view its details. **Edge case: no pledges.** | Progress shows 0 covered skills and 0%; no required skill is marked covered. |  |  |
| T36 | On a project with required skills, have users pledge every required skill, then view its details and the project list. | Progress shows all required skills covered and 100%; the progress bar is green and each covered skill has the covered style/check mark. |  |  |
| T37 | If a project with no required skills is already available, open its details. **Edge case: zero required skills.** The supported create/edit forms do not allow creating this state. | Progress displays 0 of 0 and 0%; the details view says no specific skills have been listed. |  |  |
| T38 | Use a project owned by a third account; have two different non-owners pledge the same required skill and view its progress. **Edge case: multiple pledges for one skill.** | That skill counts once toward coverage, not once per pledge; the percentage stays within 0–100%. |  |  |

### US7 — Search by skill

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T39 | Search for “Community Garden” in **Projects**. Then search for “mapping water use”, which appears in that project's description. | Each search returns the matching open project, whether the text occurs in its title or description. |  |  |
| T40 | Open **Projects**, choose a skill needed by a seeded open project, and apply the filter. | Every listed project is Open and needs the selected skill. |  |  |
| T41 | Search for text with no matches; then combine a nonmatching search with a skill filter. | Each query shows “No projects found” and lists no nonmatching projects. |  |  |
| T42 | Apply `skillId=2147483647` in the Projects URL. | No projects are listed and “No projects found” is shown; the unknown skill does not broaden the results. |  |  |
| T43 | After a clean demo reset, compare the open-project order for the default sort, **Newest**, **Deadline soon**, and **Most pledges**. | Default/Newest places “Community Garden Watering Plan” before “Student Food Exchange”; Deadline soon reverses them; Most pledges places the garden first. |  |  |
| T44 | Search for `garden`, select Data analysis and **Most pledges**, then submit and refresh. | The URL retains `search`, `skillId` and `sort` values, and the search text, skill and sort controls remain selected after refresh. |  |  |
| T45 | With search, skill and sort filters active, choose **Clear**. | Search is empty, skill returns to All skills, sort returns to Newest, and the URL has no search/skill/sort query parameters. |  |  |

### US8 — My projects and pledges

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T46 | Sign in as Amina and open **My SkillPledge**. Click a project title and **Details**, then return and click **Edit**. | Her projects are listed; the title and **Details** links open that project's details page, and **Edit** opens its edit form. |  |  |
| T47 | Sign in as Leo and open **My SkillPledge**. | The dashboard lists Leo's projects and his pledge to Amina's project; Amina's projects and pledge are not included in Leo's totals. |  |  |
| T48 | On the dashboard, inspect your pledge rows as Amina and Leo. | Each row shows the project, skill and hours, and has a **Withdraw** button for that user's pledge. |  |  |
| T49 | Register and sign in with a fresh account that has no projects or pledges, then open the dashboard. Click the empty-state links. | Totals are zero; the project empty state includes **Post your first project** and opens project creation; the pledge empty state includes **Browse projects** and opens the project list. |  |  |
| T50 | Sign out and request `/Dashboard` directly. | The signed-out request redirects to login; dashboard data is not shown. |  |  |
| T51 | With at least one pledge listed, choose **Withdraw** for your own pledge on **My SkillPledge** and confirm the browser prompt. | The pledge is removed, the response returns to **My SkillPledge**, and the pledge count/hours update with the row gone. |  |  |

## Backlog criteria and gaps

The repository contains no detailed backlog or acceptance-criteria document; the README only names the project. This guide uses the US5–US8 criteria explicitly available in this conversation and code-reading evidence. It does not infer extra criteria from story titles.

- **Missing:** No behavior among the explicitly known US5–US8 criteria is proven missing by the inspected implementation: pledge creation/withdrawal checks, per-project coverage display, skill search/filtering and sorting, and the personal dashboard are present.
- **Partial:** **US6 zero-required-skills state.** The progress helper/view handle a project with no required skills (0% and a “no specific skills” message), but project create/edit reject an empty skill selection, so this state cannot be produced through the supported forms.
- **Unclear:** The seeded projects have future deadlines, so the US4 unchanged-past-deadline edit and US5 deadline-passed pledge cases need an already-expired project to exercise. The controllers implement these paths, but the clean seed does not provide that fixture. Acceptance details beyond the US5–US8 cases stated in this conversation, and detailed US1–US4 criteria, are not available for comparison.
