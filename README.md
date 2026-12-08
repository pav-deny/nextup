# NextUp

What's next at a glance - organize upcoming events and task so you can manage your time and always know what's up next.

![.NET Version](https://img.shields.io/badge/.NET-8.0-purple)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8.0-blue)
![License](https://img.shields.io/badge/license-MIT-green)

# 📋 Table of contents
- [About the project](#%E2%84%B9%EF%B8%8Fabout-the-project)
- [Features](#-features)
- [Tech stack](#%EF%B8%8F-tech-stack)
- [Data model](#-data-model)
- [Project structure](#-project-structure)
- [Architecture and design decisions](#-architecture-and-design-decisions)
- [Validation and security](#-validation-and-security)
- [Seeding](#-seeding)
- [Setup](#%EF%B8%8F-setup)
- [Tests](#-tests)
- [Future plans (Roadmap)](#-future-plans-roadmap)
- [License](#%EF%B8%8F-license)
- [Contacts](#-contacts)

# ℹ️About the project

NextUp is a personal planner built with ASP.NET Core MVC. It started as the final project for the `ASP.NET Fundamentals` course at `SoftUni` and was extended into the final project for the `ASP.NET Advanced` course. It is currently in a local self-hosted state.

NextUp lets every user track upcoming tasks and a quick to-do list, organize them by categories and tags, and see everything on a dashboard that counts down to the next task. Each user only sees their own data. An administrator has a separate area with overall statistics.

# 🚀 Features
- Registration, login and logout with ASP.NET Core Identity, with the roles `User` and `Administrator`
- **Tasks**: title, notes, due date and time, category and tags. Search, filter by category, tag and due date (Upcoming, Past, All) and pagination
- **To-dos**: quick checklist items in a category. Filter by Open, Done and All, and mark done with one click
- **Categories** and **Tags**: created per user. Tags belong to a category. Duplicate names are rejected
- **Global** category (seeded) that cannot be modified or removed and can be used by everyone
- Deleting a category also deletes its tasks, to-dos and tags
- **Dashboard** for signed-in users: countdown to the next task, weekly strip, completion donut and workload per category
- **Landing page** for visitors
- **Admin Area** (`/Admin`, administrators only): totals for users, tasks, to-dos, categories and tags, and the most active users
- Light and dark theme
- Custom 404 and 500 pages

# 🛠️ Tech stack

| Technology | Version | Purpose |
| ------------ | ---------- | --------- |
| `ASP.NET Core MVC` | 8.0 | Web framework |
| `ASP.NET Core Identity` | 8.0 | Users, roles and authentication |
| `Entity Framework Core` | 8.0 | ORM / Database access |
| `SQL Server` | - | Database |
| `Bootstrap` | 5.3 | Front-end styling (plus custom CSS) |
| `Razor Views` | - | Server-side HTML rendering |
| `NUnit` | - | Unit tests |
| `EF Core InMemory` | 8.0 | Test database |
| `Coverlet` and `ReportGenerator` | - | Test coverage |

# 📊 Data model

| Entity | Purpose |
| ---- | ---|
| `ApplicationUser` | The user account (extends Identity's user) |
| `Category` | Contains the categories created by the user and seeded from the server (like Global) |
| `Tag` | Contains the tags created by the user. Each tag belongs to a category |
| `TaskItem` | Contains the tasks created by the user |
| `TaskTag` | Contains a many-to-many join between `Tag` and `TaskItem` |
| `ToDo` | Contains the to-do items created by the user |

# 📂 Project structure

```

NextUp/
│
├── NextUp/                  # The web application
│   ├── Areas/Admin/         # Admin area (controllers, services, views)
│   ├── Common/              # Classes that hold constant values
│   ├── Controllers/         # MVC Controllers
│   ├── Models/              # Database Models
│   ├── Views/               # Razor Views (.cshtml)
│   ├── ViewModels/          # ViewModels, one set per page
│   ├── Data/                # DbContext and the identity seeder
│   ├── Migrations/          # Migrations
│   ├── Services/            # Business logic / service layer
│   ├── wwwroot/             # Static files (CSS, JS, images)
│   ├── appsettings.json     # App configuration
│   └── Program.cs           # Entry point for app and setup
│
└── NextUp.Tests/            # Unit tests for the services

```

# 🧱 Architecture and design decisions

The application is split into layers:

- **Models and Data**: the entities and `ApplicationDbContext` (relationships, delete behavior, seeded Global category)
- **Services**: all business logic, behind interfaces (`ITaskService`, `IToDoService`, `ICategoryService`, `ITagService`, `IDashboardService` and the admin service), registered with the built-in dependency injection
- **Controllers**: kept thin. They validate input, call a service and return a view. A base controller provides `[Authorize]` and the current user id
- **ViewModels**: every page has its own view models. Entities are never sent to views
- **Views**: Razor views with a shared layout, partials and sections
- **Areas/Admin**: the administration part, protected by the `Administrator` role

Design decisions:
- Every query is filtered by the current user's id, so a user can never read or change someone else's data. The ownership checks are in the services
- Ids posted from forms (category and tags) are checked against the user's own data, to prevent parameter tampering. A task can only use tags from its own category or the Global category
- Deleting a category cascades in service code instead of in the database, because SQL Server does not allow several cascade paths to the same table
- Lists count totals before filtering and paging, so counters always show the real numbers

# 🔒 Validation and security

- Client-side and server-side validation (data annotations plus custom checks such as duplicate names)
- `[ValidateAntiForgeryToken]` on every POST action (CSRF protection)
- Razor encodes all output by default, so special characters and tags like `<script>` are escaped. No raw HTML is rendered
- Entity Framework Core uses parameterized queries, so there is no SQL injection
- Role-based authorization for the Admin Area and ownership checks on every read and write

# 🌱 Seeding

On startup the app creates the roles `User` and `Administrator` and two accounts (see the Setup section). The Global category is seeded by the migration. The demo account comes with sample categories, tags, tasks and to-dos so the app can be explored right away.

# ⚙️ Setup 

### Requirements
- .Net 8.0 SDK (or any higher)
- SQL Server (SQL Server Express)
- EF Core tools

### Setup process
*done in terminal/command prompt in Windows*

1. Clone the repository and open the web project directory
```
git clone https://github.com/pav-deny/nextup.git
cd nextup/NextUp
```

2. Check the connection string in `appsettings.json`

It's currently setup to be a locally run DB with a trusted connection

```
Server=.\SQLEXPRESS;Database=Nextup;Trusted_Connection=True;TrustServerCertificate=True;
```

3. Install the EF Core tools (if not installed)

Check using:

```
dotnet ef --version
```

if dotnet ef isn't found run:

```
dotnet tool install --global dotnet-ef
```

4. Restore the packages and update the database
(the roles and accounts are created automatically the first time the app starts)

```
dotnet restore
dotnet ef database update
```

5. Run the app
```
dotnet run
```

*If you don't see an https:// port after running, stop (Ctrl + C) and run:* 
```
dotnet run --launch-profile https
```

6. Open the prompted port

Examples:
```
http://localhost:5214
https://localhost:7171
```

### Demo accounts

| Role | Username | Password |
| ---- | -------- | -------- |
| Administrator | admin | Admin123 |
| User (with sample data) | demo | Demo2026 |

The accounts are configured in `appsettings.json` under `AdminAccount` and `DemoAccount`. The administrator can open the Admin Area from the account menu.

### Environment variables
None. The default connection uses Windows authentication

# 🧪 Tests

Unit tests are in the `NextUp.Tests` project (NUnit with the EF Core InMemory provider). They cover the services: tasks, to-dos, categories, tags and the dashboard. Each test runs against its own fresh database.

Run them from the repository root:

```
dotnet test
```

**Service line coverage: about 80%** (of the bussines logic AKA the Services) To measure it:

```
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:"NextUp.Tests\TestResults\*\coverage.cobertura.xml" -targetdir:coveragereport -reporttypes:Html
```

Then open `coveragereport/index.html`.

# 🎯 Future plans (Roadmap)

I want to keep developing this web app and one day make it available online.

### Short-term plans (not in order):
* [ ] Calendar page
* [ ] Dialogs for creating and editing categories and tags
* [ ] Profile page with the option to delete the account
* [ ] Host the app online
* [ ] Dashboard to include a filter by category and/or tag

# ⚖️ License

This project is licensed with an `MIT License`. See the [LICENSE](LICENSE) file for details

# 📫 Contacts

**Deni Pavlov** 

**GitHub** [@pav-deny](https://github.com/pav-deny)