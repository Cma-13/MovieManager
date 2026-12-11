# Movie Manager

A movie-archive management system built with ASP.NET Core 9 and Entity Framework Core, backed by SQL Server.

## What it does

Movie Manager keeps track of three connected things a film studio would actually need to manage: the **movies** it has produced, the **actors** available to cast, and the **roles** that link a specific actor to a specific film. Rather than one flat spreadsheet, the data is modeled the way a real relational database would — an actor exists once, a movie exists once, and a *role* is what connects them, carrying its own details like the character's name, pay, and screen time.

The app has full create/read/update/delete for all three tables, a dashboard that reports on profit, highest-paid roles, and genre breakdowns across the whole catalogue, and requires a login before any of it is reachable.

## Data model

```
Movies 1 ──< Characters >── 1 Actors
```

`Characters` is the junction table that resolves the many-to-many relationship between films and performers — one movie casts many actors, one actor appears in many movies, and `Characters` is where that overlap is recorded, along with its own data (`CharacterName`, `Pay`, `Screentime`).

The two foreign keys behave differently on purpose:
- Deleting a **movie** cascades to its roles (a role can't exist without the film it's in).
- Deleting an **actor** who is still cast is **refused** with a clear error — their filmography is never silently erased.

**ER diagram:** `docs/er-diagram-chen.drawio` — proper Chen notation (entities as rectangles, the relationship as a diamond, attributes as ellipses). Open it at [app.diagrams.net](https://app.diagrams.net) to view or export. `docs/er-diagram.drawio` shows the same design as the physical table schema instead, and `docs/er-diagram.mermaid` is a text version of that.

## Tech stack

| | |
|---|---|
| Runtime | .NET 9 |
| Web framework | ASP.NET Core MVC (server-rendered Razor views) + a REST API layer |
| Database | SQL Server (LocalDB or Express), via EF Core |
| Schema | Code-first — C# classes define the tables; the included migrations build the schema automatically on first run |
| Auth | ASP.NET Core Identity, cookie-based login |
| Styling | Custom dark "midnight screening room" theme, plain CSS over Bootstrap, plus a little vanilla JS |

## What's inside

| Path | What it is |
|---|---|
| `MovieManager.Web/Models/` | `Movie`, `Actor`, `Character` — the entity classes that become tables |
| `MovieManager.Web/Data/AppDbContext.cs` | EF Core context: tables, relationships, indexes |
| `MovieManager.Web/Migrations/` | Code-first migrations (`InitialCreate`, `UseDecimalForMoney`) |
| `MovieManager.Web/Services/` | All data access and business rules |
| `MovieManager.Web/Controllers/` | MVC controllers — the actual UI |
| `MovieManager.Web/Controllers/Api/` | REST endpoints under `/api/*` |
| `MovieManager.Web/Views/` | The `.cshtml` pages — dashboard, and list/create/edit/delete for each table |
| `MovieManager.Web/wwwroot/css/site.css` | The dark theme |
| `MovieManager.Web/wwwroot/js/site.js` | Active nav link and auto-dismissing success messages |
| `docs/er-diagram-chen.drawio` | ER diagram — proper Chen notation |
| `docs/er-diagram.drawio` | Physical table schema |

---

## Running it

### 1. Prerequisites

- **Visual Studio 2022** (17.12 or newer) with the *ASP.NET and web development* workload, or the **.NET 9 SDK** if you prefer the command line. Check with `dotnet --version` (should print `9.x`).
- **SQL Server**. The easiest option is **LocalDB**, which Visual Studio installs with the *Data storage and processing* workload. SQL Server Express also works.

### 2. Point the app at your database

Open `MovieManager.Web/appsettings.json` and check the connection string:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=moviemanager;Trusted_Connection=True;TrustServerCertificate=True;"
```

- LocalDB: leave it as it is.
- SQL Server Express: use `Server=.\\SQLEXPRESS` instead of `Server=(localdb)\\MSSQLLocalDB`.
- To find out what you have, open *View → SQL Server Object Explorer* in Visual Studio and look under **SQL Server**.

You do **not** create the database yourself, and you do **not** run `Add-Migration` or `Update-Database`. The migrations are already in the project and are applied automatically when the app starts, which creates the `moviemanager` database, all tables and the sample data.

### 3. Run it

Open `MovieManager.sln`, make sure `MovieManager.Web` is the startup project, choose the **https** profile and press **F5**. If Visual Studio asks to trust the ASP.NET Core development certificate, click **Yes**.

The app opens at `https://localhost:7277` and goes straight to the login page. On first run it seeds one ready-to-use account:

**Email:** `admin@moviemanager.local` · **Password:** `Admin@123`

...along with 4 sample movies, 4 actors, and 5 roles, so the dashboard has something to show immediately. Click **Register** on the login page to create your own account instead — 6+ characters is all that's required.

Command line alternative:
```bash
cd MovieManager.Web
dotnet restore
dotnet run
```

### Resetting the database

In Visual Studio open *View → SQL Server Object Explorer*, right-click the `moviemanager` database → **Delete** (tick *Close existing connections*), then run the app again. It recreates everything from the migrations. Do not delete the `Migrations` folder.

### Changing the model

If you change a model class (for example, add a property), generate a new migration in *Tools → NuGet Package Manager → Package Manager Console* (Default project: `MovieManager.Web`):

```powershell
Add-Migration DescribeYourChange
```

Run the app and the migration is applied automatically.

### Optional: Grafana Loki logging

Logs always go to the console. To also send them to Grafana Loki, fill in `LokiUrl`, `LokiUser` and `LokiApiKey` under `Serilog` in `appsettings.json`. Leave them empty to disable it. **Never commit a real API key** — use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) (`dotnet user-secrets set "Serilog:LokiApiKey" "..."`) instead.

### Troubleshooting

| Problem | Fix |
|---|---|
| *A network-related or instance-specific error* when starting | The `Server=` value is wrong, or SQL Server is not installed. See step 2 |
| *There is already an object named 'Movies' in the database* | Delete the `moviemanager` database as described above and run again |
| Build error about target framework | Install the .NET 9 SDK / update Visual Studio |
| Browser says the connection is not private | Click **Yes** when asked to trust the development certificate, or run `dotnet dev-certs https --trust` |
| Can't delete an actor | They are still cast in a movie. Delete their roles first (Roles page), then delete the actor |
