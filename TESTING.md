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

### US5 — Offer knowledge (pledge)

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T19 | Sign in as Leo, open Amina’s “Community Garden Watering Plan”, choose a skill it needs, enter 5 hours and submit. | The pledge is saved and appears on the project details page with the selected skill and hours. |  |  |
| T20 | On an eligible project, submit a pledge with 0 hours. | The pledge is rejected and the 1–200 hour validation is shown. |  |  |
| T21 | On an eligible project, submit a pledge with 201 hours. | The pledge is rejected and the 1–200 hour validation is shown. |  |  |
| T22 | Submit a pledge without choosing a skill, or tamper with the request to use a skill the project does not need. | The pledge is rejected; no pledge with a missing or unneeded skill is saved. |  |  |
| T23 | As a project owner, open `/Pledges/Create?id=<your-project-id>`; then as Amina open `/Pledges/Create?id=<Accessible-Campus-Navigation-id>`. | Neither pledge can be submitted; the page explains that pledging to your own project or a non-open project is not allowed. |  |  |
| T24 | Sign in as a user who has already pledged a skill to a project and submit the same skill again; then sign out and try the pledge page. | The duplicate is rejected; the signed-out user is redirected to login. |  |  |
| T25 | For an Open project whose deadline has passed, use an authenticated browser session to POST directly to `/Pledges/Create` with that project ID, one of its required skills, valid hours, and a valid antiforgery token. | The submission is rejected with the deadline-passed message; no pledge is saved. |  |  |
| T26 | As the pledge owner, note your pledge ID. Sign in as another user and POST to `/Pledges/Withdraw` using that ID and a valid antiforgery token. | The request is forbidden and the pledge remains. |  |  |
| T27 | On the dashboard or project details, choose **Withdraw** for your own pledge and cancel the browser confirmation. | The pledge remains on the dashboard and project details. |  |  |
| T28 | Repeat the withdrawal and confirm it. | The pledge is removed and the dashboard pledge count and pledged hours update. |  |  |
| T29 | Using the browser's network/devtools controls, submit a withdrawal POST for your own pledge without its antiforgery token. | The request is rejected and the pledge remains. |  |  |

### US6 — Skills covered progress

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T30 | After a clean demo reset, view “Community Garden Watering Plan” details and the open-project list. | Its seeded Data analysis pledge is reflected as 1 of 3 skills covered and as a covered skill; the same progress is visible in both places. |  |  |
| T31 | Create a project with at least two required skills and no pledges, then view its details. **Edge case: no pledges.** | Progress shows 0 covered skills and 0%; no required skill is marked covered. |  |  |
| T32 | On a project with required skills, have users pledge every required skill, then view its details and the project list. | Progress shows all required skills covered and 100%; the progress bar is green and each covered skill has the covered style/check mark. |  |  |
| T33 | If a project with no required skills is already available, open its details. **Edge case: zero required skills.** The supported create/edit forms do not allow creating this state. | Progress displays 0 of 0 and 0%; the details view says no specific skills have been listed. |  |  |
| T34 | Use a project owned by a third account; have two different non-owners pledge the same required skill and view its progress. **Edge case: multiple pledges for one skill.** | That skill counts once toward coverage, not once per pledge; the percentage stays within 0–100%. |  |  |

### US7 — Search by skill

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T35 | Search for “Community Garden” in **Projects**. Then search for “mapping water use”, which appears in that project's description. | Each search returns the matching open project, whether the text occurs in its title or description. |  |  |
| T36 | Open **Projects**, choose a skill needed by a seeded open project, and apply the filter. | Every listed project is Open and needs the selected skill. |  |  |
| T37 | Search for text with no matches; then combine a nonmatching search with a skill filter. | Each query shows “No projects found” and lists no nonmatching projects. |  |  |
| T38 | Apply `skillId=2147483647` in the Projects URL. | No projects are listed and “No projects found” is shown; the unknown skill does not broaden the results. |  |  |
| T39 | After a clean demo reset, compare the open-project order for the default sort, **Newest**, **Deadline soon**, and **Most pledges**. | Default/Newest places “Community Garden Watering Plan” before “Student Food Exchange”; Deadline soon reverses them; Most pledges places the garden first. |  |  |
| T40 | Search for `garden`, select Data analysis and **Most pledges**, then submit and refresh. | The URL retains `search`, `skillId` and `sort` values, and the search text, skill and sort controls remain selected after refresh. |  |  |
| T41 | With search, skill and sort filters active, choose **Clear**. | Search is empty, skill returns to All skills, sort returns to Newest, and the URL has no search/skill/sort query parameters. |  |  |

### US8 — My projects and pledges

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T42 | Sign in as Amina and open **My SkillPledge**. | The dashboard lists her projects and her pledge to Leo’s project, with project, pledge and pledged-hour totals for her account only. |  |  |
| T43 | Sign in as Leo and open **My SkillPledge**. | The dashboard lists Leo’s projects and his pledge to Amina’s project; Amina’s projects and pledge are not included in Leo’s totals. |  |  |
| T44 | Register and sign in with a fresh account that has no projects or pledges, then open the dashboard. | The totals are zero and the empty-state messages for projects and pledges are shown. |  |  |
| T45 | Sign out and request `/Dashboard` directly. | The signed-out request redirects to login; dashboard data is not shown. |  |  |

## Backlog criteria and gaps

The repository contains no detailed backlog or acceptance-criteria document; the README only names the project. This revision uses the US5–US8 criteria explicitly available in this conversation and code-reading evidence. It does not infer extra criteria from story titles.

- **Missing:** No behavior among the explicitly known US5–US8 criteria is proven missing by the inspected implementation: pledge creation/withdrawal checks, per-project coverage display, skill search/filtering and sorting, and the personal dashboard are present.
- **Partial:** **US6 zero-required-skills state.** The progress helper/view handle a project with no required skills (0% and a “no specific skills” message), but project create/edit reject an empty skill selection, so this state cannot be produced through the supported forms.
- **Unclear:** The seeded projects have future deadlines, so a deadline-passed direct pledge rejection has no clean-seed browser fixture; `PledgesController` checks it, but that path still needs an already-expired Open project to exercise. Additional acceptance details beyond the US5–US8 cases stated in this conversation are not available for comparison. US1–US4 are documented from the earlier task's supplied titles and inspected behavior, not a repository backlog.
