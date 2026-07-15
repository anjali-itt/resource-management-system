# PRM Tool — Design Diagrams

This document captures the current design of the Project & Resource Management (PRM) Tool using class, ER, sequence, and flow diagrams. Diagrams reflect the code that ships on the `App.v.1.0` branch — every entity, service, endpoint, background job, and console screen shown here has a concrete implementation.

> Repository layout: a single Visual Studio solution (`PRM.sln`) hosts a layered server (`PRM.Domain` → `PRM.Application` → `PRM.Infrastructure` → `PRM.Server`), a REST client library (`PRM.Client`), a console UI (`PRM.ConsoleApp`), a shared contracts assembly (`PRM.Contracts`), and a test project (`PRM.Application.Tests`). See section 1.4 for the structure.

---

## 1. Class Diagrams

### 1.1 Domain Model

Personal identity lives on `User`; `Employee` is a profile record referencing a `User` and (optionally) another `User` acting as manager. `TimesheetEntry` references a single `ActivityTag` directly — there is no join table.

```mermaid
classDiagram
    class User {
        +int Id
        +string FullName
        +string Email
        +string Username
        +string PasswordHash
        +UserRole Role
        +bool IsActive
        +bool ForcePasswordChange
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }
    class Employee {
        +int Id
        +int UserId
        +string Department
        +string Designation
        +EmployeeStatus Status
        +int? ManagerUserId
        +bool IsActive
        +bool TimesheetSubmissionFrozen
        +DateTime? TimesheetFrozenAt
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }
    class Skill {
        +int Id
        +string Name
        +SkillCategory Category
    }
    class EmployeeSkill {
        +int Id
        +int EmployeeId
        +int SkillId
        +ProficiencyLevel Proficiency
    }
    class Project {
        +int Id
        +string Name
        +string Description
        +DateTime StartDate
        +DateTime EndDate
        +ProjectStatus Status
        +int ManagerUserId
        +int TotalStoryPoints
        +ProjectHealth Health
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }
    class Milestone {
        +int Id
        +int ProjectId
        +string Title
        +DateTime DueDate
        +int StoryPoints
        +MilestoneStatus Status
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }
    class Allocation {
        +int Id
        +int EmployeeId
        +int ProjectId
        +int UtilisationPercent
        +DateTime FromDate
        +DateTime ToDate
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }
    class Timesheet {
        +int Id
        +int EmployeeId
        +DateTime WeekStartDate
        +TimesheetStatus Status
        +int TotalHours
        +DateTime SubmittedAt
        +int ReminderCount
        +DateTime? LastReminderAt
    }
    class TimesheetEntry {
        +int Id
        +int TimesheetId
        +int ProjectId
        +int ActivityTagId
        +int HoursWorked
    }
    class ActivityTag {
        +int Id
        +string Name
    }
    class SystemConfiguration {
        +int Id
        +int AllocationCapPercent
        +DayOfWeek TimesheetDeadlineDayOfWeek
        +int ProjectHealthAmberThresholdPercent
        +int ProjectHealthRedThresholdPercent
        +LlmProvider LlmProvider
        +string LlmEndpoint
        +string LlmModel
        +string LlmApiKey
        +DateTime UpdatedAt
    }

    User "1" --> "0..1" Employee : profile
    User "1" --> "0..*" Employee : manages (ManagerUserId)
    User "1" --> "0..*" Project : manages
    Employee "1" --> "0..*" EmployeeSkill
    Skill "1" --> "0..*" EmployeeSkill
    Project "1" --> "0..*" Milestone
    Employee "1" --> "0..*" Allocation
    Project "1" --> "0..*" Allocation
    Employee "1" --> "0..*" Timesheet
    Timesheet "1" --> "1..*" TimesheetEntry
    Project "1" --> "0..*" TimesheetEntry
    ActivityTag "1" --> "0..*" TimesheetEntry
```

### 1.2 Enumerations

