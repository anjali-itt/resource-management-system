# Project & Resource Management (PRM) Tool

A layered .NET 8 solution for managing employees, projects, allocations, timesheets, and staffing decisions — with an optional local LLM for risk summaries and skill matching. Built as the Learn & Code final project.

The system ships as a **REST server** plus a **menu-driven console client** that talks to it over HTTP + JWT.

---

## Table of contents

- [Highlights](#highlights)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Configuration](#configuration)
- [Getting started](#getting-started)
- [Default credentials](#default-credentials)
- [Feature tour](#feature-tour)
- [Background jobs](#background-jobs)
- [AI features](#ai-features)
- [Running the tests](#running-the-tests)
- [Useful commands](#useful-commands)
- [Project structure](#project-structure)

---

## Highlights

- **Role-based flows** — Admin, Manager, and Employee menus with JWT-scoped endpoints.
- **Full CRUD** for users, employees, skills, projects, milestones, allocations, and timesheets.
- **Guarded business rules** — utilisation cap, per-project timesheet cap, allocation overlap prevention, project-window validation, forced password change on first login.
- **Background scheduler** that recomputes employee status, project health, and drives the missed-timesheet reminder → freeze workflow.
- **Optional AI assistant** (Ollama / Gemma / Gemini) for project risk summaries, skill matching, and team building — with a deterministic fallback when no LLM is configured.
- **Email notifications** (Mailtrap-friendly SMTP) for at-risk projects, missed timesheets, and access-freeze events.

---

## Architecture

Six projects in a single `PRM.sln`, wired so the compiler enforces layer direction:

```
PRM.Domain  ← PRM.Application  ← PRM.Infrastructure  ← PRM.Server
                     ▲                                     ▲
                     └── PRM.Contracts ──► PRM.Client ──► PRM.ConsoleApp
```

| Project                 | Role                                                                                 |
| ----------------------- | ------------------------------------------------------------------------------------ |
| `PRM.Domain`            | Entities and enums. No dependencies.                                                 |
| `PRM.Application`       | Service implementations, repository abstractions, background jobs, AI orchestration. |
| `PRM.Infrastructure`    | EF Core `AppDbContext`, repositories, LLM/email adapters, seed data.                 |
| `PRM.Server`            | ASP.NET Core minimal API, JWT auth, Swagger, hosted scheduler.                       |
| `PRM.Contracts`         | DTOs and service interfaces shared by client and server.                             |
| `PRM.Client`            | Typed `HttpClient` wrappers implementing the contract interfaces.                    |
| `PRM.ConsoleApp`        | Menu-driven UI that consumes `PRM.Client`.                                           |
| `PRM.Application.Tests` | xUnit tests for the application layer.                                               |

The console app depends only on `PRM.Client` + `PRM.Contracts` + `PRM.Domain` — it cannot reach EF or the DbContext even by accident.

---

## Prerequisites

- **.NET 8 SDK**
- **SQL Server** (LocalDB, Express, or full — SSMS is handy but not required)
- _(Optional)_ **Ollama** running locally if you want live AI outputs. Without it, the AI features return deterministic fallback responses and mark them as such.

---

## Configuration

### 1. Database connection string

Add a `ConnectionStrings:Default` value. The simplest option is a `.env` file at the repo root (it is auto-loaded by `DotNetEnv`):

```env
ConnectionStrings__Default=Server=(localdb)\MSSQLLocalDB;Database=PRM;Trusted_Connection=True;TrustServerCertificate=True
Jwt__SigningKey=replace-with-a-long-random-string-at-least-32-chars
```

Alternatively, use `dotnet user-secrets` on the `PRM.Server` project — the `UserSecretsId` is already wired.

### 2. JWT signing key

`Jwt:SigningKey` must be set (via `.env`, user secrets, or environment variable). Anything shorter than 32 characters will be rejected by the JWT handler.

### 3. Server URL

Defaults to `http://localhost:5050`. Overridable through `Kestrel:Endpoints:Http:Url` on the server and `Server:BaseUrl` on the console.

### 4. Email (optional)

`appsettings.json` ships with Mailtrap defaults. Set your own SMTP creds via env:

```env
Email__Username=your-mailtrap-user
Email__Password=your-mailtrap-pass
```

Set `Email__Enabled=false` to suppress outbound mail entirely.

---

## Getting started

From the repo root:

```powershell
# 1) Restore & build the whole solution
dotnet build PRM.sln

# 2) Create the schema and seed the default admin
dotnet run --project src/PRM.Server -- seed

# 3) Terminal A — start the API
dotnet run --project src/PRM.Server

# 4) Terminal B — start the console client
dotnet run --project src/PRM.ConsoleApp
```

The API listens on `http://localhost:5050`. Swagger UI is at `http://localhost:5050/swagger`.

---

## Default credentials

The seed command provisions one admin account:

| Username | Password     | Role  |
| -------- | ------------ | ----- |
| `admin`  | `Admin@1234` | Admin |

You will be prompted to change the password on first login (`ForcePasswordChange` is set).

---

## Feature tour

### Admin

- Manage Users — create / list / reset password / deactivate / reactivate.
- Manage Employees — profile, department, designation, manager assignment, skills (add / update proficiency / remove).
- Manage Projects — projects, milestones, assign manager, status transitions.
- System Configuration — allocation cap, timesheet deadline day, project-health thresholds, LLM provider settings.

### Manager

- Resource Dashboard — active employees, current utilisation, active project names.
- Allocate Resource — validated against project ownership, window, and 100% overlap cap.
- My Projects + Milestones — view and update milestone status.
- Team Timesheets — inspect the team's weekly submissions.
- AI Assistant — Risk Summary, Skill Matcher, Team Builder.
- Restore Timesheet Access — unfreeze employees who missed a deadline.

### Employee

- Submit Timesheet — weekly, 40h cap, per-project cap = utilisation% × 40, no future weeks, no duplicates.
- View My Allocations — active assignments with utilisation %.

For the full flow of each screen, see the sequence and flow diagrams in [DIAGRAMS.md](DIAGRAMS.md).

---

## Background jobs

`SchedulerHostedService` runs every `Scheduler:IntervalSeconds` (default 300s) and fires three `IBackgroundJob`s:

1. **EmployeeStatusJob** — flips employees between `BENCH` and `ALLOCATED` based on today's active allocations.
2. **ProjectHealthJob** — recomputes `ON_TRACK` / `ATTENTION` / `AT_RISK` from expected vs. actual story-point progress, and emails the manager when a project newly turns `AT_RISK`.
3. **MissedTimesheetJob** — creates `MISSED` rows after the weekly deadline, sends up to two reminder emails, and freezes submission access (with employee + manager notification) on the third pass.

---

## AI features

The `SystemConfiguration` table controls the active provider:

- `LlmProvider = NONE` — AI screens return deterministic fallback responses tagged `IsFallback = true`.
- `LlmProvider = OLLAMA_GEMMA` — the server calls the configured Ollama endpoint (`LlmEndpoint`, `LlmModel`, `LlmApiKey`). Any failure gracefully degrades to the fallback path.

That gives you a real LLM-backed experience when Ollama is up, and a still-fully-working system when it isn't.

---

## Running the tests

```powershell
dotnet test tests/PRM.Application.Tests
```

---

## Useful commands

| Command                                               | What it does                                                                                                |
| ----------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- |
| `dotnet run --project src/PRM.Server -- seed`         | Ensures the schema exists and seeds the default admin.                                                      |
| `dotnet run --project src/PRM.Server -- reset-schema` | **Destructive.** Drops and recreates the schema, then re-seeds the admin. You must type `RESET` to confirm. |
| `dotnet run --project src/PRM.Server`                 | Starts the API + hosted scheduler.                                                                          |
| `dotnet run --project src/PRM.ConsoleApp`             | Starts the console client.                                                                                  |
| `dotnet build PRM.sln`                                | Builds the whole solution.                                                                                  |
| `dotnet test`                                         | Runs the test suite.                                                                                        |

---

## Project structure

```
Project Resource Management System/
├── PRM.sln
├── DIAGRAMS.md              ← class / ER / sequence / flow diagrams
├── README.md                ← you are here
├── src/
│   ├── PRM.Domain/          ← entities + enums (no deps)
│   ├── PRM.Contracts/       ← DTOs + service interfaces (shared wire types)
│   ├── PRM.Application/     ← services, repositories, background jobs, AI orchestration
│   ├── PRM.Infrastructure/  ← EF Core, LLM/email adapters, seed data
│   ├── PRM.Server/          ← ASP.NET Core minimal API + JWT + scheduler
│   ├── PRM.Client/          ← typed HttpClient wrappers over the contracts
│   └── PRM.ConsoleApp/      ← menu-driven UI
└── tests/
    └── PRM.Application.Tests/
```

---

## Design principles

- **SOLID + Clean Code + Repository pattern** — enforced by the project-reference graph, not just convention.
- **YAGNI / DRY / SoC** — abstractions exist where they earn their keep.
- **Deterministic fallbacks** — AI-optional features never break the flow when the LLM is unavailable.
- **Guard-rail-first services** — business rules live in the application layer, not in endpoints or UI.
