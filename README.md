# HireSense: Job Portal REST API

HireSense (also named `ATS_Checker_Job_Application_Web_Service` in the code) is a backend for a job portal: candidates build a profile and upload a CV, recruiters post jobs and manage applications, and both sides can chat about a specific application.

It is an ASP.NET Core Web API built with Clean Architecture and CQRS. Authentication is JWT + ASP.NET Core Identity, persistence is EF Core on SQL Server, background work (CV text extraction, email delivery, job-deadline closing) runs on Hangfire, job listings are cached in Redis, and uploaded files live in Supabase Storage (accessed through the S3-compatible API).

One honest note up front: the project is named after an ATS checker, and the database schema has full ATS tables (`AtsAnalysis`, `RequirementMatch`, weighted `JobRequirements`), but no code computes a score yet. What actually works is the portal itself: auth, profiles, CV upload and text extraction, jobs, applications, chat and notifications. The [Known gaps](#known-gaps--next-steps) section lists what is unfinished.

---

## Contents

- [What it does](#what-it-does)
- [Tech stack](#tech-stack)
- [Architecture](#architecture)
- [Folder structure](#folder-structure)
- [Request flow](#request-flow-one-request-end-to-end)
- [Configuration](#configuration)
- [Running it locally](#running-it-locally)
- [Database and migrations](#database-and-migrations)
- [API surface](#api-surface)
- [Response conventions](#response-conventions)
- [Known gaps / next steps](#known-gaps--next-steps)

---

## What it does

- **Accounts and auth.** Register as a candidate (`User`), a recruiter (`Recruiter`) or an admin. Email confirmation with a 6-digit code, login with a short-lived access token plus a rotating refresh token, forgot/reset password, change password, and admin revoke/unrevoke.
- **Candidate profiles.** One profile per account: title, summary, years of experience, location, profile image, skills, experience, education, certifications and job-search preferences.
- **CV upload and text extraction.** PDF/DOCX/DOC upload with extension, MIME-type and magic-byte checks, SHA-256 duplicate detection, storage in Supabase, then a Hangfire job extracts the text (PdfPig for PDFs, OpenXML for DOCX, Tesseract for images).
- **Jobs.** Recruiters post jobs with a category, employment type, location plus optional coordinates, an application deadline and a list of requirements. Public search with keyword, category, employment type, location text, skill list and radius search around a point.
- **Applications.** Candidates apply with one of their CVs and a short description; recruiters move applications through a fixed status machine and can reject with a reason.
- **Chat.** One conversation per application, between that candidate and that recruiter, with paginated messages and read receipts.
- **Notifications.** In-app notifications plus matching emails, both created when an application is submitted, its status changes, or it is closed.
- **Infrastructure.** Versioned routes with per-version Swagger documents, a Hangfire dashboard restricted to admins (or configured credentials, or loopback in Development), Redis caching with prefix invalidation, per-IP and per-user rate limiting, global exception handling that returns RFC 7807 problem details, and soft delete / archive flags on the core entities.

---

## Tech stack

| Area | Choice |
| --- | --- |
| Runtime | .NET 10 (`net10.0`), C# with nullable reference types |
| Web | ASP.NET Core Web API, controller-based |
| CQRS / mediator | MediatR 14.2.0 |
| Validation | FluentValidation 12.1.1 through a MediatR pipeline behavior |
| Mapping | AutoMapper 16.3.0 |
| Identity | ASP.NET Core Identity (`IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`) |
| Auth tokens | JWT bearer (HS256), `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.12 |
| Data access | EF Core 10.0.12, SQL Server provider, NetTopologySuite for `geography` points |
| Background jobs | Hangfire 1.8.25 with SQL Server storage |
| Cache | Redis via StackExchange.Redis 2.7.27 |
| File storage | Supabase Storage through `AWSSDK.S3` (S3-compatible endpoint) |
| Email | FluentEmail 3.0.2 over SMTP (Gmail by default) |
| Document text | UglyToad.PdfPig 1.7.0, DocumentFormat.OpenXml 3.5.1, Tesseract 5.2.0 |
| API versioning | Asp.Versioning.Mvc 10.2.1, version in the URL segment (`api/v1/...`) |
| API docs | Swashbuckle (Development only), one document per API version, XML comments from the build |
| Load testing | NBomber 6.7.1 (`LoadTesting` project) |

Package versions are centralised in `Directory.Packages.props` (`ManagePackageVersionsCentrally`).

---

## Architecture

Four projects, dependencies pointing inward:

```
ATS_Checker_Job_Application_Web_Service   (API layer)
        │  controllers, middleware, rate limiting, DI wiring, Swagger
        ▼
JobApplication.Infrastructure              (implementations)
        │  EF Core DbContext + configurations, repositories, Identity,
        │  Hangfire jobs, Redis cache, Supabase storage, SMTP, OCR
        ▼
JobApplication.Application                  (use cases)
        │  MediatR commands/queries + handlers, DTOs, validators,
        │  interfaces the infrastructure implements, result types
        ▼
JobApplication.Domain                       (model)
           entities, enums, domain factories, domain exceptions
```

- **Domain** has no framework dependencies except NetTopologySuite (`Point` for job locations). Entities are rich: state changes go through methods (`MarkArchived`, `ChangeStatus`, `CloseAfterDeadline`, `MarkProcessing`), and constructors are `internal`, so instances are created through `IModelFactory` (`Domain/Factories/ModelFactory.cs`).
- **Application** holds one folder per use case under `Features/<Area>/<UseCase>/`, each with a command/query, a handler, a DTO and a validator. It talks to storage only through interfaces in `Interfaces/` (repositories, unit of work, cache, storage, email, OCR, background jobs, current user).
- **Infrastructure** implements those interfaces and registers itself with `AddInfrastructure(IConfiguration)`.
- **API** is thin: controllers translate HTTP into MediatR requests, then map the result to a response. No business logic lives there.

Cross-cutting patterns:

- **Result pattern.** Handlers return `GenericResult<T>` / `PaginatedResult<T>` instead of throwing for expected failures. `ResultExtensions` turns a failed result into `ProblemDetails` with the right status code.
- **Validation as a behavior.** `ValidationBehavior<TRequest, TResponse>` runs every registered `IValidator<TRequest>` before the handler and throws `ValidationException`, which the global middleware renders as a 400 with a per-field error dictionary.
- **Repository + Unit of Work.** `GenericRepository<T>` exposes filtered, projected and paged reads (`GetByIdAsyncWithTracking`, `GetByIdAsNoTrackingAsync<TResult>`, `GetPagedAsync<TResult>`, `AnyAsync`, `CountAsync`, `ExecuteUpdateAsync`) so handlers can project instead of loading whole entities. `UnitOfWork` caches one repository per entity type per request and owns `SaveChangesAsync`.

---

## Folder structure

```
.
├── ATS_Checker_Job_Application_Web_Service/      # API host
│   ├── Controllers/                              # 10 controllers, one per area
│   ├── Configurations/                           # CORS options + per-version Swagger documents
│   ├── Extensions/ResultExtensions.cs            # Result -> ActionResult / ProblemDetails
│   ├── Hangfire/                                 # dashboard authorization filter
│   ├── Middleware/GlobalExceptionMiddleware.cs   # exception -> problem details, request timing
│   ├── RateLimiting/                             # named fixed-window policies
│   ├── Program.cs                                # composition root
│   └── appsettings.json                          # the config that actually loads
├── JobApplication.Application/
│   ├── Behaviors/ValidationBehavior.cs
│   ├── Common/Errors/                            # Error, ErrorType, ErrorCatalog
│   ├── Common/Models/ModelConstants.cs           # max lengths and precision, one place
│   ├── Features/                                 # Auth, Candidate, Chat, HrProfile,
│   │                                             # JobApplication, Jobs, Messages,
│   │                                             # Notifications, Skills, Users
│   ├── Interfaces/                               # 20 abstractions
│   ├── Mapping/                                  # AutoMapper profiles
│   ├── Patterns/                                 # Result, GenericResult, PaginatedResult
│   └── Services/                                 # PDF/DOCX/OCR extraction, event notifier
├── JobApplication.Domain/
│   ├── Entities/                                 # 35 entities, 18 of them sharing baseClass
│   ├── Enums/                                    # statuses, types, levels
│   ├── Exceptions/DomainValidationException.cs
│   └── Factories/                                # IModelFactory + ModelFactory
├── JobApplication.Infrastructure/
│   ├── Identity/ApplicationUser.cs               # Identity user + FullName, Address, IsActive, IsRevoked
│   ├── Migrations/                               # 3 EF Core migrations + snapshot
│   ├── Persistence/
│   │   ├── AppDbContext.cs                       # IdentityDbContext
│   │   ├── AppDbContextFactory.cs                # design-time factory for `dotnet ef`
│   │   ├── Configurations/                       # one IEntityTypeConfiguration per entity
│   │   ├── GenericRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Security/JwtSettings.cs
│   ├── Services/                                 # auth, tokens, cache, storage, email,
│   │   │                                         # CV extraction, deadline closing
│   │   ├── Email/OtpEmailHtmlBuilder.cs
│   │   └── Storage/                              # Supabase S3 client + file validation
│   └── Settings/                                 # SMTP, OCR, cache, role-seed options
├── LoadTesting/                                  # NBomber scenario
├── Directory.Packages.props                      # central package versions
└── ATS_Checker_Job_Application_Web_Service.slnx  # solution (.NET 10 slnx format)
```

There is a second, unused `appsettings.json` at the repository root. The one that loads is inside the API project.

---

## Request flow (one request, end to end)

`POST /api/job-applications/candidates/{candidateProfileId}` with a bearer token, by a logged-in candidate:

1. **Kestrel → middleware pipeline.** `UseHttpsRedirection`, then `GlobalExceptionMiddleware` (starts a stopwatch), then routing, `UseRateLimiter`, `UseAuthentication` (JWT bearer validation: issuer, audience, signing key, `ClockSkew = Zero`, role claim type `ClaimTypes.Role`) and `UseAuthorization`. The route is versioned (`api/v1/...`, resolved by `UrlSegmentApiVersionReader`), and the Hangfire dashboard is mapped separately at `/hangfire` behind its own authorization filter.
2. **Controller.** `JobApplicationController.Create` receives `JobApplicationRequestDTO` (`JobId`, `CandidateCvId`, `Description`) and sends `CreateJobApplicationCommand` through `IMediator`.
3. **Validation behavior.** `CreateJobApplicationValidator` checks the ids are non-empty and the description is present and at most 1000 characters. Failures throw `ValidationException` → 400 `application/problem+json` with an `errors` dictionary.
4. **Handler.** `CreateJobApplicationHandler` reads the user id from `ICurrentUserService` (the `NameIdentifier` claim), confirms the candidate profile in the URL belongs to that user, loads the job and checks it is `Published`, active and not past its deadline, confirms the CV belongs to that profile, and rejects a duplicate application to the same job.
5. **Domain + persistence.** `IModelFactory` creates the `JobApplications` entity with status `Applied`; `IUnitOfWork.SaveChangesAsync` writes it. The unique index `UX_JobApplications_JobId_CandidateProfileId` is the last line of defence against duplicates.
6. **Cache invalidation.** Redis keys prefixed `job-application:` and `job:by-id:{jobId}:` are deleted by pattern.
7. **Notifications.** `JobApplicationEventNotifier` inserts a `Notification` row for the recruiter (and one for the candidate), then queues a matching email: an `EmailNotification` row is written first, then a Hangfire job is enqueued to deliver it.
8. **Background delivery.** `EmailNotificationDeliveryJob.DeliverAsync` sends the HTML through FluentEmail/SMTP, marks the row `Sent`, and retries up to 5 times (`[AutomaticRetry]`), incrementing `RetryCount` and storing the error on failure.
9. **Response.** The handler returns `GenericResult<CreateJobApplicationResponseDTO>`; the controller returns 200 with the standard result envelope. Unhandled exceptions land in the middleware, which logs and returns a 500 problem detail with a `code` and `traceId`.

Two background paths are worth knowing:

- **CV extraction.** `POST /api/candidates/mine/cvs` validates the file (extension + MIME + magic bytes), hashes it (SHA-256, duplicate rejected), uploads to Supabase, writes `CandidateCVs` + a `CandidateCvExtraction` row, and returns **202**. A Hangfire job then downloads the file, extracts text, and stores it on the extraction row with status `Completed` (or `Failed` plus the error message). Retries: 3.
- **Job deadlines.** When a job is created or updated as `Published` with a deadline, a delayed Hangfire job calls `JobDeadlineService.CloseIfExpiredAsync` at that time, which closes the job if the deadline has passed and clears the job caches.

---

## Configuration

All settings live in `ATS_Checker_Job_Application_Web_Service/appsettings.json`. Every secret in the committed file is empty; supply real values through user secrets or environment variables (double underscore for nesting, e.g. `JwtSettings__SecretKEY`). The app fails fast on startup when required sections are missing or invalid: `Cors`, `JwtSettings`, `DistributedCache` and `SMTP` are validated (`ValidateOnStart`).

| Key | Purpose |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server database (needs spatial support for `geography`) |
| `ConnectionStrings:HangfireConnection` | SQL Server database for Hangfire |
| `JwtSettings:SecretKEY` | HMAC-SHA256 signing key |
| `JwtSettings:ExpiryMinutes` | Access-token lifetime (5 in the committed config) |
| `JwtSettings:RefreshTokenExpiryDays` | Refresh-token lifetime (7) |
| `JwtSettings:Issuer` / `Audience` | Validated on every request |
| `Cors:AllowedOrigins` / `AllowedMethods` / `AllowedHeaders` | Exact origins only; wildcards are rejected at startup |
| `RateLimiting:{Global,Auth,Recruiter,Upload,Users}` | `PermitLimit`, `WindowSeconds`, `QueueLimit` per policy |
| `DistributedCache:ConnectionString` | Redis connection string |
| `DistributedCache:InstanceName` | Key prefix (`HireSense:`) |
| `DistributedCache:DefaultExpirationMinutes` | Cache entry lifetime (5) |
| `SMTP:Host` / `Port` / `User` / `Password` / `FromName` | Gmail SMTP by default; spaces in the app password are stripped for `smtp.gmail.com` |
| `SupabaseStorage:Endpoint` / `Region` / `AccessKey` / `SecretKey` | S3-compatible endpoint; credentials are the Supabase storage keys |
| `Ocr:TessDataPath` / `DefaultLanguage` | Folder with `eng.traineddata`, default `tessdata` |
| `AdminBootstrap:FullName` / `Email` / `Address` / `Password` | Optional first admin account, created at startup when `Password` is set |
| `Hangfire:Dashboard:RequiredRole` | Role allowed to open `/hangfire` (default `Admin`) |
| `Hangfire:Dashboard:AllowLocalRequestsInDevelopment` | Lets loopback requests open the dashboard in Development (default `true`) |
| `Hangfire:Dashboard:Username` / `Password` | Optional HTTP Basic credentials for the dashboard |
| `RoleSeed:Roles` | Role ids/names; roles are actually seeded through EF `HasData`, not this section |

Notes that will save you an hour:

- **Supabase buckets must already exist.** Uploads use the enum name as the bucket name: `CandidateCV`, `ProfileImage`, `CompanyLogo`, `JobImage`. Inside a bucket, objects are stored under a folder prefix (`candidate-cvs/` for CVs) with a GUID-prefixed filename.
- **Redis is required, not optional.** `AddInfrastructure` throws if the cache section is empty or invalid.
- **`AdminBootstrap:Password` is a seed only.** If the email already exists as a non-admin the app throws rather than changing roles. Remove the password after the first run.

---

## Running it locally

Prerequisites:

- .NET 10 SDK
- SQL Server (Express, Developer or LocalDB all work; the schema uses the `geography` type for job locations)
- Redis
- A Supabase project with the four storage buckets above and S3 access keys
- An SMTP account (Gmail with a 16-character app password)
- A `tessdata` folder with `eng.traineddata` if you want OCR on scanned files (see gaps)

Steps:

```bash
git clone https://github.com/AHMED1523452/Job_Application_Web_Service.git
cd Job_Application_Web_Service

# 1. Configure (either user secrets or environment variables)
cd ATS_Checker_Job_Application_Web_Service
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=HireSense;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "ConnectionStrings:HangfireConnection"  "Server=localhost;Database=HireSenseJobs;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "JwtSettings:SecretKEY" "<at least 32 random characters>"
dotnet user-secrets set "DistributedCache:ConnectionString" "localhost:6379"
dotnet user-secrets set "SMTP:Password" "<gmail app password>"
dotnet user-secrets set "SupabaseStorage:AccessKey" "<key>"
dotnet user-secrets set "SupabaseStorage:SecretKey" "<secret>"

# 2. Create the database schema
dotnet ef database update --project ../JobApplication.Infrastructure --startup-project .

# 3. Run (Swagger UI at the app root in Development, one page per API version)
dotnet run
```

Default URLs from `launchSettings.json`: `http://localhost:5175` and `https://localhost:7272`. CORS allows `http://localhost:3000`, `https://localhost:7272` and `http://localhost:5175`.

`dotnet ef` needs `ConnectionStrings__DefaultConnection` as an environment variable (or a user secret of the same name) because `AppDbContextFactory` reads it from configuration to build the design-time context.

---

## Database and migrations

SQL Server, EF Core 10, `AppDbContext` extends `IdentityDbContext`, so the ASP.NET Identity tables (`AspNetUsers`, `AspNetRoles`, …) sit alongside 35 domain tables. Eighteen of those entities inherit `baseClass`, which supplies the audit and soft-delete columns: `IsActive`, `IsArchived`, `IsDeleted`, `DeletedAt`, `CreatedAt/By/ByIp`, `UpdatedAt/By/ByIp`, `RowVersion`. The rest (chat, messages, refresh tokens, verification codes, views, saved jobs, recommendations and similar records) declare only the fields they need.

Migrations in `JobApplication.Infrastructure/Migrations`:

| Migration | What it does |
| --- | --- |
| `20261003205716_InitialCreateJobPortal` | Creates the full schema (Identity + 40 tables) |
| `20261008145135_AddingSkillCategory` | Adds `SkillCategories` |
| `20261022231109_AddCandidateCvExtractionTable` | Adds `CandidateCvExtractions` |

Common commands:

```bash
dotnet ef migrations add <Name> --project JobApplication.Infrastructure --startup-project ATS_Checker_Job_Application_Web_Service
dotnet ef database update      --project JobApplication.Infrastructure --startup-project ATS_Checker_Job_Application_Web_Service
dotnet ef migrations list      --project JobApplication.Infrastructure --startup-project ATS_Checker_Job_Application_Web_Service
```

Seeding:

- **Roles** (`User`, `Admin`, `Recruiter`) are seeded through `IdentityRoleSeedConfiguration.HasData`, so they arrive with the migration.
- **First admin** is optional: set `AdminBootstrap:Password` (plus email and full name) and `AdminAccountBootstrapper` creates a confirmed admin at startup. Without it, register a normal account and promote it manually in `AspNetUserRoles`.
- **Job categories are not seeded.** Create at least one row in `JobCategories` before a recruiter can post a job (see gaps).

`JobApplication.Infrastructure/migration.sql` is a stale hand-exported script from an earlier schema. Do not run it; use `dotnet ef database update`.

---

## API surface

Routes carry the version in the URL: `/api/v1/...`. The default version is `1.0` and `AssumeDefaultVersionWhenUnspecified` is on, so an unversioned path such as `/api/jobs` still resolves to v1, and responses advertise the supported versions in an `api-supported-versions` header. Auth column: **none** means the endpoint is public, **JWT** means any authenticated user, otherwise the named role is required.

### Auth: `api/v1/auth` (rate limit: `Auth`, 10/min per IP)

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| POST | `/register` (alias `/register/candidate`) | none | Creates a `User` account and emails a 6-digit code |
| POST | `/register/recruiter` | none | Creates a `Recruiter` account plus its `HrProfile` (company fields) |
| POST | `/register/admin` | Admin | Creates another admin account |
| POST | `/login` | none | Returns an access token and a refresh token; requires a confirmed email |
| POST | `/verify-email` | none | Confirms the email with the code |
| POST | `/refresh` | none | Rotates the refresh token, returns a new pair |
| POST | `/forgot-password` | none | Emails a reset code (always returns the same message) |
| POST | `/reset-password` | none | Sets a new password with the code and revokes all refresh tokens |
| POST | `/change-password` | JWT | Changes the password for the current user, revokes refresh tokens, emails a notice |
| POST | `/logout` | none | Revokes the supplied refresh token |
| POST | `/revoke-user` | Admin | Suspends an account and revokes its tokens |
| POST | `/unrevoke-user` | Admin | Restores a suspended account |

Access tokens carry `sub`, `email`, `name`, `ClaimTypes.NameIdentifier` and one role claim. Refresh tokens are stored hashed (BCrypt) and returned as `{refreshTokenId}.{rawToken}`; the raw value is never stored.

### Candidates: `api/v1/candidates`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| POST | `/` | JWT | Creates the caller's candidate profile (`multipart/form-data`: title, summary, years, location, optional image, skills, experiences, educations, certifications, preferences) |
| POST | `/mine/cvs` | User | Uploads a CV (`multipart/form-data`), returns **202** and queues text extraction (rate limit `Upload`, 5/min) |
| PUT | `/{id}` | User | Updates the caller's own profile |
| DELETE | `/mine` | User | Archives the caller's profile |
| GET | `/mine` | User | Returns the caller's profile |
| GET | `/` | Recruiter, Admin | Paged list (`page`, `pageSize`, `search`, `orderBy`, `orderDesc`) |
| GET | `/{id}` | Recruiter, Admin | One profile |

### Jobs: `api/v1/jobs`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| GET | `/` | none | Public search: `keyword`, `jobCategoryId`, `employmentType`, `location`, `skillIds`, `latitude`+`longitude`+`radiusKm` (25 to 200), `sortBy`, `page`, `pageSize` |
| POST | `/search` | none | Same filters as a JSON body (use this when sending `skillIds`) |
| GET | `/{id}` | none | Job details with view count, application count and requirements |
| POST | `/` | Recruiter | Creates a job (`multipart/form-data`); schedules the deadline close job |
| PUT | `/{id}` | Recruiter | Updates the caller's job; requirements are replaced wholesale |
| PATCH | `/{id}/status` | Recruiter | Changes status (`Draft`, `Published`, `Closed`, `Cancelled`) |
| DELETE | `/{id}` | Recruiter | Cancels/archives the caller's job (soft) |
| GET | `/mine` | Recruiter | The caller's own jobs |
| POST | `/{id}/views` | none | Records a view (the handler still requires a logged-in user) |
| GET | `/saved` | JWT | Jobs the caller saved |
| POST | `/{id}/save` | JWT | Saves a job for the caller's candidate profile (no request body) |
| DELETE | `/{id}/un-save` | JWT | Removes a saved job |

Results are always restricted to `Published` jobs that are not deleted or archived and whose deadline has not passed. Location search uses NetTopologySuite `geography` distance in metres.

### Job applications: `api/v1/job-applications`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| POST | `/candidates/{candidateProfileId}` | JWT | Applies to a job (`jobId`, `candidateCvId`, `description`) |
| GET | `/candidates/{candidateProfileId}` | JWT | The caller's applications, paged (`search`, `orderBy`, `orderDesc`) |
| GET | `/candidates/{candidateProfileId}/{applicationId}` | JWT | One of the caller's applications |
| PUT | `/candidates/{candidateProfileId}/{applicationId}` | JWT | Updates the caller's application |
| PATCH | `/candidates/{candidateProfileId}/{applicationId}/cancel` | JWT | Cancels the caller's application |
| GET | `/jobs/{jobId}` | Recruiter | All applications for a job the caller owns, paged |
| PATCH | `/{applicationId}/status` | Recruiter | Moves an application through the status machine |
| PATCH | `/{applicationId}/close` | Recruiter | Closes an application |

Recruiters may set `UnderReview`, `InterviewScheduled`, `Accepted` or `Rejected`. Allowed transitions: `Applied → UnderReview | InterviewScheduled | Accepted | Rejected`; `UnderReview → InterviewScheduled | Accepted | Rejected`; `InterviewScheduled → Accepted | Rejected`. Anything else is refused.

### Chat: `api/v1/chats` and `api/v1/chats/{chatId}/messages`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| POST | `/` | User, Recruiter | Creates (or returns) the chat for an application; only that candidate and that recruiter may call it |
| GET | `/mine` | User, Recruiter | The caller's chats, paged |
| GET | `/{chatId}` | User, Recruiter | One chat |
| GET | `/{chatId}/messages` | User, Recruiter | Messages, paged (`page`, `pageSize`) |
| POST | `/{chatId}/messages` | User, Recruiter | Sends a message (text and/or an attachment id); participant-only |
| PATCH | `/{chatId}/messages/read` | User, Recruiter | Marks the caller's unread messages as read |

### Notifications: `api/v1/notifications`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| GET | `/mine` | User, Recruiter, Admin | The caller's notifications (`page`, `pageSize`, `unreadOnly`) |
| GET | `/unread-count` | User, Recruiter, Admin | Unread count |
| PATCH | `/{notificationId}/read` | User, Recruiter, Admin | Marks one as read |
| PATCH | `/read-all` | User, Recruiter, Admin | Marks all as read |
| DELETE | `/{notificationId}` | User, Recruiter, Admin | Deletes one |

### Skills: `api/v1/skills`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| POST | `/` | Admin, Recruiter | Creates a skill (`name`, `description`, `skillCategoryId`) |
| PUT | `/{Id}` | Admin, Recruiter | Updates a skill |
| PATCH | `/{Id}/remove` | Admin, Recruiter | Removes a skill |
| GET | `/` | JWT | Paged list (`page`, `pageSize`, `search`; defaults 1, 10, none) |
| GET | `/{Id}` | JWT | One skill |

### Users: `api/v1/users`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| GET | `/` | Admin | All users, paged (`page`, `pageSize`, `search`) with rate limit `Users`, 30/min. Exposed as both v1 and v2 |
| GET | `/{userId}` | JWT | One user (any signed-in user can read any id, see gaps) |
| PUT | `/{userId}` | JWT | Updates a user's name and address (any signed-in user can edit any id, see gaps) |
| DELETE | `/{userId}` | Admin | Deletes a user |

### HR profiles: `api/v1/hrprofile`

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| GET | `/` | Recruiter | The caller's company profile |
| PUT | `/` | Recruiter | Updates it |
| POST | `/logo` | Recruiter | Uploads a company logo (`multipart/form-data`, rate limit `Upload`) |

---

## Response conventions

Successful handler results use one envelope:

```json
{
  "isSuccess": true,
  "message": "Job application submitted successfully.",
  "data": { "...": "..." },
  "error": null,
  "errors": []
}
```

Paged endpoints return `items` plus `pagination` instead of `data`:

```json
{
  "isSuccess": true,
  "message": "...",
  "items": [ "..." ],
  "pagination": { "page": 1, "pageSize": 10, "totalCount": 42, "totalPages": 5 }
}
```

Failures are RFC 7807 problem details with `application/problem+json`:

```json
{
  "status": 400,
  "title": "Validation failed",
  "detail": "...",
  "instance": "/api/auth/register",
  "type": "https://httpstatuses.io/400",
  "code": "Validation.Failed",
  "traceId": "0HN...",
  "errors": { "Email": ["Email is required."] }
}
```

Status codes in use: 200, 201, 202 (CV upload), 400, 401, 403, 404, 409, 429 (rate limited, with `Retry-After`), 500.

Failures from the user, chat, message and notification endpoints go through the same mapping, so a missing record comes back as 404 and a refused change as 403 or 409, rather than a 200 or 400 carrying the raw envelope.

Rate limiting is a global fixed window of 100 requests per minute per IP, plus four named policies keyed as shown: `Auth` (10/min per IP, on the whole auth controller), `Upload` (5/min per user, on CV and logo upload), `Users` (30/min per user, on user and HR-profile reads/writes) and `Recruiter` (60/min per user, defined but not attached to any action yet).

---

## Known gaps / next steps

These are real, visible in the code today, and worth fixing before anyone calls this finished.

**The ATS part is not implemented.** `AtsAnalysis` and `RequirementMatch` exist with a full configuration, and `JobRequirements` carries `Weight`, `IsRequired` and `ExpectedValue`, but no handler creates an analysis when an application is submitted. `AtsScore`, `Decision`, `FinalScore` and the match rows are never written, and no endpoint exposes them. The CV text that extraction produces is stored and never read by anything else, so scoring is the natural next step: match extracted text against the job's requirements and fill these tables.

**Dead schema.** These entities are configured and migrated but have no endpoint, handler or service using them: `Interview`, `JobRecommendation`, `CandidateRecommendation`, `MatchingHistory`, `SMSNotification`, `SearchHistory`, `CandidateView`, `IdempotencyRecord`. Recommendations, interviews and SMS are modelled, not built. Idempotency in particular is only a table: no middleware or filter reads it, so retried POSTs are not deduplicated.

**No way to create the data a job depends on.** There is no controller for `JobCategory` and no seed data, yet `CreateJob` requires a valid `JobCategoryId`, so a fresh database cannot post a job until a row is inserted by hand. `SkillCategory` has the same problem: skills reference a category id that nothing in the API creates.

**Logged-in candidates get an empty job list.** In `GetJobsHandler` the predicate ends with `!userId.HasValue || (recruiterId.HasValue && job.HrProfileId == recruiterId.Value)`. For an authenticated non-recruiter, `recruiterId` is null, so every row is filtered out. Anonymous visitors see jobs; signed-in candidates see nothing. The recruiter branch was probably meant to be an `else` of the anonymous branch.

**Search options that do nothing.** `sortBy` is accepted and ignored (results are always ordered by `CreatedAt` descending), and the DTO itself notes that `Jobs` has no salary fields, so there is no salary filter or sort.

**`POST /api/jobs/{id}/views` contradicts itself.** The action is `[AllowAnonymous]` but the handler returns "Authentication is required." for anonymous callers. The de-duplication is also per job rather than per user, so only the first view of a job is ever recorded.

**OCR will not run as committed.** `ExtractWithOCR` throws if the `tessdata` directory does not exist, and no `tessdata` folder or `eng.traineddata` file is in the repository, so scanned PDFs and images fail extraction. There is a second issue on that path: when a PDF yields no text, `CvExtractionJob` passes the PDF bytes to the image OCR engine, which expects image bytes, so scanned PDFs fail rather than OCR.

**`migration.sql` is stale.** It belongs to an older schema: it records migrations `20260922215224_InitialCreate` and `20260926155712_UpdateTables` (neither exists anymore) and creates 13 tables instead of the current 42. Use `dotnet ef database update` and consider deleting the file.

**`GET` and `PUT /api/users/{userId}` have no ownership check.** Both only require a bearer token. `UserService.GetUserByIdAsync` and `UpdateUserAsync` look the user up by the id in the route and never compare it with the caller, so any signed-in account can read another user's email, full name, address and status, or overwrite their name and address. Restrict them to self-or-admin.

**Smaller items.**

- `POST /api/auth/logout` has no `[Authorize]`; it works from the refresh token alone, which is fine, but it is inconsistent with the rest of the auth controller.
- Swagger is Development-only and served at the app root; the `.http` file still contains the template `weatherforecast` request.
- `GET /api/users` carries both `[ApiVersion("1.0")]` and `[ApiVersion("2.0")]`, so Swagger publishes a v2 document that contains that single endpoint. Either move the list properly to v2 or drop the extra attribute.
- The `Recruiter` rate-limit policy is configured but never applied to an action.
- `GenerateJwtToken` adds `JwtRegisteredClaimNames.Email` twice (once for the email, once for the user name), so the token carries two `email` claims. Harmless while `UserName == Email`, but the second one was probably meant to be a different claim type.
- `Program.cs` builds `ValidIssuer` and `ValidAudience` with `builder.Configuration.GetSection(jwtOptions.Issuer).ToString()` instead of the setting values themselves. If that call resolves to an empty string, issuer/audience validation will reject every bearer token with a 401. Worth checking first if authenticated calls fail in a fresh environment.
- `POST /api/auth/verify-email` accepts a code for any purpose (`EmailVerification` is not checked), unlike reset-password which filters by purpose.
- There is no test project in the repository, and no Dockerfile or CI workflow.
- A second `appsettings.json` sits at the repository root with an incomplete `RoleSeed` block. It is not loaded; delete it to avoid confusion.
