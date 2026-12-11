# Movie Manager Web Portal — Project Documentation

**Submitted for:** Assignment 4 — ASP.NET Core with Entity Framework Core
**Stack:** .NET 9 · ASP.NET Core MVC · EF Core 9 · SQL Server · ASP.NET Core Identity

---

## Table of contents

1. [Objective of the project](#1-objective-of-the-project)
2. [Does this fulfil the requirements?](#2-does-this-fulfil-the-requirements)
3. [Technology stack and why each piece was chosen](#3-technology-stack-and-why-each-piece-was-chosen)
4. [Solution structure](#4-solution-structure)
5. [Database design — tables and their purpose](#5-database-design--tables-and-their-purpose)
6. [ER diagram](#6-er-diagram)
7. [Entity Framework Core — how it is used](#7-entity-framework-core--how-it-is-used)
8. [Code-first migrations](#8-code-first-migrations)
9. [CRUD operations](#9-crud-operations)
10. [REST API reference](#10-rest-api-reference)
11. [UI integration and application flow](#11-ui-integration-and-application-flow)
12. [How to run in Visual Studio](#12-how-to-run-in-visual-studio)
13a. [Authentication — why it exists and how it works](#13a-authentication--why-it-exists-and-how-it-works)
13. [Errors found in the original code and how they were fixed](#13-errors-found-in-the-original-code-and-how-they-were-fixed)
14. [Troubleshooting](#14-troubleshooting)
15. [Viva questions you should be ready for](#15-viva-questions-you-should-be-ready-for)

---

## 1. Objective of the project

**Movie Manager Web Portal** is a database-driven web application for managing a film archive. It keeps a record of three connected things: the **films** a studio has produced, the **performers** available to cast, and the **roles** that connect a specific performer to a specific film.

The project's objectives are:

| # | Objective | How it is met |
|---|-----------|---------------|
| 1 | Build a working ASP.NET Core web application | ASP.NET Core 9 MVC project with controllers, views, routing and dependency injection |
| 2 | Use Entity Framework Core as the data-access layer | `AppDbContext` with three `DbSet` properties; all queries use LINQ, no hand-written SQL |
| 3 | Demonstrate the code-first workflow with migrations | Entity classes written first; `dotnet ef migrations add` generates the schema; `dotnet ef database update` applies it |
| 4 | Model a realistic relational schema | Two parent tables and one junction table, with real foreign keys, cascade rules and a unique constraint |
| 5 | Implement complete CRUD on every table | Create, Read, Update and Delete for Movies, Actors and Roles — twice over, once in Razor and once through the REST API |
| 6 | Separate concerns cleanly | Models / DTOs / Services / Controllers / Views are separate layers; controllers never touch the `DbContext` directly |
| 7 | Expose the data through a working UI | Server-rendered Razor MVC screens — dashboard, list/create/edit/delete for every table, styled with a custom dark theme |
| 8 | Provide reporting over related data | A dashboard that aggregates across all three tables — profit ranking, highest-paid roles, genre mix |

**The problem it solves.** A studio's records are naturally relational: the same actor appears in several films, and each film has several actors. Storing this in spreadsheets means the same actor's name is retyped for every film, and a typo creates a duplicate person. A relational database with a junction table stores each actor exactly once and each film exactly once, then records the casting as a link between them. This project demonstrates that design end to end.

---

## 2. Does this fulfil the requirements?

Yes. Here is each requirement mapped to the exact file that satisfies it.

| Requirement asked for | Status | Where it lives |
|---|---|---|
| **.NET sample project** | Done | `MovieManager.Web/` — ASP.NET Core 9 project, opens in Visual Studio via `MovieManager.sln` |
| **EF Core** | Done | `MovieManager.Web/Data/AppDbContext.cs`, package references in `MovieManager.Web.csproj` |
| **Code migration** | Done | `MovieManager.Web/Migrations/` — `20260818103000_InitialCreate.cs` plus the model snapshot |
| **Basic CRUD on a few tables** | Done | 3 tables × full CRUD. Razor: `Controllers/MoviesController.cs`, `ActorController.cs`, `CharacterController.cs`. API: `Controllers/Api/` |
| **Objective of project** | Done | Section 1 of this document |
| **ER diagram** | Done | Section 6; `docs/er-diagram-chen.drawio` (Chen notation), `docs/er-diagram.drawio` (relational schema), `docs/er-diagram.mermaid` |
| **Explanation of tables — purpose and why** | Done | Section 5 of this document |
| **Sample UI integrations** | Done | Razor views in `MovieManager.Web/Views/` — list, create, edit, delete screens for every table, all wired to the live database |
| **Flow of application** | Done | Section 11 of this document |
| **UI integrated, good-looking** | Done | Custom dark "cinema at night" theme in `wwwroot/css/site.css` — applied across every screen and the login/register pages |
| **Fix errors** | Done | Section 13 lists all 18 defects found and the fix applied to each |
| **How to run in Visual Studio** | Done | Section 12 of this document |

> **Note on the original submission.** The zip you provided did **not** contain a `Migrations` folder and did **not** reference `Microsoft.EntityFrameworkCore.Design`. So as submitted it would not have satisfied "code migration". That's now in place. Details in Section 13.

---

## 3. Technology stack and why each piece was chosen

| Layer | Technology | Why |
|---|---|---|
| Runtime | .NET 9 | Current LTS-track runtime; matches the `net9.0` target in the original project |
| Web framework | ASP.NET Core MVC + Web API | MVC serves the Razor screens; the same project also exposes a JSON API under `/api/*`, demonstrating both patterns in one codebase |
| ORM | EF Core 9.0.8 | Lets you write C# classes and get a database, rather than writing SQL by hand. This is what "code-first" means |
| Database | SQL Server (via Microsoft.EntityFrameworkCore.SqlServer) | Microsoft's own first-party EF Core provider, and the natural fit on Windows and Visual Studio. SQL Server LocalDB (installed with Visual Studio) or SQL Server Express is enough — see README.md for setup |
| Authentication | ASP.NET Core Identity, cookie sign-in | Handles password hashing, account lockout after failed attempts, and issuing the session cookie |
| Front end | Razor views (server-rendered HTML) | The UI is generated on the server and sent as plain HTML — no separate build step, no JavaScript framework, nothing to run alongside the app |
| Styling | Plain CSS (`wwwroot/css/site.css`) | A custom dark "midnight screening room" theme layered on top of Bootstrap's grid and components, plus a small `wwwroot/js/site.js` for the active nav link and auto-dismissing success messages — no build tooling required |

### Why `decimal` for money

`Budget`, `Gross`, `Pay` and `NetWorth` are `decimal` in C# and `decimal(18,2)` in SQL Server (set with `HasPrecision(18, 2)` in `AppDbContext`). Binary floating point (`double`) cannot represent values like 0.10 exactly, so adding many of them can drift by a fraction of a cent; `decimal` stores them exactly. `Rating` stays a `double` because it is a score, not money. The switch from `double` was made by the `UseDecimalForMoney` migration, a good example of evolving a schema after the first release.

---

## 4. Solution structure

```
MovieManager/
├── MovieManager.sln              ← open THIS in Visual Studio
├── DOCUMENTATION.md              ← this file
├── README.md                     ← quick start
├── docs/
│   ├── er-diagram-chen.drawio    ← TRUE ER diagram (rectangles/diamonds/ellipses)
│   ├── er-diagram.drawio         ← relational schema (tables + crow's foot)
│   └── er-diagram.mermaid        ← schema as text
│
└── MovieManager.Web/                  ← the entire application: backend + UI
    ├── MovieManager.Web.csproj        ← NuGet packages and build settings
    ├── Program.cs                ← startup: DI, middleware pipeline, routing
    ├── appsettings.json          ← connection string
    │
    ├── Models/                   ← the ENTITY classes → become database tables
    │   ├── Movie.cs
    │   ├── Actor.cs
    │   ├── Character.cs
    │   └── ErrorViewModel.cs
    │
    ├── Data/
    │   ├── AppDbContext.cs       ← the EF Core context; defines tables + relationships
    │   └── DbSeeder.cs           ← inserts sample rows + default login on first run
    │
    ├── Migrations/               ← CODE-FIRST MIGRATIONS live here (generated by Add-Migration)
    │
    ├── Dtos/                     ← the shapes the API sends/receives
    ├── Services/                 ← business logic + all data access
    │   ├── IMovieService.cs / MovieService.cs
    │   ├── IActorService.cs / ActorService.cs
    │   ├── ICharacterService.cs / CharacterService.cs
    │   └── IStatsService.cs / StatsService.cs
    │
    ├── Controllers/              ← MVC controllers (return Razor views)
    │   ├── HomeController.cs
    │   ├── AccountController.cs  ← Login / Register / Logout
    │   ├── MoviesController.cs
    │   ├── ActorController.cs
    │   ├── CharacterController.cs
    │   └── Api/                  ← API controllers (return JSON)
    │       ├── MoviesApiController.cs
    │       ├── ActorsApiController.cs
    │       ├── CharactersApiController.cs
    │       └── StatsApiController.cs
    │
    ├── ViewModels/               ← shapes built specifically for a view
    ├── Views/                    ← Razor pages (.cshtml) — this IS the UI
    │   └── Account/              ← Login.cshtml, Register.cshtml
    └── wwwroot/
        └── css/site.css          ← the dark "cinema at night" theme
```

---

## 5. Database design — tables and their purpose

There are three tables. Two of them describe real-world things that exist independently, and the third describes the *relationship* between them.

### 5.1 `Movies` — the film catalogue

**Purpose:** stores one row per film, with its identity and its commercial performance.

| Column | Type | Null? | Purpose / why it exists |
|---|---|---|---|
| `Id` | INTEGER | No | Primary key, auto-increment. A **surrogate key** — a meaningless number used for identity. We do not use Title as the key because two different films can share a title (e.g. remakes), and titles can be corrected after entry, which would break every reference to them |
| `Title` | TEXT(100) | No | The film's name. Required, because a film with no name is not a usable record. **Indexed** because searching and sorting by title is the most common operation |
| `Rating` | FLOAT | Yes | Critical score, 0–10. Nullable because an unreleased film has no rating yet. Storing `NULL` is honest; storing `0` would be a lie that drags down the average |
| `Budget` | DECIMAL(18,2) | Yes | Production cost in dollars. Nullable because studios do not always disclose it |
| `Gross` | DECIMAL(18,2) | Yes | Box-office earnings. Together with Budget this lets the dashboard compute profit |
| `ReleaseDate` | DATETIME | Yes | Release date. Nullable for films still in production |
| `Genre` | TEXT(50) | No | Category such as Sci-Fi or Action. Required, so the genre report never has an "unknown" bucket |
| `Runtime` | INTEGER | Yes | Length in minutes. Constrained 1–500 to reject typos like `1480` |
| `Summary` | TEXT(1000) | Yes | Plot description. Capped so one long entry cannot bloat the row |

**Why the length limits?** `[StringLength(100)]` does two jobs: it makes EF Core emit a bounded column, and it makes ASP.NET reject an over-long value before it ever reaches the database. Validation at both ends.

**Not a column:** `Profit` is a C# property calculated as `Gross - Budget`. It is marked `entity.Ignore(m => m.Profit)` in `AppDbContext` so EF does not try to create a column for it. Derived values should be computed, not stored — otherwise the stored value goes stale the moment Budget is edited.

---

### 5.2 `Actors` — the performer register

**Purpose:** stores one row per performer, independently of any film they have been in.

| Column | Type | Null? | Purpose / why it exists |
|---|---|---|---|
| `Id` | INTEGER | No | Primary key, auto-increment. Surrogate key again — two performers can share a name |
| `Name` | TEXT(100) | No | Full name. Required and **indexed** for search |
| `DateOfBirth` | TEXT | Yes | Birth date. Nullable because it is not always publicly known |
| `BirthCity` | TEXT(100) | Yes | City of birth |
| `BirthCountry` | TEXT(100) | Yes | Country of birth. Kept separate from city so you can group by country without parsing a combined string |
| `HeightInches` | INTEGER | Yes | Height, constrained 20–100 to catch unit mistakes (someone typing centimetres) |
| `Biography` | TEXT(1000) | Yes | Short career description |
| `Gender` | TEXT(10) | No | Required for casting reports |
| `NetWorth` | DECIMAL(18,2) | Yes | Estimated wealth in dollars |

**Why is this a separate table and not columns on `Movies`?** Because an actor exists whether or not they are currently in a film, and one actor appears in many films. Putting actor details on the Movies table would repeat the same biography for every film they appear in — that is **data redundancy**, and it causes **update anomalies**: correcting a date of birth would require editing every film row that mentions them, and missing one leaves the database contradicting itself. One row per actor means one place to edit.

---

### 5.3 `Characters` — the junction (casting) table

**Purpose:** records that *this actor* played *this character* in *this film*, and what that engagement involved.

| Column | Type | Null? | Purpose / why it exists |
|---|---|---|---|
| `Id` | INTEGER | No | Primary key, auto-increment |
| `MovieId` | INTEGER | No | **Foreign key → `Movies.Id`**. Which film this role is in |
| `ActorId` | INTEGER | No | **Foreign key → `Actors.Id`**. Who played it |
| `CharacterName` | TEXT(100) | No | The character's name in the story, e.g. "Dom Cobb" |
| `Pay` | DECIMAL(18,2) | Yes | Fee for this role. Belongs here, not on `Actors`, because the same actor is paid differently per film |
| `Screentime` | INTEGER | Yes | Minutes on screen. Also per-role, so it belongs here |

#### Why this table is necessary

A movie has many actors, and an actor is in many movies. That is a **many-to-many** relationship. Relational databases cannot store many-to-many directly — you must break it into two one-to-many relationships joined by a middle table:

```
Movies  1 ────< Characters >──── 1  Actors
```

Read it as: one Movie has many Characters; one Actor has many Characters. Each Character row points at exactly one Movie and exactly one Actor.

#### Why it is a full entity and not a plain link table

A bare link table would hold only `MovieId` and `ActorId`. This one also holds `CharacterName`, `Pay` and `Screentime`. Those facts belong to the *combination* of actor and film, not to either one alone — DiCaprio's pay is not a property of DiCaprio, and it is not a property of Inception. It is a property of *DiCaprio in Inception*. A junction table carrying its own data like this is called an **associative entity**.

#### Delete rules, and why they differ

The two foreign keys behave differently on purpose:

| Foreign key | Rule | Reasoning |
|---|---|---|
| `MovieId → Movies.Id` | **CASCADE** | A role cannot exist without the film it appears in. Delete the film, and its cast list is meaningless, so it goes too |
| `ActorId → Actors.Id` | **RESTRICT** | An actor is a person who exists independently. Deleting them must not silently erase their filmography. The database **refuses** the delete while roles remain, forcing you to deal with the history explicitly |

You can see RESTRICT working in the app: try deleting an actor who is cast in something. The API returns **409 Conflict** with a readable message, and the Razor UI's Delete screen shows the blocked roles as a warning instead of a crash.

#### The unique constraint

```csharp
entity.HasIndex(c => new { c.MovieId, c.ActorId, c.CharacterName }).IsUnique();
```

This stops the same actor being recorded twice as the same character in the same film — a duplicate-entry mistake. It still allows an actor to play **two different** characters in one film (a dual role), which does happen in cinema.

---

## 6. ER diagram

Two diagrams are supplied, because they answer two different questions.

| File | Notation | Answers |
|---|---|---|
| `docs/er-diagram-chen.drawio` | **Chen** — rectangles, diamonds, ellipses | *What are the concepts and how do they relate?* This is the design-stage diagram |
| `docs/er-diagram.drawio` | **Relational schema** — tables, crow's foot | *What does the database physically look like?* This is the implementation-stage diagram |

An ER diagram in the strict sense is the Chen one. The table diagram is what the ER diagram *becomes* after mapping.

### 6.1 Chen notation — the shape vocabulary

| Shape | Means | In this project |
|---|---|---|
| **Rectangle** | Entity — a real thing you store rows about | `MOVIE`, `ACTOR` |
| **Double rectangle** | Weak entity — cannot exist without a parent | none |
| **Diamond** | Relationship — the verb joining two entities | `CASTING` |
| **Double diamond** | Identifying relationship (to a weak entity) | none |
| **Ellipse** | Attribute — one property, becomes one column | `Title`, `Name`, `Pay` |
| **Underlined text** | Primary key | `Id` on both entities |
| **Dashed ellipse** | Derived attribute — calculated, never stored | `Profit` |
| **Ellipse with child ellipses** | Composite attribute — splits into parts | `Birthplace` → `BirthCity`, `BirthCountry` |
| **Double ellipse** | Multivalued attribute — needs its own table | none |
| **M / N / 1 on a line** | Cardinality — how many of each side take part | `MOVIE M — CASTING — N ACTOR` |

### 6.2 The Chen diagram

```
    (Id)  (Title)  (Genre)                          (Id)  (Name)  (Gender)
     (Rating) (Budget) (Gross)                     (DateOfBirth) (HeightInches)
    (ReleaseDate) (Runtime)                          (NetWorth) (Biography)
      (Summary)  ⌈Profit⌉ ← dashed, derived              (Birthplace)
          \  |  |  /                                     /        \
           \ | | /                                (BirthCity)  (BirthCountry)
            \|||/                                          \  |  /
       ┌───────────┐         ◇───────────◇         ┌───────────┐
       │   MOVIE   │────M────◇  CASTING  ◇────N────│   ACTOR   │
       └───────────┘         ◇───────────◇         └───────────┘
                              /    |     \
                   (CharacterName) (Pay) (Screentime)
```

**Read it as:** one MOVIE is cast with **many** actors (M), and one ACTOR appears in **many** movies (N). That makes CASTING a **many-to-many** relationship. Because CASTING carries its own attributes — `CharacterName`, `Pay`, `Screentime` — it is more than a plain link; those facts describe the *pairing*, not either entity alone.

### 6.3 Mapping the Chen diagram to tables

These five rules turn the diagram above into the three tables this project actually uses.

| Rule | Applied here |
|---|---|
| **1. Every entity becomes a table** | `MOVIE` → `Movies`, `ACTOR` → `Actors` |
| **2. Every simple attribute becomes a column** | `Title`, `Genre`, `Rating`… become columns of `Movies` |
| **3. A composite attribute becomes its leaf parts** | `Birthplace` is not a column. `BirthCity` and `BirthCountry` are — so you can group by country without parsing a combined string |
| **4. A derived attribute becomes no column at all** | `Profit` is computed in C# as `Gross − Budget`, and `entity.Ignore(m => m.Profit)` stops EF creating a column. A stored copy would go stale the moment `Budget` is edited |
| **5. An M:N relationship becomes its own table** | `CASTING` → the `Characters` table, holding `MovieId` and `ActorId` as foreign keys plus the diamond's own attributes. This is the only way a relational database can represent many-to-many |

Rule 5 is the important one: **the third table is not something extra I invented — it is forced into existence by the M:N relationship.** A relational database can only store a foreign key pointing one way, so a many-to-many must be split into two one-to-many relationships meeting in the middle.

Note that a 1:N relationship would *not* produce a table — it would just put a foreign key on the "many" side. It is specifically the M:N that requires one.

### 6.4 Relational schema (after mapping)

```
┌─────────────────────────────┐                      ┌─────────────────────────────┐
│           MOVIES            │                      │           ACTORS            │
├─────────────────────────────┤                      ├─────────────────────────────┤
│ PK  Id           INTEGER    │                      │ PK  Id           INTEGER    │
│     Title        TEXT(100)  │ NOT NULL, INDEXED    │     Name         TEXT(100)  │ NOT NULL, INDEXED
│     Genre        TEXT(50)   │ NOT NULL             │     Gender       TEXT(10)   │ NOT NULL
│     Rating       FLOAT      │ NULL  (0–10)         │     DateOfBirth  TEXT       │ NULL
│     Budget       DECIMAL    │ NULL                 │     BirthCity    TEXT(100)  │ NULL
│     Gross        DECIMAL    │ NULL                 │     BirthCountry TEXT(100)  │ NULL
│     ReleaseDate  TEXT       │ NULL                 │     HeightInches INTEGER    │ NULL (20–100)
│     Runtime      INTEGER    │ NULL  (1–500)        │     NetWorth     DECIMAL    │ NULL
│     Summary      TEXT(1000) │ NULL                 │     Biography    TEXT(1000) │ NULL
└──────────────┬──────────────┘                      └──────────────┬──────────────┘
               │ 1                                                  │ 1
               │                                                    │
               │  ON DELETE CASCADE                RESTRICT ON DELETE
               │                                                    │
               │ N          ┌─────────────────────────────┐         │ N
               └───────────>│         CHARACTERS          │<────────┘
                            ├─────────────────────────────┤
                            │ PK  Id            INTEGER   │
                            │ FK  MovieId       INTEGER   │ NOT NULL → Movies.Id
                            │ FK  ActorId       INTEGER   │ NOT NULL → Actors.Id
                            │     CharacterName TEXT(100) │ NOT NULL
                            │     Pay           DECIMAL   │ NULL
                            │     Screentime    INTEGER   │ NULL (1–1000)
                            ├─────────────────────────────┤
                            │ UNIQUE (MovieId, ActorId,   │
                            │         CharacterName)      │
                            └─────────────────────────────┘
```

**Cardinality in words:**

- One `Movie` has zero-or-more `Characters` — written **1 : N**
- One `Actor` has zero-or-more `Characters` — written **1 : N**
- Through `Characters`, `Movies` and `Actors` are **M : N** (many-to-many)

**Editable versions:** open `docs/er-diagram-chen.drawio` (Chen notation) or `docs/er-diagram.drawio` (relational schema) at [app.diagrams.net](https://app.diagrams.net), then *File → Export as → PNG/PDF* for your report. `docs/er-diagram.mermaid` is the schema as text, which renders on GitHub and in most Markdown editors.

---

## 7. Entity Framework Core — how it is used

EF Core is an **ORM** (Object-Relational Mapper). It maps C# classes to database tables so you write LINQ instead of SQL.

### 7.1 The DbContext

`Data/AppDbContext.cs` is the bridge between your C# objects and the database.

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();          // → Movies table
    public DbSet<Actor> Actors => Set<Actor>();          // → Actors table
    public DbSet<Character> Characters => Set<Character>(); // → Characters table
}
```

Each `DbSet<T>` becomes a table. The `DbContextOptions` parameter is filled in by dependency injection — that is how the connection string reaches it.

### 7.2 Configuring relationships with Fluent API

Inside `OnModelCreating`, the **Fluent API** describes exactly how tables relate:

```csharp
entity.HasOne(c => c.Movie)              // a Character has one Movie
      .WithMany(m => m.Characters)       // a Movie has many Characters
      .HasForeignKey(c => c.MovieId)     // linked through this column
      .OnDelete(DeleteBehavior.Cascade); // delete the movie → delete its roles
```

You can also configure with **data annotations** (`[Required]`, `[StringLength]`) directly on the model properties, and this project uses both. The difference:

| | Data annotations | Fluent API |
|---|---|---|
| Where | Attributes on the model class | Code in `OnModelCreating` |
| Also used by | ASP.NET model validation (form errors) | Database schema only |
| Can express | Basic rules | Everything, including composite indexes and delete behaviour |

Rule of thumb: annotations for validation the user should see, Fluent API for schema decisions.

### 7.3 Loading related data

By default EF does **not** load navigation properties — otherwise one query could drag in the whole database. To pull related rows, use `Include`:

```csharp
await _context.Characters
    .Include(c => c.Movie)   // JOIN Movies
    .Include(c => c.Actor)   // JOIN Actors
    .ToListAsync();
```

This is **eager loading**, and it is why the Roles screen shows "Inception" and "Leonardo DiCaprio" instead of `1` and `1`. Without `Include`, `c.Movie` would be `null`.

For nested levels, chain `ThenInclude`:

```csharp
.Include(m => m.Characters).ThenInclude(c => c.Actor)
```

### 7.4 `AsNoTracking`

Read-only queries use `.AsNoTracking()`. Normally EF keeps a snapshot of every entity so it can detect changes when you call `SaveChanges`. For a list you are only displaying, that bookkeeping is wasted work. `AsNoTracking` skips it and makes reads noticeably faster.

### 7.5 Dependency injection

`Program.cs` registers everything:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMovieService, MovieService>();
```

`AddScoped` means **one instance per HTTP request**. This matches the `DbContext` lifetime, so every service in a single request shares the same context and the same transaction boundary.

Controllers then ask for what they need through the constructor:

```csharp
public MoviesController(IMovieService movies) => _movies = movies;
```

They never construct a `MovieService` themselves and never see the `DbContext`. That is the point of the interface: the controller depends on a contract, not an implementation, which is what makes it unit-testable.

---

## 8. Code-first migrations

### 8.1 What "code-first" means

There are two directions you can work in:

- **Database-first** — design tables in SQL, then generate C# classes from them.
- **Code-first** — write C# classes, then let EF generate the tables. **This project is code-first.**

A **migration** is a generated C# file describing the schema change as `Up()` (apply) and `Down()` (roll back). Migrations are checked into source control, so every developer's database can be brought to the same shape by running one command.

### 8.2 The migration in this project

The `Migrations/` folder ships with two migrations, both generated for **SQL Server**:

| Migration | What it does |
|---|---|
| `InitialCreate` | Creates `Movies`, `Actors`, `Characters` and the seven ASP.NET Core Identity tables |
| `UseDecimalForMoney` | Changes `Budget`, `Gross`, `Pay` and `NetWorth` from `float` to `decimal(18,2)` |

You do **not** need to run `Add-Migration` to start the app: it applies both automatically on startup (see 8.5). You only run `Add-Migration` when *you* change a model. `InitialCreate` looks like this (SQL Server syntax):

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.CreateTable(
        name: "Movies",
        columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false)
                .Annotation("SqlServer:Identity", "1, 1"),
            Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            // ...
        },
        constraints: table => { table.PrimaryKey("PK_Movies", x => x.Id); });
    // ... Actors, Characters, foreign keys, indexes, plus the seven
    // AspNetUsers / AspNetRoles / ... tables Identity adds automatically
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropTable(name: "Characters");  // child first —
    migrationBuilder.DropTable(name: "Actors");      // you cannot drop a parent
    migrationBuilder.DropTable(name: "Movies");      // while an FK points at it
}
```

Column types such as `nvarchar(100)` and the `SqlServer:Identity` annotation are provider-specific. That is why migrations are generated for one database provider and regenerated, not copy-pasted, if you switch to a different one.

Three files make up a migration:

| File | Role |
|---|---|
| `..._InitialCreate.cs` | The `Up`/`Down` instructions that actually run |
| `..._InitialCreate.Designer.cs` | A snapshot of the model *at that point in history* |
| `AppDbContextModelSnapshot.cs` | A snapshot of the **current** model. EF diffs your entity classes against this to work out what the *next* migration should contain |

### 8.3 Commands

**Package Manager Console** (Visual Studio: *Tools → NuGet Package Manager → Package Manager Console*):

```powershell
Add-Migration InitialCreate     # create a migration from model changes
Update-Database                 # apply pending migrations
Remove-Migration                # delete the most recent, un-applied migration
Update-Database MigrationName   # roll back to a specific migration
Script-Migration                # output the raw SQL instead of running it
```

**.NET CLI** (any terminal, from the folder containing the `.csproj`):

```bash
dotnet tool install --global dotnet-ef     # once per machine
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet ef migrations remove
dotnet ef migrations list
```

### 8.4 The workflow, end to end

1. Change an entity class — say, add `public string? Director { get; set; }` to `Movie`.
2. Run `Add-Migration AddDirectorToMovie`. EF compares `Movie` against `AppDbContextModelSnapshot.cs` and generates a migration containing `AddColumn`.
3. Read the generated file. **Always read it** — this is where you catch an accidental `DropColumn`.
4. Run `Update-Database`. EF checks the `__EFMigrationsHistory` table, sees this migration is not listed, runs its `Up()`, and records it.

### 8.5 Why this project applies migrations automatically

`Program.cs` calls the seeder on startup, which calls:

```csharp
context.Database.Migrate();
```

This applies any pending migration when the app launches, so the `moviemanager` database is created (or brought up to date) on first run with no manual step. Convenient for coursework and demos. **In a real production system you would not do this** — you would run `Update-Database` as a deliberate, reviewed deployment step. Worth saying out loud in a viva.

> `Database.Migrate()` and `Database.EnsureCreated()` are not the same. `EnsureCreated()` builds the schema directly from the model and **ignores migrations entirely** — the two must never be mixed in one project.

---

## 9. CRUD operations

Every table supports all four operations, through both interfaces.

### 9.1 The Razor (MVC) path

| Operation | HTTP | URL | Controller action |
|---|---|---|---|
| **Read** (list) | GET | `/Movies/MovieList` | `MovieList(string? search)` |
| **Read** (one) | GET | `/Movies/Details/5` | `Details(int id)` |
| **Create** (form) | GET | `/Movies/Create` | `Create()` |
| **Create** (save) | POST | `/Movies/Create` | `Create(Movie movie)` |
| **Update** (form) | GET | `/Movies/Edit/5` | `Edit(int id)` |
| **Update** (save) | POST | `/Movies/Edit/5` | `Edit(int id, Movie updated)` |
| **Delete** (confirm) | GET | `/Movies/Delete/5` | `Delete(int id)` |
| **Delete** (execute) | POST | `/Movies/Delete/5` | `DeleteConfirmed(int id)` |

Substitute `Actor`/`ActorList` and `Character`/`CharacterList` for the other two.

**Note the GET/POST split on Delete.** The GET shows a confirmation page; only the POST actually deletes. A GET request must never change data — browsers, crawlers and link prefetchers follow GET links automatically, and the original code deleted rows on GET, meaning a search-engine crawler could have emptied the database.

### 9.2 The Post-Redirect-Get pattern

Every successful POST ends with `RedirectToAction`, not `View`:

```csharp
await _movies.CreateAsync(movie);
TempData["Success"] = $"\"{movie.Title}\" was added.";
return RedirectToAction(nameof(MovieList));
```

Without the redirect, pressing F5 after saving would resubmit the form and create a duplicate. `TempData` survives exactly one redirect, which is what makes the success banner appear on the destination page.

### 9.3 Validation happens twice

```csharp
if (!ModelState.IsValid) return View(movie);
```

`ModelState` is populated from the `[Required]` / `[StringLength]` / `[Range]` attributes on the model. Client-side, jQuery Validation reads the same rules and blocks submission early — that is what `_ValidationScriptsPartial` provides. Server-side validation still runs, because client-side checks can be bypassed by anyone with developer tools open. Never trust the client.

### 9.4 Anti-forgery tokens

Every POST action carries `[ValidateAntiForgeryToken]`, and every Razor `<form>` tag helper automatically renders the matching hidden token. This blocks **CSRF** — a malicious page submitting a form to your app using the logged-in user's cookies. The original code had none.

---

## 10. REST API reference

Base URL when running locally: `http://localhost:5094` (or `https://localhost:7277`).
### Movies

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| GET | `/api/movies` | — | `200` array of movies |
| GET | `/api/movies?search=inception` | — | `200` filtered array |
| GET | `/api/movies/{id}` | — | `200` movie · `404` |
| POST | `/api/movies` | `MovieUpsertDto` | `201` created · `400` validation |
| PUT | `/api/movies/{id}` | `MovieUpsertDto` | `200` updated · `404` |
| DELETE | `/api/movies/{id}` | — | `204` · `404` |

### Actors

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| GET | `/api/actors` | — | `200` array |
| GET | `/api/actors?search=leo` | — | `200` filtered |
| GET | `/api/actors/{id}` | — | `200` · `404` |
| POST | `/api/actors` | `ActorUpsertDto` | `201` · `400` |
| PUT | `/api/actors/{id}` | `ActorUpsertDto` | `200` · `404` |
| DELETE | `/api/actors/{id}` | — | `204` · `404` · **`409` if still cast** |

### Characters (roles)

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| GET | `/api/characters` | — | `200` array with movie + actor names |
| GET | `/api/characters/{id}` | — | `200` · `404` |
| POST | `/api/characters` | `CharacterUpsertDto` | `201` · `400` |
| PUT | `/api/characters/{id}` | `CharacterUpsertDto` | `200` · `404` |
| DELETE | `/api/characters/{id}` | — | `204` · `404` |

### Stats

| Method | Endpoint | Returns |
|---|---|---|
| GET | `/api/stats` | Counts, totals, average rating, top 5 profitable, top 5 losses, top 5 paid roles, genre breakdown |

### Why DTOs and not the entities directly?

If the API returned a `Movie` entity, `System.Text.Json` would serialise `Movie → Characters → Character → Movie → …` and loop forever. DTOs are flat, so there is no cycle. They also let the API expose computed fields (`profit`, `characterCount`) and hide anything internal. Separating the wire format from the storage format means you can change one without breaking the other.

---

## 11. UI integration and application flow

### 11.1 Architecture — one project, both roles

```
                      ┌──────────────────────────────────────┐
                      │   ASP.NET Core (MovieManager.Web)    │
                      │   http://localhost:7277               │
                      │                                        │
  Browser  ─────────► │  MVC Controllers ──► Services ──► EF Core ──► SQL Server
                      │  (Razor views: the UI)                │
                      │                                        │
                      │  API Controllers  ──► Services ──► EF Core ──► SQL Server
                      │  (/api/*)                              │
                      └──────────────────────────────────────┘
```

The Razor controllers and the API controllers both call the **same service layer** (`IMovieService`, `IActorService`, etc.), so business rules are written once. The API exists alongside the UI to demonstrate REST endpoints as a separate concern, but the UI itself — the pages a user actually clicks through — is entirely server-rendered Razor. There is exactly one thing to start, one port to open, one project to explain.

### 11.2 Request flow, step by step

Creating a movie, from click to database and back:

1. Browser requests `GET /Movies/Create`.
2. Routing (`{controller}/{action}/{id?}` in `Program.cs`) maps this to `MoviesController.Create()`.
3. The action returns `View()` → renders `Views/Movies/Create.cshtml` inside `_Layout.cshtml`.
4. Tag helpers (`asp-for`) generate inputs, validation attributes and a hidden anti-forgery token.
5. User submits → `POST /Movies/Create`.
6. **Model binding** maps form fields onto a `Movie` object by name.
7. **Validation** runs the data annotations and fills `ModelState`.
8. If invalid → re-render the view with error messages. If valid → `_movies.CreateAsync(movie)`.
9. `MovieService` calls `_context.Movies.Add(movie)` then `SaveChangesAsync()`. EF generates the `INSERT`.
10. `TempData["Success"]` is set; `RedirectToAction("MovieList")` returns `302`.
11. Browser follows the redirect; the list shows the new row and the success banner.

This is the **Post-Redirect-Get** pattern (also covered in Section 9.2) — it's why refreshing the page after a save never resubmits the form.

### 11.3 Screens

| Route | Screen | What it does |
|---|---|---|
| `/Account/Login` | Login | Sign in; the only page reachable while signed out |
| `/` | Dashboard | Counts, budget/gross/profit totals, best and weakest performers, highest-paid roles, genre mix |
| `/Movies/MovieList` | Movies | List with search, Create/Edit/Delete for each row |
| `/Actor/ActorList` | Actors | List with search, delete guarded by the RESTRICT rule (Section 5.3) |
| `/Character/CharacterList` | Roles | Junction records with movie and actor **dropdowns** rather than raw ID entry |

### 11.4 Notes on the interface design

- **Dropdowns, never raw IDs.** The original form asked the user to type `MovieID` and `ActorID` as numbers. Nobody knows that Inception is `1`. The role form uses `SelectList` dropdowns populated from the related tables instead.
- **Destructive actions are explicit.** Delete always shows a confirmation page naming the record and its consequences (e.g. how many roles will cascade with it) before anything is removed.
- **Dark theme throughout.** `wwwroot/css/site.css` overrides Bootstrap's default light palette with a custom "cinema at night" theme — same colours, fonts and the animated marquee-bulb header on every page including Login and Register.
- **Server-side validation is the real guard.** Client-side jQuery Validation gives instant feedback, but `ModelState.IsValid` is checked again on the server, since a client check can always be bypassed.

---

## 12. How to run in Visual Studio

### 12.1 What to install first

| Requirement | Notes |
|---|---|
| **Visual Studio 2022** (17.12 or newer) | Community edition is free. During install tick the **ASP.NET and web development** workload |
| **.NET 9 SDK** | Usually included with the workload above. Check with `dotnet --version` — it should print `9.x` |

**SQL Server must be available** before you start. SQL Server **LocalDB** is installed with Visual Studio's *ASP.NET and web development* / *Data storage and processing* workloads; SQL Server Express also works. See README.md's "First-time database setup".

### 12.2 Run the app

1. **Open the solution.** Double-click `MovieManager.sln`. In Visual Studio: *File → Open → Project/Solution* → select `MovieManager.sln`.
2. **Restore packages.** Visual Studio does this automatically. If it does not, right-click the solution in Solution Explorer → **Restore NuGet Packages**. You need an internet connection the first time.
3. **Check the startup project.** `MovieManager.Web` should be bold in Solution Explorer. If not, right-click it → **Set as Startup Project**.
4. **Check the connection string.** Open `MovieManager.Web/appsettings.json`. The default targets LocalDB (`Server=(localdb)\\MSSQLLocalDB`). If you use SQL Server Express, change it to `Server=.\\SQLEXPRESS`. You do **not** create the database yourself and you do **not** run `Add-Migration` — the migrations already exist and are applied automatically on startup, which creates the `moviemanager` database, the three data tables and the seven Identity tables.
5. **Press F5** (or click the green ▶ **https** button).
6. Visual Studio builds, launches, and opens `https://localhost:7277`, landing on the Login page.
   - On first run you may be asked to trust the **IIS Express / ASP.NET Core development certificate** — click **Yes**. This is a local self-signed certificate; it is expected.
7. **Log in.** The seeder automatically creates one ready-to-use account on first run: `admin@moviemanager.local` / `Admin@123`. It also inserts 4 movies, 4 actors and 5 roles, so the dashboard has data immediately.

### 12.3 Resetting the database and the code-first workflow (useful in a viva)

**To start again from an empty database:** in *View → SQL Server Object Explorer*, right-click the `moviemanager` database → **Delete** (tick *Close existing connections*), then press F5. The app recreates everything and re-seeds the sample data.

**To show the full code-first cycle after changing a model** (for example, adding a `Director` property to `Movie`):

1. In Visual Studio: *Tools → NuGet Package Manager → **Package Manager Console***.
2. Set **Default project** to `MovieManager.Web`.
3. Run:

```powershell
Add-Migration AddDirectorToMovie
```

Open the newly generated file under `Migrations/` and show the `AddColumn` call. Pressing F5 applies it (or run `Update-Database` yourself).

### 12.4 Running from the command line instead

```bash
cd MovieManager/MovieManager.Web
dotnet restore
dotnet run
```

---

## 13. Errors found in the original code and how they were fixed

Eighteen issues, grouped by severity.

### Blocking — the requirement could not be met as submitted

| # | Problem | Effect | Fix |
|---|---|---|---|
| 1 | **No `Migrations` folder**, although `app.db` contained an `__EFMigrationsHistory` table listing two applied migrations (`20250822040114_Init`, `20250824022940_UpdateCharacterModel`) | The migration files had been deleted. On a fresh clone, `Update-Database` does nothing and the schema cannot be rebuilt. The "code migration" requirement was unmet | Fresh `InitialCreate` migration written, with Designer and model-snapshot files |
| 2 | **`Microsoft.EntityFrameworkCore.Design` was not referenced** | `Add-Migration` fails with *"Your startup project doesn't reference Microsoft.EntityFrameworkCore.Design"*. You could not create a migration at all | Added to `MovieManager.Web.csproj` with `PrivateAssets="all"` |
| 3 | **`Character` had no navigation properties.** `MovieID` and `ActorID` were plain `int`s | EF Core created **no foreign keys** — confirmed in the shipped `app.db`, where `Characters` has zero FK constraints. Nothing stopped a role pointing at movie `9999`. `Include()` was impossible, and the ER diagram had no real relationships | Added `Movie` and `Actor` navigation properties plus explicit Fluent API configuration with FKs, delete behaviours and a unique index |
| 4 | **No API layer** | The project had no REST endpoints, only Razor views — no way to demonstrate an API alongside the MVC pattern | Added four API controllers under `Controllers/Api/`, with DTOs, testable via any HTTP client (Postman, curl) |
| 5 | **`MovieManager.slnx` pointed at a non-existent project**, `MovieManager_Web_Portal.Models/MovieManager_Web_Portal.Models.csproj` | The solution failed to load | Replaced both `.slnx` files with one valid `MovieManager.sln` |

### Runtime errors

| # | Problem | Effect | Fix |
|---|---|---|---|
| 6 | `MoviesController.Dashboard()` returned `View()`, but `Views/Movies/Dashboard.cshtml` did not exist | Navigating there threw `InvalidOperationException: The view 'Dashboard' was not found` | Removed the duplicate action; the dashboard lives on `HomeController.Index` |
| 7 | `_Layout.cshtml` referenced `~/Assignment_4.styles.css`, but the assembly was named `MovieManager_Web_Portal` | The scoped-CSS bundle is emitted as `<AssemblyName>.styles.css`, so this 404'd on every page | Project renamed throughout to `MovieManager.Web`; the layout now references `~/MovieManager.Web.styles.css`, matching `<AssemblyName>` |
| 8 | Broken navbar markup — `<li class="nav-item"></li>` closed immediately, then an `<a>` sat outside any `<li>`, followed by a stray `</li>`. Repeated three times | Invalid HTML; nav links rendered outside the list and styled incorrectly | Rewrote the `<ul>` with correctly nested items |

### Security

| # | Problem | Effect | Fix |
|---|---|---|---|
| 9 | **`Delete` was `[HttpGet]`** on all three controllers | A GET must never mutate data. Any crawler, prefetcher or `<img src>` pointing at `/Movies/Delete/1` would delete records. Trivially exploitable via CSRF | Split into `[HttpGet] Delete` (confirmation page) and `[HttpPost] DeleteConfirmed` |
| 10 | **No `[ValidateAntiForgeryToken]` anywhere** | Every POST was open to cross-site request forgery | Added to all POST actions |

### Correctness and data integrity

| # | Problem | Effect | Fix |
|---|---|---|---|
| 11 | `IMovieService` / `MovieService` were never registered in `Program.cs` | Dead code. Any controller injecting `IMovieService` would throw at startup | Registered all four services with `AddScoped` and routed all data access through them |
| 12 | Two `AppDbContext.cs` files (`Data/` and `Models/`) | The `Models/` copy was entirely commented out — confusing, and would have been a duplicate-class error if uncommented | Deleted; one context under `Data/` |
| 13 | Character create/edit forms asked users to type `MovieID` and `ActorID` as raw numbers | Unusable, and nothing validated that the ID existed | Replaced with `SelectList` dropdowns of titles and names |
| 14 | `movielist.cshtml` used `colspan="9"` on a 10-column table | The "no movies found" row spanned the wrong width | Corrected, and the `@model` directive moved to the top of the file |
| 15 | `create.cshtml` marked every input `required`, including `Summary`, which the model allows to be null | Users could not save a movie without a summary, contradicting the model | Removed the stray attributes; validation now comes from the data annotations alone |
| 16 | All actions were synchronous (`_context.Movies.ToList()`) | Blocks a thread per request; will not scale | Converted to `async`/`await` with `ToListAsync`, `FindAsync`, `SaveChangesAsync` |

### Configuration

| # | Problem | Effect | Fix |
|---|---|---|---|
| 17 | Project targeted `net9.0` but referenced EF Core **8.0.0** packages, while `app.db` was created by EF **9.0.8** | Version skew between the tooling and the runtime | Aligned everything on `9.0.8` |
| 18 | Both `EntityFrameworkCore.SqlServer` and `.Sqlite` were referenced, though only SQLite was used | Unnecessary dependency; ambiguity about the intended provider | Replaced with a single provider, `Microsoft.EntityFrameworkCore.SqlServer` |

---

## 13a. Authentication — why it exists and how it works

The original app had no login: any visitor with the URL had full read/write access to every table. That is fine for a private demo, but the assignment now requires the dashboard to be behind a login, so this section explains what was added and why.

### The mechanism, not just "we added login"

Three pieces make this work together:

1. **ASP.NET Core Identity** — a library that stores user accounts (hashed passwords, never plain text) and knows how to check a login attempt against them. Its tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, and four others) live in the same SQL Server database as `Movies`/`Actors`/`Characters`, because `AppDbContext` now inherits `IdentityDbContext<IdentityUser>` instead of plain `DbContext`.
2. **A cookie** — when login succeeds, the server sets an encrypted cookie in the browser. Every later request automatically carries that cookie, so the server can tell who is asking without the password being sent again.
3. **A global `[Authorize]` filter**, registered once in `Program.cs`:
   ```csharp
   builder.Services.AddControllersWithViews(options =>
   {
       var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
       options.Filters.Add(new AuthorizeFilter(policy));
   });
   ```
   This is the important design decision. Instead of adding `[Authorize]` to each controller one at a time (easy to forget one), **every controller and action requires login by default**, and only the few pages that must be reachable while signed out — `AccountController` (Login/Register), and `HomeController.Error` — are marked `[AllowAnonymous]` to opt back out. A new controller added later is automatically protected without anyone remembering to add anything.

### What actually stops the dashboard from loading

When a signed-out browser requests `/` (the dashboard), the pipeline does this, in order:

```
Request arrives → UseAuthentication (reads the cookie — none present)
                 → UseAuthorization (global filter requires a user — fails)
                 → cookie middleware's OnRedirectToLogin fires
                 → 302 redirect to /Account/Login
```

That redirect target is configured in `Program.cs`:
```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    ...
});
```

This is why the middleware **order** in `Program.cs` matters — `UseAuthentication()` must run before `UseAuthorization()`. Authentication figures out *who* is asking (reads the cookie); authorization then decides whether *that person* is allowed here. Swap the two lines and login silently breaks, because authorization would run before anyone has been identified.

### Login goes through Identity's SignInManager

`Controllers/AccountController.cs` handles Login/Register/Logout for the UI (`Views/Account/Login.cshtml`, `Register.cshtml`), calling `SignInManager<IdentityUser>` to check the password and set the auth cookie. There's also a JSON equivalent, `Controllers/Api/AccountApiController.cs` (`/api/account/login`, `/register`, `/me`, `/logout`), kept so the same login flow is testable from a tool like Postman alongside the rest of the API — both routes into the same `SignInManager`, so authenticating through either one is honoured everywhere in the app.

### The default account

`Data/DbSeeder.cs` creates one account automatically the first time the app runs against an empty database:

```
Email:    admin@moviemanager.local
Password: Admin@123
```

This exists so the app is usable immediately after setup without forcing a sign-up first. Anyone can also register their own account from the Login page — `AccountController.Register` / `AccountApiController.Register` both call `UserManager.CreateAsync`, which hashes the password before it ever touches the database.

### Password rules, and why they are relaxed here

```csharp
options.Password.RequireDigit = false;
options.Password.RequireUppercase = false;
options.Password.RequireNonAlphanumeric = false;
options.Password.RequiredLength = 6;
```

Identity's defaults require a digit, an uppercase letter, and a symbol. Those are sensible for a real product; for a coursework demo they mostly get in the way of testing. This is a deliberate, documented trade-off — say so if asked in a viva, rather than presenting it as an oversight.

## 14. Troubleshooting

**"Your startup project doesn't reference Microsoft.EntityFrameworkCore.Design"**
The Design package is missing or the wrong project is selected. Confirm the reference is in `MovieManager.Web.csproj`, and set **Default project** to `MovieManager.Web` in the Package Manager Console.

**"No DbContext was found" / "Unable to create an object of type 'AppDbContext'"**
You are running the command from the wrong folder. Use the folder containing `MovieManager.Web.csproj`, or pass `--project MovieManager.Web`.

**"The model backing the context has changed" / "Pending model changes"**
Your entity classes no longer match `AppDbContextModelSnapshot.cs`. Create a new migration:

```powershell
Add-Migration DescribeYourChange
Update-Database
```

**Migrations are in a confusing state and you just want a clean slate**
Safe here because the data is only sample data:

1. Delete the `moviemanager` database (SQL Server Object Explorer → right-click → Delete).
2. Make sure `MovieManager.Web/Migrations` still contains `InitialCreate`, `UseDecimalForMoney` and the model snapshot. Do not delete them.
3. Press F5. The app recreates the database from the migrations.
4. The seeder refills the sample data automatically.

**"The ... statement conflicted with the FOREIGN KEY constraint"**
SQL Server's protection for related data. You tried to insert a role referencing a movie or actor that does not exist, or to delete an actor who is still cast. The app normally catches the second case and shows "... is still cast in N role(s). Remove those roles first." If you see the raw SQL error, a request bypassed the app's checks. Correct behaviour — the integrity protection is working.

**"That actor is already cast as ... in this movie."**
The same actor cannot be cast as the same character name in the same movie twice (a unique index on `MovieId + ActorId + CharacterName`). Change the character name or edit the existing role instead.

**"There is already an object named 'Movies' in the database"**
The database has tables from a previous attempt that don't match the migration history. Delete the `moviemanager` database (SQL Server Object Explorer → right-click → Delete, or `DROP DATABASE moviemanager;` in SSMS) and press F5 to recreate it cleanly.

**"A network-related or instance-specific error ... SQL Server"**
The server name in `appsettings.json` is wrong or SQL Server is not installed. Check *View → SQL Server Object Explorer* to see which instance you have, and match `Server=` to it (`(localdb)\\MSSQLLocalDB` or `.\\SQLEXPRESS`).

**Port already in use**
Change the ports in `MovieManager.Web/Properties/launchSettings.json`.

**Switching to a different database later**

1. Replace the `Microsoft.EntityFrameworkCore.SqlServer` package with the provider for the new database (for example `Npgsql.EntityFrameworkCore.PostgreSQL`).
2. Update `DefaultConnection` in `appsettings.json` and the `UseSqlServer(...)` call in `Program.cs`.
3. Delete the `Migrations` folder — provider-specific column types are baked into migrations — and regenerate with `Add-Migration InitialCreate`.

---

## 15. Viva questions you should be ready for

**What is Entity Framework Core?**
An object-relational mapper. It maps C# classes to database tables so you query with LINQ instead of SQL, and it tracks changes to objects so it can generate the right `INSERT` / `UPDATE` / `DELETE`.

**Code-first vs database-first?**
Code-first starts with C# classes and generates the schema through migrations — used here. Database-first starts with an existing database and scaffolds classes from it. Code-first suits new projects and keeps schema history in source control.

**What is a migration?**
A generated C# file describing a schema change, with `Up()` to apply it and `Down()` to reverse it. EF records applied migrations in the `__EFMigrationsHistory` table so it knows what still needs running.

**Why is there a `Characters` table?**
Movies and Actors are many-to-many, which relational databases cannot store directly. `Characters` is the junction table that splits it into two one-to-many relationships. It also carries data belonging to the pairing — `Pay` and `Screentime` — which makes it an associative entity rather than a plain link table.

**Why does deleting a movie cascade but deleting an actor does not?**
A role cannot exist without its film, so cascading is correct there. An actor exists independently of any film, so deleting one must not silently erase their filmography. RESTRICT forces the user to handle those records deliberately.

**What does `Include()` do?**
Eager-loads a navigation property with a JOIN. EF does not load related data by default, so without `Include`, `character.Movie` would be `null`.

**What is dependency injection and where is it used?**
Objects receive their dependencies from outside rather than constructing them. `Program.cs` registers `IMovieService → MovieService`; controllers declare `IMovieService` in their constructor and the framework supplies it. This decouples the controller from the implementation and makes it testable with a fake service.

**What is `AddScoped` and why not `AddSingleton`?**
`AddScoped` gives one instance per HTTP request, matching the `DbContext` lifetime. `DbContext` is not thread-safe and holds a change-tracking cache, so a singleton would leak state between concurrent users and eventually corrupt data.

**Why DTOs instead of returning entities from the API?**
Serialising an entity with navigation properties creates an infinite loop (`Movie → Characters → Movie → …`). DTOs are flat, expose computed fields like `profit`, hide internal ones, and let the wire format change independently of the storage format.

**Where does validation happen?**
Three places. Data annotations on the model, checked server-side via `ModelState.IsValid`. jQuery Validation reads the same rules client-side for instant feedback. And the database enforces `NOT NULL`, foreign keys and the unique index as a final guarantee. Client-side validation alone is never sufficient — it is bypassable.

**Why was `[HttpGet] Delete` a problem?**
GET is defined as a safe method. Browsers, crawlers and prefetchers follow GET links automatically, so a crawler could have deleted every record. Deletions must be POST, protected by an anti-forgery token.