```mermaid
classDiagram
    class UserRole {
        <<enumeration>>
        Admin = 1
        Manager = 2
        Employee = 3
    }
    class EmployeeStatus {
        <<enumeration>>
        BENCH = 0
        ALLOCATED = 1
    }
    class SkillCategory {
        <<enumeration>>
        Backend = 1
        Frontend = 2
        DevOps = 3
        QA = 4
        Other = 5
    }
    class ProficiencyLevel {
        <<enumeration>>
        Beginner = 1
        Intermediate = 2
        Advanced = 3
    }
    class ProjectStatus {
        <<enumeration>>
        PLANNED = 1
        ACTIVE = 2
        ON_HOLD = 3
        COMPLETED = 4
    }
    class ProjectHealth {
        <<enumeration>>
        ON_TRACK = 1
        ATTENTION = 2
        AT_RISK = 3
    }
    class MilestoneStatus {
        <<enumeration>>
        NOT_STARTED = 1
        IN_PROGRESS = 2
        DONE = 3
    }
    class TimesheetStatus {
        <<enumeration>>
        SUBMITTED = 1
        MISSED = 2
    }
    class LlmProvider {
        <<enumeration>>
        NONE = 0
        OLLAMA_GEMMA = 1
    }
```

### 1.3 Application Architecture (layers and services)

Console UI and REST client call the server over HTTP+JSON. Server endpoints delegate to application services, which depend on repository abstractions implemented in `PRM.Infrastructure` on top of EF Core / SQL Server. AI features go through an `ILlmClientFactory` that returns an OLLAMA client or a no-op stub, and every AI response has a deterministic fallback path so the system still works when no LLM is configured.

```mermaid
classDiagram
    class IAuthenticationService {
        <<interface>>
        +LoginAsync(username, password) Result~AuthenticatedUser~
        +ChangePasswordAsync(userId, newPassword) Result
    }
    class IUserManagementService {
        <<interface>>
        +CreateAsync, ListAsync, FindAsync
        +ResetPasswordAsync, DeactivateAsync, ReactivateAsync
    }
    class IEmployeeManagementService {
        <<interface>>
        +ListAsync, GetByIdAsync, UpdateAsync
        +DeactivateAsync, AssignManagerAsync
        +RestoreTimesheetAccessAsync
    }
    class IEmployeeSkillService {
        <<interface>>
        +ListForEmployeeAsync, AddAsync
        +UpdateProficiencyAsync, RemoveAsync
    }
    class IProjectManagementService {
        <<interface>>
        +CreateAsync, ListAsync, ListForManagerAsync
        +GetByIdAsync, UpdateAsync
    }
    class IMilestoneService {
        <<interface>>
        +ListAsync, AddAsync, UpdateStatusAsync
    }
    class IAllocationService {
        <<interface>>
        +CreateAsync
        +GetResourceDashboardAsync
        +ListMyAllocationsAsync
    }
    class ITimesheetService {
        <<interface>>
        +SubmitAsync, ListMineAsync
        +ListForManagerAsync
    }
    class IProjectHealthService {
        <<interface>>
        +RecomputeAsync, RecomputeAllAsync
    }
    class ISystemConfigService {
        <<interface>>
        +GetAsync, UpdateAsync
    }
    class IActivityTagService {
        <<interface>>
        +ListAsync
    }
    class IAiRiskSummaryService {
        <<interface>>
        +GenerateAsync(projectId, userId, isAdmin) RiskSummaryDto
    }
    class IAiSkillMatcherService {
        <<interface>>
        +MatchAsync(SkillMatchRequest) SkillMatchResponse
    }
    class IAiTeamBuilderService {
        <<interface>>
        +BuildAsync(TeamBuilderRequest) TeamBuilderResponse
    }

    class ILlmClientFactory {
        <<interface>>
        +GetActiveAsync() ILlmClient
    }
    class ILlmClient {
        <<interface>>
        +bool IsAvailable
        +CompleteAsync(prompt) Result~string~
    }
    class IEmailSender {
        <<interface>>
        +SendAsync(EmailMessage)
    }
    class IAtRiskEmailNotifier {
        <<interface>>
        +NotifyAsync(Project)
    }

    class IBackgroundJob {
        <<interface>>
        +string Name
        +RunAsync()
    }
    class EmployeeStatusJob
    class ProjectHealthJob
    class MissedTimesheetJob

    class Repositories {
        <<interfaces>>
        IUserRepository
        IEmployeeRepository
        IEmployeeSkillRepository
        ISkillRepository
        IProjectRepository
        IMilestoneRepository
        IAllocationRepository
        ITimesheetRepository
        IActivityTagRepository
        ISystemConfigRepository
        IUnitOfWork
    }

    class AppDbContext {
        +DbSet~User~ Users
        +DbSet~Employee~ Employees
        +DbSet~Skill~ Skills
        +DbSet~EmployeeSkill~ EmployeeSkills
        +DbSet~Project~ Projects
        +DbSet~Milestone~ Milestones
        +DbSet~Allocation~ Allocations
        +DbSet~Timesheet~ Timesheets
        +DbSet~TimesheetEntry~ TimesheetEntries
        +DbSet~ActivityTag~ ActivityTags
        +DbSet~SystemConfiguration~ SystemConfigurations
    }

    IBackgroundJob <|.. EmployeeStatusJob
    IBackgroundJob <|.. ProjectHealthJob
    IBackgroundJob <|.. MissedTimesheetJob

    IAllocationService --> Repositories
    ITimesheetService --> Repositories
    IProjectHealthService --> Repositories
    IProjectHealthService --> IAtRiskEmailNotifier
    IAiRiskSummaryService --> ILlmClientFactory
    IAiSkillMatcherService --> ILlmClientFactory
    IAtRiskEmailNotifier --> IEmailSender
    ILlmClientFactory --> ILlmClient
    MissedTimesheetJob --> IEmailSender
    Repositories --> AppDbContext
```

