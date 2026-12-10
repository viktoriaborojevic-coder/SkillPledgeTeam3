# SkillPledgeTeam3

## SkillPledge

Students post projects that need skills. Students from other fields back those projects with knowledge and time instead of money.

## Our product goal

Our goal is to help students collaborate across fields by contributing their skills and time.

## Working features

### US1 – Register and log in

Students can register and log in with ASP.NET Core Identity. Email confirmation is not required.

### US2 – Post a project

Signed-in students can post projects with a title, description, future deadline, and one or more requested skills. New projects start with Open status.

### US3 – Browse open projects

Anyone can browse open projects and view each project's details, deadline, requested skills, pledge count, and skills-covered progress.

### US4 – Edit or delete my project

Project owners can edit or delete their own projects. Other users cannot use these owner-only actions.

### US5 – Offer knowledge (pledge)

Signed-in students can pledge 1–200 hours to an open project by choosing one of its requested skills and optionally adding a message. Students can withdraw their own pledges; they cannot pledge to their own projects.

### US6 – Skills covered progress

Project cards and details show how many requested skills have been covered by pledges, the progress percentage, and which skills are covered.

### US7 – Search by skill

The project list can search project titles and descriptions, filter by a requested skill, and sort by newest, soonest deadline, or most pledges.

### US8 – My projects and pledges

The signed-in dashboard lists a student's own projects and pledges, with project and pledge totals, pledged hours, and links to manage them.

## Screens

| Screen | Route |
| --- | --- |
| Home | `GET /` |
| Register | `GET, POST /Identity/Account/Register` |
| Log in | `GET, POST /Identity/Account/Login` |
| Browse projects (search, skill filter, sort) | `GET /Projects?search={text}&skillId={id}&sort={newest\|deadline\|popular}` |
| Project details | `GET /Projects/Details/{id}` |
| Post a project | `GET, POST /Projects/Create` |
| Edit a project | `GET, POST /Projects/Edit/{id}` |
| Delete a project | `GET, POST /Projects/Delete/{id}` |
| Offer a pledge | `GET /Pledges/Create?id={id}`; submit to `POST /Pledges/Create` |
| My SkillPledge dashboard | `GET /Dashboard` |
| Withdraw a pledge | `POST /Pledges/Withdraw` |

## Tech stack

- C# and ASP.NET Core MVC on .NET 10, with Razor views
- Entity Framework Core with SQL Server
- ASP.NET Core Identity for registration and login
- Bootstrap 5 and jQuery validation

## How to run

### Windows (Visual Studio and LocalDB)

1. Open `SkillPledgeTeam3.slnx` in Visual Studio and set `SkillPledgeTeam3` as the startup project.
2. Press **F5**. The checked-in development connection string uses SQL Server LocalDB.
3. Development startup applies database migrations and seeds demo data when the database has no SkillPledge domain data.

### macOS (Docker and .NET user secrets)

1. Start Docker Desktop and run this from the repository root, replacing `[PASSWORD]` with a strong local password:

   ```sh
   docker run --name skillpledge-sql -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=[PASSWORD]" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
   ```

2. Configure the app's local connection string in user secrets. Use the same password as the SQL Server container:

   ```sh
   cd SkillPledgeTeam3
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=SkillPledgeTeam3;User Id=sa;Password=[PASSWORD];Encrypt=True;TrustServerCertificate=True"
   ```

3. Run the app and open [http://localhost:5018](http://localhost:5018):

   ```sh
   dotnet run --launch-profile http
   ```

Development startup applies migrations and seeds the demo data when the database has no SkillPledge domain data. The demo accounts are `amina@skillpledge.local` and `leo@skillpledge.local`; their seeded development password is defined in `SkillPledgeTeam3/Data/DbSeeder.cs` and is shown here as `[PASSWORD]`. Keep real passwords out of the README and source control.

See the [manual testing guide](TESTING.md) for browser test scenarios.

## Team

| Name | University | Country | Role (Product owner, Developer, UX & design, Business & pitch) |
| --- | --- | --- | --- |
| Viktoria Borojević | EFOS – Faculty of Economics and Business in Osijek | Croatia | Team lead |
| Igor Konieczny | University of the National Education Commission, Krakow | Poland | Business & pitch |
| Ruben Poppe | UCLL – UC Leuven-Limburg | Belgium | Product owner |
| Erisa Miftaraj | Hochschule der Medien Stuttgart | Germany | Developer |
| Nina Guffarth | Hochschule der Medien Stuttgart | Germany | UX |
| Mihai-Cezar Viziteu | Bucharest University of Economic Studies | Romania | Developer |

Scrum Master (all teams): Ena Matanović, EFOS

## Backlog

| ID | User story | MoSCoW priority | Sprint |
| --- | --- | --- | --- |
| US1 | Register and log in | Must | S1 |
| US2 | Post a project | Must | S2 |
| US3 | Browse open projects | Must | S1 |
| US4 | Edit or delete my project | Must | S2 |
| US5 | Offer knowledge – pledge | Should | S2 |
| US6 | Skills covered progress | Should | S2 |
| US7 | Search by skill | Could | S3 |
| US8 | My projects and pledges | Could | S3 |

### Won’t have this time

- Money payments
- Chat
- Mobile app
- Ratings

## Next build ideas

- Implement money payments
- Add in-app chat
- Build a mobile app

## Where we used AI

Every change was reviewed by a team member.

-