### 1.4 Solution and Project Structure

The repository ships a **single** `PRM.sln` containing every project. Solid arrows are compile-time project references; the dashed arrow is the runtime HTTP/JSON call from the console client to the server. `PRM.Contracts` is shared and holds only DTOs and service interfaces — no server internals leak to the console app.

```mermaid
flowchart TD
    subgraph sln [PRM.sln]
        subgraph ui [Presentation]
            Console[PRM.ConsoleApp]
        end
        subgraph clientLib [Client]
            Client[PRM.Client]
        end
        subgraph server [Server]
            Server[PRM.Server]
            Infrastructure[PRM.Infrastructure]
            Application[PRM.Application]
            Domain[PRM.Domain]
        end
        Contracts[PRM.Contracts]
        Tests[PRM.Application.Tests]
    end

    Console --> Client
    Console --> Contracts
    Client -.->|HTTP JSON| Server
    Client --> Contracts
    Server --> Contracts
    Server --> Application
    Server --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
    Infrastructure --> Domain
    Tests --> Application
```

| Project | Role |
| --- | --- |
| `PRM.Domain` | Entities and enums, no dependencies |
| `PRM.Application` | Service implementations, repository abstractions, background jobs, AI orchestration |
| `PRM.Infrastructure` | EF Core `AppDbContext`, repositories, LLM/email adapters, seed data |
| `PRM.Server` | ASP.NET Core minimal API, JWT auth, Swagger, hosted scheduler |
| `PRM.Contracts` | DTOs and service interfaces shared by console and server |
| `PRM.Client` | Typed `HttpClient` wrappers implementing the contract interfaces |
| `PRM.ConsoleApp` | Menu-driven UI that consumes `PRM.Client` |
| `PRM.Application.Tests` | Unit tests for the application layer |

---

## 2. Entity-Relationship Diagram

Database schema managed by EF Core. `TimesheetEntry` links directly to a single `ActivityTag` — the previous many-to-many join table has been removed.

```mermaid
erDiagram
    USERS ||--o| EMPLOYEES : "has profile"
    USERS ||--o{ EMPLOYEES : "manages (ManagerUserId)"
    USERS ||--o{ PROJECTS : manages
    EMPLOYEES ||--o{ EMPLOYEE_SKILLS : has
    SKILLS ||--o{ EMPLOYEE_SKILLS : "referenced by"
    PROJECTS ||--o{ MILESTONES : contains
    EMPLOYEES ||--o{ ALLOCATIONS : "assigned via"
    PROJECTS ||--o{ ALLOCATIONS : "staffed by"
    EMPLOYEES ||--o{ TIMESHEETS : submits
    TIMESHEETS ||--|{ TIMESHEET_ENTRIES : "breaks into"
    PROJECTS ||--o{ TIMESHEET_ENTRIES : "logged against"
    ACTIVITY_TAGS ||--o{ TIMESHEET_ENTRIES : "categorises"

    USERS {
        int Id PK
        string FullName
        string Email UK
        string Username UK
        string PasswordHash
        int Role
        bool IsActive
        bool ForcePasswordChange
        datetime CreatedAt
        datetime UpdatedAt
    }
    EMPLOYEES {
        int Id PK
        int UserId FK
        string Department
        string Designation
        int Status
        int ManagerUserId FK "nullable"
        bool IsActive
        bool TimesheetSubmissionFrozen
        datetime TimesheetFrozenAt "nullable"
        datetime CreatedAt
        datetime UpdatedAt
    }
    SKILLS {
        int Id PK
        string Name
        int Category
    }
    EMPLOYEE_SKILLS {
        int Id PK
        int EmployeeId FK
        int SkillId FK
        int Proficiency
    }
    PROJECTS {
        int Id PK
        string Name
        string Description
        datetime StartDate
        datetime EndDate
        int Status
        int ManagerUserId FK
        int TotalStoryPoints
        int Health
        datetime CreatedAt
        datetime UpdatedAt
    }
    MILESTONES {
        int Id PK
        int ProjectId FK
        string Title
        datetime DueDate
        int StoryPoints
        int Status
        datetime CreatedAt
        datetime UpdatedAt
    }
    ALLOCATIONS {
        int Id PK
        int EmployeeId FK
        int ProjectId FK
        int UtilisationPercent
        datetime FromDate
        datetime ToDate
        bool IsActive
        datetime CreatedAt
        datetime UpdatedAt
    }
    TIMESHEETS {
        int Id PK
        int EmployeeId FK
        datetime WeekStartDate
        int Status
        int TotalHours
        datetime SubmittedAt
        int ReminderCount
        datetime LastReminderAt "nullable"
        datetime CreatedAt
        datetime UpdatedAt
    }
    TIMESHEET_ENTRIES {
        int Id PK
        int TimesheetId FK
        int ProjectId FK
        int ActivityTagId FK
        int HoursWorked
    }
    ACTIVITY_TAGS {
        int Id PK
        string Name
    }
    SYSTEM_CONFIGURATIONS {
        int Id PK
        int AllocationCapPercent
        int TimesheetDeadlineDayOfWeek
        int ProjectHealthAmberThresholdPercent
        int ProjectHealthRedThresholdPercent
        int LlmProvider
        string LlmEndpoint
        string LlmModel
        string LlmApiKey
        datetime UpdatedAt
    }
```

---

## 3. Sequence Diagrams

### 3.1 Login and Forced Password Change

Login returns a JWT. On first login the client is expected to complete `/api/auth/change-password` before continuing.

```mermaid
sequenceDiagram
    actor U as User
    participant C as Console (LoginScreen)
    participant S as PRM.Server (/api/auth)
    participant A as AuthenticationService
    participant DB as SQL Server

    U->>C: Enter username & password
    C->>S: POST /api/auth/login
    S->>A: LoginAsync(username, password)
    A->>DB: SELECT user by username
    DB-->>A: User row
    A->>A: Verify BCrypt hash + IsActive
    alt invalid credentials
        A-->>S: Failure
        S-->>C: 401 Unauthorized (ApiError)
        C-->>U: Show error, return to login
    else success
        A-->>S: AuthenticatedUser
        S->>S: JwtTokenGenerator.Generate(user)
        S-->>C: 200 { token, ForcePasswordChange, role }
        alt ForcePasswordChange = true
            C-->>U: Show ChangePasswordScreen
            U->>C: New password + confirm
            C->>S: POST /api/auth/change-password (Bearer token)
            S->>A: ChangePasswordAsync(userId, newPassword)
            A->>DB: UPDATE PasswordHash, clear ForcePasswordChange
            S-->>C: 200 OK
        end
        C-->>U: Open role menu (Admin / Manager / Employee)
    end
```

### 3.2 Timesheet Submission

Enforces: submission not frozen, no future week, no duplicate, total ≤ 40h, per-project hours ≤ (utilisation% × 40h), and every entry tag/project is valid.

```mermaid
sequenceDiagram
    actor E as Employee
    participant C as Console (SubmitTimesheetScreen)
    participant S as PRM.Server (/api/timesheets)
    participant T as TimesheetManagementService
    participant DB as SQL Server

    E->>C: Choose week
    C->>S: GET /api/me/allocations
    S-->>C: Active allocations (projects + utilisation %)
    loop for each allocated project
        E->>C: Enter hours + activity tag
    end
    C->>S: POST /api/timesheets  (SubmitTimesheetRequest)
    S->>T: SubmitAsync(userId, request)
    T->>DB: Load employee, prior timesheet, allocations, activity tags
    T->>T: Guard rails: frozen? future? duplicate? empty? >40h? per-project cap? tag valid?
    alt any guard fails
        T-->>S: Failure(reason)
        S-->>C: 400 BadRequest (ApiError)
        C-->>E: Show reason
    else valid
        T->>DB: INSERT Timesheet + TimesheetEntries (Status=SUBMITTED)
        T-->>S: Success(timesheetId)
        S-->>C: 201 Created { id }
        C-->>E: "Timesheet submitted"
    end
```

### 3.3 Allocate Resource

Managers may only allocate against projects they own. Validation covers utilisation range, date order, employee active, project accepting allocations (`PLANNED` or `ACTIVE`), window inside project dates, and combined overlap ≤ 100%.

```mermaid
sequenceDiagram
    actor M as Manager
    participant C as Console (AllocateResourceScreen)
    participant S as PRM.Server (/api/allocations)
    participant A as AllocationManagementService
    participant DB as SQL Server

    M->>C: Pick employee, project, %, dates
    C->>S: POST /api/allocations
    S->>A: CreateAsync(managerUserId, request)
    A->>DB: Load employee, project, overlapping allocations
    A->>A: Validate — %, dates, ownership, project status, window, overlap ≤ 100%
    alt invalid
        A-->>S: Failure(reason)
        S-->>C: 400 BadRequest (ApiError)
    else valid
        A->>DB: INSERT Allocation; if bench → set Status=ALLOCATED
        A-->>S: Success(allocationId)
        S-->>C: 201 Created { id }
    end
```

### 3.4 AI Skill Matcher (LLM with deterministic fallback)

The matcher first filters candidates deterministically by required skills and free capacity, then asks the configured LLM to rank them with plain-English reasons. If no LLM is configured or the call fails, a deterministic ranking is returned and marked as fallback.

```mermaid
sequenceDiagram
    actor M as Manager
    participant C as Console (SkillMatcherScreen)
    participant S as PRM.Server (/api/ai)
    participant X as AiSkillMatcherService
    participant DB as SQL Server
    participant F as ILlmClientFactory
    participant L as ILlmClient (Ollama)

    M->>C: Enter required skills + min proficiency
    C->>S: POST /api/ai/skill-matcher
    S->>X: MatchAsync(request)
    X->>DB: Load employees, skills, active allocations
    X->>X: Filter by skills + current utilisation
    X->>F: GetActiveAsync()
    F-->>X: ILlmClient (may be no-op stub)
    alt LLM available
        X->>L: CompleteAsync(prompt with candidate summaries)
        alt LLM returns text
            L-->>X: Ranked candidates + reasons
            X-->>S: SkillMatchResponse (IsFallback=false)
        else LLM fails
            X-->>S: SkillMatchResponse (deterministic, IsFallback=true)
        end
    else no LLM
        X-->>S: SkillMatchResponse (deterministic, IsFallback=true)
    end
    S-->>C: 200 OK
    C-->>M: Display candidates (with "AI-generated / fallback" note)
```

### 3.5 AI Project Risk Summary

```mermaid
sequenceDiagram
    actor M as Manager
    participant C as Console (RiskSummaryScreen)
    participant S as PRM.Server (/api/ai)
    participant R as AiRiskSummaryService
    participant DB as SQL Server
    participant F as ILlmClientFactory
    participant L as ILlmClient

    M->>C: Choose project
    C->>S: POST /api/ai/projects/{id}/risk-summary
    S->>R: GenerateAsync(projectId, userId, isAdmin)
    R->>DB: Load project (with milestones) + timesheet stats
    R->>R: Reject if not admin and not project manager
    R->>F: GetActiveAsync()
    alt LLM available and succeeds
        R->>L: CompleteAsync(prompt)
        L-->>R: 2–3 sentence summary
        R-->>S: RiskSummaryDto(IsFallback=false)
    else LLM missing or fails
        R->>R: Build deterministic fallback (health + overdue + hours)
        R-->>S: RiskSummaryDto(IsFallback=true)
    end
    S-->>C: 200 OK
    C-->>M: Display summary (badge if fallback)
```

### 3.6 Missed Timesheet Reminder → Freeze

Runs on the scheduler tick. Once the weekly deadline passes, any employee without a submission for the prior week gets a `MISSED` timesheet row. On subsequent working days the state machine sends up to two reminder emails; the third pass freezes submission access and notifies both the employee and their manager.

```mermaid
sequenceDiagram
    participant Sch as SchedulerHostedService
    participant J as MissedTimesheetJob
    participant DB as SQL Server
    participant Em as IEmailSender

    Sch->>J: RunAsync()
    J->>DB: Load SystemConfiguration (deadline day)
    alt Deadline for last week has passed
        J->>DB: Load active employees + last week's timesheets
        J->>DB: INSERT MISSED timesheets for anyone without a row
    end
    opt today is a working day
        J->>DB: Load MISSED timesheets pending action
        loop for each pending
            alt ReminderCount = 0
                J->>Em: Send first reminder to employee
                J->>DB: ReminderCount=1, LastReminderAt=now
            else ReminderCount = 1
                J->>Em: Send second reminder to employee
                J->>DB: ReminderCount=2, LastReminderAt=now
            else ReminderCount = 2
                J->>DB: Set Employee.TimesheetSubmissionFrozen=true
                J->>Em: Notify employee — access frozen
                J->>Em: Notify manager — please review
                J->>DB: ReminderCount=3
            end
        end
    end
```

---

## 4. Flow Diagrams

### 4.1 Application Navigation

Menus below match the console app screens on `App.v.1.0`.

```mermaid
flowchart TD
    startNode([App Start]) --> login[/LoginScreen/]
    login --> valid{Valid credentials?}
    valid -->|No| login
    valid -->|Yes| force{ForcePasswordChange?}
    force -->|Yes| change[/ChangePasswordScreen/]
    change --> role
    force -->|No| role{Role}

    role -->|Admin| admin[AdminMenu]
    admin --> aOpts{Choice}
    aOpts --> aE[Manage Employees]
    aOpts --> aP[Manage Projects]
    aOpts --> aU[Manage Users]
    aOpts --> aC[System Configuration]
    aOpts --> aL([Logout])

    role -->|Manager| mgr[ManagerMenu]
    mgr --> mOpts{Choice}
    mOpts --> mD[Resource Dashboard]
    mOpts --> mA[Allocate Resource]
    mOpts --> mP[My Projects + Milestones]
    mOpts --> mT[Team Timesheets]
    mOpts --> mAi[AI Assistant: Risk / Skill Match / Team Builder]
    mOpts --> mR[Restore Timesheet Access]
    mOpts --> mL([Logout])

    role -->|Employee| emp[EmployeeMenu]
    emp --> eOpts{Choice}
    eOpts --> eS[Submit Timesheet]
    eOpts --> eA[View My Allocations]
    eOpts --> eL([Logout])

    aL --> login
    mL --> login
    eL --> login
```

### 4.2 Allocation Validation

```mermaid
flowchart TD
    reqStart([Allocate Resource]) --> util{1 <= % <= 100?}
    util -->|No| rejUtil[Reject: utilisation out of range]
    util -->|Yes| dates{From < To?}
    dates -->|No| rejDate[Reject: invalid date range]
    dates -->|Yes| emp{Employee active?}
    emp -->|No| rejEmp[Reject: inactive employee]
    emp -->|Yes| owner{Project owned by requesting manager?}
    owner -->|No| rejOwner[Reject: not your project]
    owner -->|Yes| status{Project PLANNED or ACTIVE?}
    status -->|No| rejStatus[Reject: project not accepting allocations]
    status -->|Yes| window{Dates within project window?}
    window -->|No| rejWindow[Reject: outside project dates]
    window -->|Yes| overlap[Sum overlapping utilisation]
    overlap --> cap{Existing + new <= 100%?}
    cap -->|No| rejCap[Reject: over-allocation]
    cap -->|Yes| save[INSERT Allocation]
    save --> promote{Employee on bench?}
    promote -->|Yes| setAlloc[Set Status = ALLOCATED]
    promote -->|No| done
    setAlloc --> done([Allocation confirmed])
```

### 4.3 Background Scheduler

The `SchedulerHostedService` fires each of three registered `IBackgroundJob`s on every tick.

```mermaid
flowchart TD
    tick([Scheduler Tick]) --> j1[EmployeeStatusJob]
    tick --> j2[ProjectHealthJob]
    tick --> j3[MissedTimesheetJob]

    j1 --> j1a[Recompute utilisation for each active employee]
    j1a --> j1b{Any active allocation today?}
    j1b -->|Yes| j1c[Status = ALLOCATED]
    j1b -->|No| j1d[Status = BENCH]

    j2 --> j2a[Load thresholds from SystemConfiguration]
    j2a --> j2b[For each project: calculate health]
    j2b --> j2c{Newly AT_RISK?}
    j2c -->|Yes| j2d[AtRiskEmailNotifier → manager]
    j2c -->|No| j2e[Persist if changed]

    j3 --> j3a[See section 3.6]
```

### 4.4 Project Health Calculation

`ProjectHealthCalculator` compares expected vs. actual story-point progress. Ratios are compared against amber/red thresholds stored in `SystemConfiguration`.

```mermaid
flowchart TD
    start([Calculate health]) --> stat{Status in (PLANNED, ON_HOLD, COMPLETED)?}
    stat -->|Yes| ok1[ON_TRACK]
    stat -->|No| started{Start date reached?}
    started -->|No| ok2[ON_TRACK]
    started -->|Yes| sp{TotalStoryPoints > 0?}
    sp -->|No| ok3[ON_TRACK]
    sp -->|Yes| exp[Expected % = elapsed / total duration]
    exp --> zero{Expected % > 0?}
    zero -->|No| ok4[ON_TRACK]
    zero -->|Yes| act[Actual % = done SP / total SP]
    act --> ratio[Ratio = actual / expected × 100]
    ratio --> amber{Ratio >= Amber threshold?}
    amber -->|Yes| ok5[ON_TRACK]
    amber -->|No| red{Ratio >= Red threshold?}
    red -->|Yes| att[ATTENTION]
    red -->|No| risk[AT_RISK]
```
