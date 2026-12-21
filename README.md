# HireSense

A job portal API built with ASP.NET Core Web API and Clean Architecture.

HireSense is a backend for a job board: a candidate builds a profile, uploads a CV and applies with it; a
recruiter registers a company profile, posts jobs and moves applications through a hiring pipeline; the two
sides can talk about a single application in a chat. It is written the way I build services now: a domain model
that owns its own rules, one handler per use case, a result type instead of exceptions for expected failures, and
infrastructure wired in from the outside rather than reached for from the inside.

The repository is named after the ATS checker it was meant to become, and the schema carries the whole ATS model,
but the scoring code is not written yet. What runs today is the portal itself. The status column below says which
is which, and the [roadmap](#roadmap) lists what is still missing.

| Area | Scope | Status |
|---|---|---|
| Accounts and auth | Register as candidate, recruiter or admin, email code, JWT plus rotating refresh token, reset and change password, revoke | Done |
| Candidate profiles | One profile per account with skills, experience, education, certifications, preferences and a photo | Done |
| CV upload | PDF/DOCX/DOC with signature checks, duplicate detection, Supabase storage, background text extraction | Done |
| Jobs | Recruiter posting with requirements, status lifecycle, public search with filters and a radius, deadline auto-close | Done |
| Applications | Apply with a CV, fixed status machine, rejection reasons, notifications | Done |
| Chat | One conversation per application, messages, read receipts | Done |
| Notifications | In-app notifications plus queued email through Hangfire and SMTP | Done |
| ATS scoring | Requirement matching and a score per application | Entities modelled, no scoring code |
| Recommendations, interviews, SMS | Matching tables, interview records, SMS records | Entities modelled, no endpoints |
| Idempotent requests | `IdempotencyRecord` with a unique key | Table only, nothing reads it |

## Table of contents

- [Stack](#stack)
- [Solution layout](#solution-layout)
- [Architecture](#architecture)
- [Domain model](#domain-model)
- [Identity and tokens](#identity-and-tokens)
- [Candidate profiles and CVs](#candidate-profiles-and-cvs)
- [Jobs](#jobs)
- [Applications](#applications)
- [Chat and notifications](#chat-and-notifications)
- [ATS scoring](#ats-scoring)
- [Endpoints](#endpoints)
- [Request and response examples](#request-and-response-examples)
- [Caching](#caching)
- [Errors and status codes](#errors-and-status-codes)
- [Configuration](#configuration)
- [Running locally](#running-locally)
- [Tests](#tests)
- [Roadmap](#roadmap)
- [Placeholders](#placeholders)
- [Author](#author)

## Stack

| Area | Choice |
|---|---|
| Runtime | .NET 10 (`net10.0`), nullable reference types enabled |
| Web | ASP.NET Core Web API, controllers, `System.Text.Json` with default settings |
| Messaging | MediatR 14.2.0 (requests, handlers, pipeline behaviors) |
| Validation | FluentValidation 12.1.1 through a MediatR behavior |
| Mapping | AutoMapper 16.3.0 |
| Data | EF Core 10.0.12, SQL Server provider, NetTopologySuite for `geography`, code-first migrations |
| Identity | ASP.NET Core Identity, `IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>` |
| Auth | JWT bearer (HS256), refresh tokens hashed with BCrypt (`BCrypt.Net-Core`) |
| Background jobs | Hangfire 1.8.25 on SQL Server storage |
| Caching | Redis via StackExchange.Redis 2.7.27 |
| File storage | Supabase Storage through `AWSSDK.S3` 4.0.104.1 (S3-compatible endpoint) |
| Email | FluentEmail 3.0.2 over SMTP (Gmail by default) |
| Documents | UglyToad.PdfPig 1.7.0, DocumentFormat.OpenXml 3.5.1, Tesseract 5.2.0 |
| API surface | API versioning in the URL (`Asp.Versioning.Mvc` 10.2.1), Swagger 10.2.3 in Development |
| Resilience | Fixed-window rate limiting, CORS policy, global exception handling |
| Load testing | NBomber 6.7.1 |
| Tests | none in the repository, see [Tests](#tests) |

Package versions are centralised in `Directory.Packages.props`.

## Solution layout

The solution file is `ATS_Checker_Job_Application_Web_Service.slnx` (the XML solution format) and contains five
projects:

```text
ATS_Checker_Job_Application_Web_Service.slnx
│
├── ATS_Checker_Job_Application_Web_Service/   API layer - HTTP only
│   ├── Configurations/                        CorsOptions, ConfigureSwaggerOptions
│   ├── Controllers/                           Auth, Candidates, Jobs, JobApplication, Chats,
│   │                                          Messages, Notifications, Skills, Users, HrProfile
│   ├── Extensions/                            ResultExtensions (Result -> ActionResult / ProblemDetails)
│   ├── Hangfire/                              HangfireDashboardAuthorizationFilter
│   ├── Middleware/                            GlobalExceptionMiddleware
│   ├── Properties/                            launchSettings.json (5175 / 7272)
│   ├── RateLimiting/                          policies, settings, fixed-window setup
│   ├── Program.cs
│   └── appsettings.json                       the file that actually loads
│
├── JobApplication.Application/                Use cases - no EF, no HTTP types it does not need
│   ├── Behaviors/                             ValidationBehavior
│   ├── Common/Errors/                         Error, ErrorType, ErrorCatalog
│   ├── Common/Models/                         ModelConstants (every column length in one place)
│   ├── Features/
│   │   ├── Auth/                              Register, RegisterRecruiter, RegisterAdmin, Login,
│   │   │                                      VerifyEmail, RefreshToken, Logout, ForgotPassword,
│   │   │                                      ResetPassword, ChangePassword, RevokeUser, UnRevokeUser
│   │   ├── Candidate/                         Create, Update, GetMine, GetById, GetCandidates,
│   │   │                                      ArchiveCandidate, UploadCandidateCv
│   │   ├── Jobs/                              Create, Update, Delete, ChangeStatus, GetById, GetJobs,
│   │   │                                      GetMyJobs, GetSavedJobs, SaveJob, RemoveSavedJob, RecordJobView
│   │   ├── JobApplication/                    Create, Update, Cancel, Close, ChangeStatus, GetJobApplications,
│   │   │                                      GetCandidateJobApplicationById, GetUserJobApplications
│   │   ├── Chat/                              CreateChat, GetMyChats, GetChatById
│   │   ├── Messages/                          SendMessage, GetChatMessages, MarkMessagesRead
│   │   ├── Notifications/                     GetMyNotifications, GetUnreadNotificationCount,
│   │   │                                      MarkNotificationAsRead, MarkAllNotificationsAsRead, Delete
│   │   ├── Skills/                            Create, Update, Delete, GetSkills, GetSkillById
│   │   ├── Users/                             GetUsers, GetUserById, UpdateUser, DeleteUser
│   │   └── HrProfile/                         GetHrProfile, UpdateHrProfile, UploadCompanyLogo
│   ├── Interfaces/                            IUnitOfWork, IGenericRepository, IApplicationCache,
│   │                                          IFileStorageService, IEmailNotificationQueue, ...
│   ├── Mapping/                               AutoMapper profiles
│   ├── Patterns/                              Result, GenericResult<T>, PaginatedResult<T>
│   ├── Resources/                             ErrorMessages.resx
│   ├── Services/                              ExtractPDFText, ExtractDOCXText, ExtractWithOCR,
│   │                                          NormalizeContentTextService, JobApplicationEventNotifier
│   └── DependencyInjection_Application.cs
│
├── JobApplication.Domain/                     Entities, enums, factories
│   ├── Entities/                              35 entities, 18 of them sharing baseClass
│   ├── Enums/                                 statuses, types, levels
│   ├── Exceptions/                            DomainValidationException
│   └── Factories/                             IModelFactory + ModelFactory
│
├── JobApplication.Infrastructure/             Everything that talks to the outside
│   ├── Identity/                              ApplicationUser
│   ├── Migrations/                            Three migrations + model snapshot
│   ├── Persistence/
│   │   ├── Configurations/                    One IEntityTypeConfiguration per entity
│   │   ├── AppDbContext.cs
│   │   ├── AppDbContextFactory.cs             design-time factory for dotnet ef
│   │   ├── GenericRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Security/                              JwtSettings
│   ├── Services/                              Auth, tokens, users, cache, storage, email,
│   │   │                                      CV extraction, deadline closing, admin bootstrap
│   │   ├── Email/                             OtpEmailHtmlBuilder
│   │   └── Storage/                           Supabase S3 client, file validator
│   ├── Settings/                              SMTP, OCR, cache, role-seed options
│   ├── migration.sql                          stale hand export, see the roadmap
│   └── DependencyInjection_Infrastructure.cs
│
└── LoadTesting/                               NBomber scenario
```

Dependencies point inwards only: `Domain` references nothing but NetTopologySuite, `Application` references
`Domain`, `Infrastructure` references `Application` and `Domain`, and the API project references `Application`
and `Infrastructure` to compose them.

## Architecture

| Layer | Owns | Does not own |
|---|---|---|
| Domain | Invariants, state transitions, enum vocabularies, entity construction through the factory | Persistence, HTTP, DI |
| Application | One handler per use case, DTOs, validators, the error catalogue, cache keys | SQL, EF specifics, token mechanics |
| Infrastructure | EF Core, Identity stores, JWT creation, hashing, cache, storage, SMTP, OCR | Business rules |
| API | Routing, versioning, authorization attributes, HTTP status codes, ProblemDetails shaping | Business decisions |

Three things are deliberate:

- **Handlers never touch `DbContext`.** They go through `IUnitOfWork` and `IGenericRepository<T>`, and reads are
  projected into a DTO inside the query rather than loading a full entity graph.
- **Entities are never constructed by handlers.** `IModelFactory` creates them and stamps the audit columns, so
  the clock and the actor are written in one place.
- **Expected failures are values.** Handlers return `GenericResult<T>` or `PaginatedResult<T>`; validation is the
  one exception, thrown by the behavior and rendered by the middleware.

The request pipeline, as it is actually wired in `Program.cs`:

```mermaid
flowchart TD
    A[HTTP request] --> B[UseHttpsRedirection]
    B --> C[GlobalExceptionMiddleware]
    C --> D[UseRouting]
    D --> E[UseRateLimiter<br/>global / auth / upload / users]
    E --> F[UseAuthentication<br/>JWT bearer]
    F --> G[UseAuthorization<br/>roles]
    G --> H[Controller]
    H --> I[IMediator.Send]
    I --> J[ValidationBehavior<br/>FluentValidation]
    J -->|invalid| K[ValidationException]
    J -->|valid| L[Handler]
    L --> M[IUnitOfWork / IGenericRepository]
    L --> N[IApplicationCache]
    L --> O[Notification + email queue]
    M --> P[(SQL Server)]
    N --> Q[(Redis)]
    O --> R[Hangfire job]
    R --> S[SMTP]
    K --> T[ProblemDetails 400]
    L --> U[GenericResult / PaginatedResult]
    U --> V[200 / 201 / 202]
```

The Hangfire dashboard is mapped separately at `/hangfire` behind its own authorization filter, after
`UseAuthorization` and before `MapControllers`.

## Domain model

Ten entities carry the runtime behaviour. The rest are supporting records (skills, categories, media, saved jobs,
views, refresh tokens, verification codes) and the ATS tables described later.

```mermaid
erDiagram
    ApplicationUser ||--o| CandidateProfile : "has one"
    ApplicationUser ||--o| HrProfile : "has one"
    CandidateProfile ||--o{ CandidateCVs : "uploads"
    CandidateCVs ||--o| CandidateCvExtraction : "text extracted into"
    HrProfile ||--o{ Jobs : "posts"
    Jobs ||--o{ JobRequirements : "requires"
    CandidateProfile ||--o{ JobApplications : "applies with"
    Jobs ||--o{ JobApplications : "receives"
    JobApplications ||--o| AtsAnalysis : "scored by"
    AtsAnalysis ||--o{ RequirementMatch : "explains"
    JobApplications ||--o| Chat : "opens"
    Chat ||--o{ Message : "contains"

    CandidateProfile {
        Guid Id PK
        Guid UserId
        string Title
        string Description
        int YearsOfExperience
        string Location
        Guid ProfileImageId
    }
    CandidateCVs {
        Guid Id PK
        Guid CandidateProfileId FK
        string OriginalFileName
        string StoragePath
        string ContentType
        long FileSize
        string FileHash
        string ProcessingStatus "Uploaded, Processing, Processed, Failed"
    }
    CandidateCvExtraction {
        Guid Id PK
        Guid CandidateCvId FK
        string Status "Pending, Processing, Completed, Failed"
        string ExtractedText
        string ErrorMessage
    }
    HrProfile {
        Guid Id PK
        Guid UserId
        string Name
        string CompanyName
        string CompanyWebsite
        string CompanyLogoPath
        string CompanyIndustry
        string CompanySize
        string CompanyLocation
        string CompanyType
    }
    Jobs {
        Guid Id PK
        Guid HrProfileId FK
        Guid JobCategoryId FK
        string Title
        string Description
        string Location
        double Latitude
        double Longitude
        geometry LocationPoint
        DateTime ApplicationDeadlineUtc
        string employmentType "FullTime, PartTime, Internship, Contract, Freelance"
        string jobStatus "Draft, Published, Closed, Cancelled"
    }
    JobRequirements {
        Guid Id PK
        Guid JobId FK
        Guid SkillId
        string RequirementType
        string Name
        bool IsRequired
        decimal Weight
        string ExpectedValue
    }
    JobApplications {
        Guid Id PK
        Guid JobId FK
        Guid CandidateProfileId FK
        Guid CandidateCvId FK
        string Status
        DateTime AppliedAtUtc
        string RejectionReason
        string CoverLetter
    }
    AtsAnalysis {
        Guid Id PK
        Guid JobApplicationId FK
        decimal AtsScore
        decimal RequirementsScore
        decimal FinalScore
        string Decision "Pending, Recommended, NotRecommended, NeedsReview"
        int MatchedRequirementsCount
        int MissingRequirementsCount
    }
    RequirementMatch {
        Guid Id PK
        Guid AtsAnalysisId FK
        Guid JobRequirementId FK
        string Result "Matched, PartiallyMatched, Missing, NotApplicable"
        decimal Score
        string Evidence
    }
    Chat {
        Guid Id PK
        Guid CandidateProfileId FK
        Guid HrProfileId FK
        Guid JobApplicationId FK
        DateTime CreatedAt
        DateTime LastMessageAt
    }
    Message {
        Guid Id PK
        Guid ChatId FK
        Guid SenderId
        string Content
        Guid MediaFileId
        bool IsRead
        DateTime SentAt
    }
```

`baseClass` carries the audit and soft-delete columns that 18 of the 35 entities share: `IsActive`,
`IsArchived`, `IsDeleted`, `DeletedAt`, `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`, `CreatedByIp`,
`UpdatedByIp`, `DeletedBy`, `DeletedByIp` and `RowVersion`, plus `MarkUpdated`, `MarkArchived` and `MarkDeleted`
so a handler never assigns those fields directly. The entities that do not inherit it are the ones with their own
identity or lifetime: `CandidateCVs`, `CandidateCvExtraction`, `Chat`, `ChatParticipant`, `Message`,
`RefreshToken`, `VerificationCode`, `SavedJobs`, `JobView`, `CandidateView`, `MatchingHistory`, `SearchHistory`,
`JobRecommendation`, `SkillCategory`, `IdempotencyRecord`, `EmailNotification` and `CandidateRecommendation`.

Reads exclude soft-deleted and archived rows explicitly in every handler predicate rather than through a global
query filter, so a query that needs to see them can. Deleting is a soft operation in the domain: a job is
cancelled, a candidate profile is archived, and the row stays. The one hard delete is
`DELETE /api/v1/users/{userId}`, which removes the Identity user through `UserManager`.

## Identity and tokens

`ApplicationUser : IdentityUser<Guid>` adds the columns the API needs:

```csharp
public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsRevoked { get; set; }
}
```

Roles are `IdentityRole<Guid>` and are seeded in the model with fixed ids (`User`, `Admin`, `Recruiter`), so they
arrive with the first migration:

| Role | Purpose |
|---|---|
| `User` | A candidate: profile, CVs, applications, saved jobs, chat |
| `Recruiter` | Owns a company profile, posts jobs, sees and moves the applications to those jobs |
| `Admin` | Creates other admins, lists users, revokes accounts, manages skills |

The password policy is set explicitly rather than left at defaults: minimum length 8, at least one uppercase
letter, digits and lowercase letters not required, non-alphanumeric not required, unique email required, lockout
after 5 failed attempts for 10 minutes.

```csharp
options.Password.RequiredUniqueChars = 0;
options.Password.RequireNonAlphanumeric = false;
options.Password.RequiredLength = 8;
options.Password.RequireDigit = false;
options.Password.RequireLowercase = false;
options.Password.RequireUppercase = true;
options.User.RequireUniqueEmail = true;
```

Registration never logs the user in. It creates the account, assigns the role, writes a six-digit code hashed with
BCrypt and expires it in five minutes, then queues an email:

```csharp
var rawCode = new Random().Next(100000, 999999).ToString();
var hashed = await passwordHasher.HashTokenAsync(rawCode, cancellationToken);

var codeRecord = _modelFactory.CreateVerificationCode(
    user.Id,
    request.Email,
    hashed,
    VerificationCodePurpose.EmailVerification,
    DateTime.UtcNow.AddMinutes(5));

await unitOfWork.Repository<VerificationCode>().AddAsync(codeRecord, cancellationToken);
await unitOfWork.SaveChangesAsync(cancellationToken);
```

A recruiter registration also creates its `HrProfile` in the same unit of work, which is why the company fields
are part of that request and not a separate call.

Login refuses a revoked or inactive account and an unconfirmed email, each with its own error code, and only then
issues tokens. Claims written into the access token:

| Claim | Value |
|---|---|
| `sub` | user id |
| `email` | user email |
| `name` | full name |
| `ClaimTypes.NameIdentifier` | user id, so `FindFirstValue(ClaimTypes.NameIdentifier)` works everywhere |
| `ClaimTypes.Role` | the user's single role |

Lifetimes come from `JwtSettings`: `ExpiryMinutes` 5 for the access token and `RefreshTokenExpiryDays` 7 for the
refresh token, with `ClockSkew = TimeSpan.Zero` on validation so a token is expired when it says it is.

Refresh tokens are stored, not trusted:

- The raw token is never stored. `IPasswordHasher.HashTokenAsync` hashes it with BCrypt and only the hash goes
  into `RefreshTokens.TokenHash`.
- The client receives `"{id}.{rawToken}"`, so a refresh is a primary key read followed by a hash verification.
- Rotation is real: the presented row is revoked and a new one is issued in the same `SaveChangesAsync`.

```csharp
stored.Revoke(DateTime.UtcNow);

var newRaw = await _jwtGenerator.GenerateRefreshTokenAsync(user.Id.ToString(), user.Email!, user.UserName, user.FullName, role, cancellationToken);
var hashed = await passwordHasher.HashTokenAsync(newRaw, cancellationToken);
var newRefresh = _modelFactory.CreateRefreshToken(hashed, DateTime.UtcNow.AddDays(7), user.Id);

await unitOfWork.Repository<RefreshToken>().EditAsync(stored, cancellationToken);
await unitOfWork.Repository<RefreshToken>().AddAsync(newRefresh, cancellationToken);
await unitOfWork.SaveChangesAsync(cancellationToken);
```

Resetting a password invalidates every unused reset code for that email first, writes a new one, and on success
revokes every active refresh token for the user, so an old session cannot outlive the reset. Changing a password
does the same and emails a notice. Revoking an account from the admin endpoints sets `IsRevoked` and `IsActive`
and revokes its tokens; unrevoking restores both flags.

## Candidate profiles and CVs

A candidate profile is created once per account: the handler refuses a second one with
"A candidate profile already exists for this account." The create and update payloads carry the whole profile in
one request, including the nested collections:

```text
POST /api/v1/candidates                      multipart/form-data
  Title, Description, YearsOfExperience, Location
  profileImage                               optional file
  Skills[]                                   SkillId, ProficiencyLevel, YearsOfExperience
  Experiences[]                              JobTitle, CompanyName, Location, StartDate, EndDate, IsCurrent, Description
  Educations[]                               InstitutionName, Degree, FieldOfStudy, StartDate, EndDate, GradeOrGpa, Description
  Certifications[]                           Name, IssuingOrganization, IssueDate, ExpirationDate, CredentialId, CredentialUrl
  Preference                                 MinimumMatchScore, PreferredLocation, RemoteOnly, Min/MaxYearsOfExperience, NotificationEnabled
```

A profile image is capped at 2 MB and limited to `jpg`, `jpeg`, `png` and `webp`.

### CV upload

`POST /api/v1/candidates/mine/cvs` takes a single `file` part and answers `202 Accepted`, because the text is
extracted later. Four checks run before anything is stored:

| Check | Rule |
|---|---|
| Extension | `.pdf`, `.docx` or `.doc` |
| MIME type | `application/pdf`, `application/msword`, `application/vnd.openxmlformats-officedocument.wordprocessingml.document` |
| Size | 5 MB |
| Signature | the first bytes must match the extension: `%PDF`, `PK` for DOCX, `D0 CF 11 E0` for the old DOC format |

The signature check exists because an extension is only a claim:

```csharp
private static bool IsPdfSignature(byte[] header)
{
    return header.Length >= 4 &&
           header[0] == 0x25 && // %
           header[1] == 0x50 && // P
           header[2] == 0x44 && // D
           header[3] == 0x46;   // F
}
```

Then the bytes are hashed with SHA-256 and compared against every stored `CandidateCVs.FileHash`. A duplicate is
rejected before the upload, so the same file cannot fill the bucket twice. The file goes to Supabase under
`CandidateCV/{folder}/{guid}_{filename}`, and two rows are written in one save: the CV and its extraction record.

If the database save fails, the uploaded object is deleted again; if the Hangfire enqueue fails, the CV row is
marked failed and the extraction row keeps the reason instead of sitting in `Processing` forever.

### Text extraction

`CvExtractionJob` runs on Hangfire with `[AutomaticRetry(Attempts = 3)]`:

1. Reads only `StoragePath` and `OriginalFileName`, projected, so no entity graph is loaded.
2. Marks the extraction `Processing` and saves before doing the work.
3. Downloads the object and picks an extractor by extension: PdfPig for PDF, OpenXML for DOCX and DOC, Tesseract
   for images.
4. Falls back to OCR when a PDF produced no text, then writes `ExtractedText` and flips the CV row to `Processed`
   with a set-based `ExecuteUpdateAsync`.
5. On any exception, marks both rows failed with the message and rethrows so Hangfire schedules the retry.

```csharp
if (fileExtension == ".pdf" && _validator.IsPdfNeedsOcr(extractedText))
    extractedText = _ocrService.ExtractTextFromImage(fileBytes);

extraction.Complete(extractedText);
```

The extracted text is stored and nothing reads it yet. It is the input the ATS scoring would need, which is why
that step is the first item on the roadmap.

## Jobs

A job belongs to one recruiter profile and one category. Creating one requires an existing `HrProfile` for the
caller and a category that exists, and the requirements list is mapped into `JobRequirements`:

| Input | Stored as |
|---|---|
| `SkillId` present | `RequirementTypes.Skill`, `Name` taken from the skill row |
| `SkillId` absent, `Description` present | `RequirementTypes.Experience`, `Name` taken from the description |
| `MinYearsExperience` | `ExpectedValue` as a string |
| `IsRequired` | `IsRequired` |
| always | `Weight = 1` |

Every requirement gets weight 1 today; the column exists for scoring that has not been written. Updating a job
deletes its requirements and re-adds the submitted list, inside the same save.

Status is a lifecycle, not a free field: `Draft` on creation by default, `Published` to appear in search, `Closed`
when the deadline passes or the recruiter closes it, `Cancelled` when it is deleted. `DELETE /api/v1/jobs/{id}`
cancels the job and keeps the row, together with its applications.

### Search

`GET /api/v1/jobs` and `POST /api/v1/jobs/search` share one query object and one handler. Every filter is
optional and composed into a single predicate, which EF translates to SQL:

```csharp
Expression<Func<JobEntity, bool>> predicate = job =>
    !job.IsDeleted &&
    !job.IsArchived &&
     job.jobStatus == JobStatus.Published
    && (!job.ApplicationDeadlineUtc.HasValue || job.ApplicationDeadlineUtc > now)
    && (!f.JobCategoryId.HasValue || job.JobCategoryId == f.JobCategoryId.Value)
    && (!f.EmploymentType.HasValue || job.employmentType == f.EmploymentType.Value)
    && (keyword == null || job.Title.Contains(keyword) || (job.Description != null && job.Description.Contains(keyword)))
    && (string.IsNullOrWhiteSpace(f.Location) || job.Location.Contains(f.Location) || (job.Address != null && job.Address.Contains(f.Location)))
    && (f.SkillIds == null || f.SkillIds.Count == 0 || job.JobRequirements.Any(r => r.SkillId.HasValue && f.SkillIds.Contains(r.SkillId.Value)))
    && (searchPoint == null || (job.LocationPoint != null && job.LocationPoint.Distance(searchPoint) <= radiusMeters))
    && (!userId.HasValue || recruiterId.HasValue && job.HrProfileId == recruiterId.Value);
```

| Parameter | Matches |
|---|---|
| `keyword` | title or description, `Contains` |
| `jobCategoryId` | `JobCategoryId` |
| `employmentType` | the enum |
| `location` | location text or address text |
| `skillIds` | any requirement whose `SkillId` is in the list (send these as a JSON body, form/query binding of a list is awkward) |
| `latitude`, `longitude`, `radiusKm` | distance from `LocationPoint`, `25` to `200` km, all three or none |
| `sortBy` | accepted, currently ignored, results are always newest first |

Distance uses the `geography` column and NetTopologySuite, so `radiusMeters` is measured on the sphere rather than
in degrees:

```csharp
var searchPoint = f.Latitude.HasValue && f.Longitude.HasValue
    ? new Point(f.Longitude.Value, f.Latitude.Value) { SRID = 4326 }
    : null;
```

Only `Published` jobs that are not past their deadline come back, and the response carries
`isAcceptingApplications` per row so a client does not have to compare dates itself.

### Deadlines

When a job is created or updated as `Published` with a deadline, a delayed Hangfire job is scheduled for that
moment. When it fires, `JobDeadlineService.CloseIfExpiredAsync` re-reads the job and closes it only if the
deadline really has passed and it is still published, so an update that moved the deadline is not closed early by
the old schedule.

### Saved jobs

`POST /api/v1/jobs/{id}/save` and `DELETE /api/v1/jobs/{id}/un-save` work on the caller's candidate profile and
refuse a duplicate save. `GET /api/v1/jobs/saved` returns the caller's saved jobs, and every job list carries
`isSavedByCurrentUser`, computed from one query over the caller's saved ids rather than a check per row.

## Applications

Applying is where most of the rules live, and all of them are checked in the handler before anything is written:

| Rule | Failure |
|---|---|
| The candidate profile in the URL belongs to the caller | "The candidateId profile in the URL does not belong to the authenticated user." |
| The job exists, is `Published`, not deleted, not archived, and not past its deadline | "The job is unavailable or no longer accepting applications." |
| The CV belongs to that candidate profile | "The selected CV does not belong to this candidate profile." |
| The candidate has not already applied to this job with a live application | "This candidateId has already applied for this job." |

A unique index `UX_JobApplications_JobId_CandidateProfileId` backs the duplicate rule in the database, because two
simultaneous requests can both pass the check.

The description is the cover letter: required, trimmed, at most 1000 characters in the validator (the column
itself allows 4000).

The status machine is a method on the handler, so a recruiter cannot jump a candidate straight from `Applied` to
`InterviewScheduled` and back:

```csharp
private static bool CanTransition(JobApplicationStatus current, JobApplicationStatus next) => current switch
{
    JobApplicationStatus.Applied => next is JobApplicationStatus.UnderReview
        or JobApplicationStatus.InterviewScheduled
        or JobApplicationStatus.Accepted
        or JobApplicationStatus.Rejected,
    JobApplicationStatus.UnderReview => next is JobApplicationStatus.InterviewScheduled
        or JobApplicationStatus.Accepted
        or JobApplicationStatus.Rejected,
    JobApplicationStatus.InterviewScheduled => next is JobApplicationStatus.Accepted
        or JobApplicationStatus.Rejected,
    _ => false
};
```

Only the recruiter who owns the job may change a status, and only to `UnderReview`, `InterviewScheduled`,
`Accepted` or `Rejected`; the validator rejects anything else before the handler runs. A rejection stores the
reason, which is the only field that reaches the candidate's notification.

The candidate can cancel their own application, and the recruiter can close one. Both end the conversation:
`CreateChat` refuses an application that is `Cancelled` or `Closed`.

Every one of these transitions writes an in-app notification and queues an email through
`JobApplicationEventNotifier`, which is a static helper rather than a service so the handler can call it with the
unit of work it already holds.

## Chat and notifications

A chat is created from an application, not from a user search: `POST /api/v1/chats` takes a `jobApplicationId`,
verifies the caller is either the candidate or the recruiter on that application, and returns the existing chat if
one is already there. Both users are written as `ChatParticipant` rows, which is what every later check uses.

Sending a message requires being a participant:

```csharp
if (!await _unitOfWork.Repository<ChatParticipant>().AnyAsync(
        participant => participant.ChatId == request.ChatId && participant.UserId == userId.Value,
        cancellationToken))
    return await Result.FailureAsync<MessageResponseDTO>("Chat not found or access denied.");
```

A message needs text, an attachment id, or both, and the validator caps the text at 5000 characters. Sending one
moves the chat's `LastMessageAt`, which is what `GET /api/v1/chats/mine` orders by. `PATCH
/api/v1/chats/{chatId}/messages/read` marks the caller's unread messages as read with a single `ExecuteUpdateAsync`.
`ChatParticipant.LastReadAtUtc` exists for the same purpose but nothing writes it yet.

Notifications are written by the same helper that queues the email: a `Notification` row for the in-app list and
an `EmailNotification` row whose `Id` is handed to Hangfire. Delivery is a separate job with its own retry policy:

```csharp
[AutomaticRetry(Attempts = 5, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
public async Task DeliverAsync(long emailNotificationId, CancellationToken cancellationToken)
```

It re-reads the row, skips it if it is already `Sent`, increments `RetryCount`, sends through FluentEmail, and
records `SentAtUtc` or the failure message. The `EmailNotification` row is the outbox, so a mail that could not be
delivered is visible in the database instead of disappearing with the request.

Every email is wrapped in the same HTML shell (`OtpEmailHtmlBuilder`) and its subject is prefixed with
`HireSense | ` unless it already starts with it.

## ATS scoring

The repository is named after this part, and this part is the one that is not written. What exists:

| Piece | State |
|---|---|
| `AtsAnalysis` (scores, decision, requirement counts) | entity, EF configuration, factory method |
| `RequirementMatch` (per-requirement result, score, evidence, reason) | entity, EF configuration, factory method |
| `JobRequirements` with `Weight`, `IsRequired`, `ExpectedValue` | created by the job handlers, weight always 1 |
| `AtsDescision` (`Pending`, `Recommended`, `NotRecommended`, `NeedsReview`) | defined |
| `MatchResult` (`Matched`, `PartiallyMatched`, `Missing`, `NotApplicable`) | defined |
| Extracted CV text | stored on `CandidateCvExtraction`, read by nothing |
| A handler that scores an application, an endpoint that returns the score | not implemented |

The intended shape is the one the schema already implies: when an application is created, match the extracted CV
text against that job's requirements, write one `RequirementMatch` per requirement, then write the `AtsAnalysis`
row that aggregates them. Because the extraction is already asynchronous, the scoring belongs in a background job
that runs after it, not in the request.

## Endpoints

All routes are versioned in the URL and live under `/api/v1`. Version `1.0` is the default and
`AssumeDefaultVersionWhenUnspecified` is on, so `/api/jobs` resolves to the same action as `/api/v1/jobs`, and
responses carry an `api-supported-versions` header.

### Authentication

| Method | Route | Access | Rate limit | Returns |
|---|---|---|---|---|
| `POST` | `/api/v1/auth/register` | anonymous | `auth` | `200` with `RegisterResponseDTO`, tokens empty until the email is confirmed |
| `POST` | `/api/v1/auth/register/recruiter` | anonymous | `auth` | `200`, same shape, creates the company profile too |
| `POST` | `/api/v1/auth/register/admin` | `Admin` | `auth` | `200`, same shape |
| `POST` | `/api/v1/auth/login` | anonymous | `auth` | `200` with `LoginResponseDTO` |
| `POST` | `/api/v1/auth/verify-email` | anonymous | `auth` | `200` |
| `POST` | `/api/v1/auth/refresh` | anonymous | `auth` | `200` with a new `LoginResponseDTO` |
| `POST` | `/api/v1/auth/forgot-password` | anonymous | `auth` | `200`, always the same message |
| `POST` | `/api/v1/auth/reset-password` | anonymous | `auth` | `200` |
| `POST` | `/api/v1/auth/change-password` | any authenticated user | `auth` | `200` |
| `POST` | `/api/v1/auth/logout` | anonymous (uses the refresh token) | `auth` | `200` |
| `POST` | `/api/v1/auth/revoke-user` | `Admin` | `auth` | `200` |
| `POST` | `/api/v1/auth/unrevoke-user` | `Admin` | `auth` | `200` |

`POST /api/auth/register` and `POST /api/auth/register/candidate` are the same action; both are mapped.

### Candidates

| Method | Route | Access | Rate limit | Returns |
|---|---|---|---|---|
| `POST` | `/api/v1/candidates` | any authenticated user | global | `201` with `CandidateResponseDTO`, `409` if a profile exists |
| `POST` | `/api/v1/candidates/mine/cvs` | `User` | `upload` | `202` with `CandidateCvResponseDTO` |
| `PUT` | `/api/v1/candidates/{id}` | `User`, own profile | global | `200` with `CandidateResponseDTO` |
| `DELETE` | `/api/v1/candidates/mine` | `User` | global | `200` with the archived id |
| `GET` | `/api/v1/candidates/mine` | `User` | global | `200` with `CandidateResponseDTO` |
| `GET` | `/api/v1/candidates` | `Recruiter`, `Admin` | global | `200` with a page of candidates |
| `GET` | `/api/v1/candidates/{id}` | `Recruiter`, `Admin` | global | `200` with `CandidateResponseDTO` |

`GET /api/v1/candidates` accepts `page`, `pageSize`, `search`, `orderBy` and `orderDesc`.

### Jobs

| Method | Route | Access | Returns |
|---|---|---|---|
| `GET` | `/api/v1/jobs` | anonymous | `200` with a page of `JobListItemsResponseDTO` |
| `POST` | `/api/v1/jobs/search` | anonymous | `200`, same result, filters in the body |
| `GET` | `/api/v1/jobs/{id}` | anonymous | `200` with `JobDetailsResponseDTO`, `404` if missing |
| `POST` | `/api/v1/jobs` | `Recruiter` | `201` with `Location` header and `JobDetailsResponseDTO` |
| `PUT` | `/api/v1/jobs/{id}` | `Recruiter`, own job | `200` with `JobDetailsResponseDTO` |
| `PATCH` | `/api/v1/jobs/{id}/status` | `Recruiter`, own job | `200` with `JobDetailsResponseDTO` |
| `DELETE` | `/api/v1/jobs/{id}` | `Recruiter`, own job | `200` with the job id, cancelled not removed |
| `GET` | `/api/v1/jobs/mine` | `Recruiter` | `200` with a page of the caller's jobs |
| `POST` | `/api/v1/jobs/{id}/views` | anonymous route, authenticated handler | `200` with the view count |
| `GET` | `/api/v1/jobs/saved` | any authenticated user | `200` with a page of saved jobs |
| `POST` | `/api/v1/jobs/{id}/save` | any authenticated user | `200`, no request body |
| `DELETE` | `/api/v1/jobs/{id}/un-save` | any authenticated user | `200` with the job id |

`POST /api/v1/jobs` takes `multipart/form-data` (`Title`, `Description`, `JobCategoryId`, `EmploymentType`,
`Address`, `Location`, `Latitude`, `Longitude`, `ApplicationDeadlineUtc`, `InitialStatus`, and `Requirements[i].*`).
`PUT` takes the same fields as JSON.

### Job applications

| Method | Route | Access | Returns |
|---|---|---|---|
| `POST` | `/api/v1/job-applications/candidates/{candidateProfileId}` | any authenticated user, own profile | `201` with `CreateJobApplicationResponseDTO` |
| `GET` | `/api/v1/job-applications/candidates/{candidateProfileId}` | any authenticated user, own profile | `200` with a page of applications |
| `GET` | `/api/v1/job-applications/candidates/{candidateProfileId}/{applicationId}` | any authenticated user, own profile | `200` with one application |
| `PUT` | `/api/v1/job-applications/candidates/{candidateProfileId}/{applicationId}` | any authenticated user, own profile | `200` with the updated application |
| `PATCH` | `/api/v1/job-applications/candidates/{candidateProfileId}/{applicationId}/cancel` | any authenticated user, own profile | `200` |
| `GET` | `/api/v1/job-applications/jobs/{jobId}` | `Recruiter`, own job | `200` with a page of applications |
| `PATCH` | `/api/v1/job-applications/{applicationId}/status` | `Recruiter`, own job | `200` with the new status |
| `PATCH` | `/api/v1/job-applications/{applicationId}/close` | `Recruiter`, own job | `200` with the new status |

The list endpoints accept `page`, `pageSize`, `search`, `orderBy` and `orderDesc`.

### Chat and messages

| Method | Route | Access | Returns |
|---|---|---|---|
| `POST` | `/api/v1/chats` | `User`, `Recruiter` | `200` with the chat, created or existing |
| `GET` | `/api/v1/chats/mine` | `User`, `Recruiter` | `200` with a page of chats |
| `GET` | `/api/v1/chats/{chatId}` | `User`, `Recruiter` | `200` with one chat |
| `GET` | `/api/v1/chats/{chatId}/messages` | `User`, `Recruiter` | `200` with a page of messages |
| `POST` | `/api/v1/chats/{chatId}/messages` | `User`, `Recruiter`, participant | `200` with `MessageResponseDTO` |
| `PATCH` | `/api/v1/chats/{chatId}/messages/read` | `User`, `Recruiter`, participant | `200` with the number marked |

### Notifications

| Method | Route | Access | Returns |
|---|---|---|---|
| `GET` | `/api/v1/notifications/mine` | `User`, `Recruiter`, `Admin` | `200` with a page (`page`, `pageSize`, `unreadOnly`) |
| `GET` | `/api/v1/notifications/unread-count` | `User`, `Recruiter`, `Admin` | `200` with the count |
| `PATCH` | `/api/v1/notifications/{notificationId}/read` | `User`, `Recruiter`, `Admin` | `200` |
| `PATCH` | `/api/v1/notifications/read-all` | `User`, `Recruiter`, `Admin` | `200` |
| `DELETE` | `/api/v1/notifications/{notificationId}` | `User`, `Recruiter`, `Admin` | `200` |

### Skills

| Method | Route | Access | Returns |
|---|---|---|---|
| `POST` | `/api/v1/skills` | `Admin`, `Recruiter` | `201` |
| `PUT` | `/api/v1/skills/{Id}` | `Admin`, `Recruiter` | `200` |
| `PATCH` | `/api/v1/skills/{Id}/remove` | `Admin`, `Recruiter` | `200` |
| `GET` | `/api/v1/skills` | any authenticated user | `200` with a page (`page`, `pageSize`, `search`) |
| `GET` | `/api/v1/skills/{Id}` | any authenticated user | `200` with one skill |

### Users and company profiles

| Method | Route | Access | Rate limit | Returns |
|---|---|---|---|---|
| `GET` | `/api/v1/users` | `Admin` | `users` | `200` with a page (`page`, `pageSize`, `search`) |
| `GET` | `/api/v1/users/{userId}` | any authenticated user | `users` | `200` with `UserResponseDTO` |
| `PUT` | `/api/v1/users/{userId}` | any authenticated user | `users` | `200` with `UserResponseDTO` |
| `DELETE` | `/api/v1/users/{userId}` | `Admin` | `users` | `200` |
| `GET` | `/api/v1/hrprofile` | `Recruiter` | `users` | `200` with `HrProfileResponseDTO` |
| `PUT` | `/api/v1/hrprofile` | `Recruiter` | `users` | `200` with `HrProfileResponseDTO` |
| `POST` | `/api/v1/hrprofile/logo` | `Recruiter` | `upload` | `200` with the stored logo path |

`GET /api/v1/users` is annotated with both `[ApiVersion("1.0")]` and `[ApiVersion("2.0")]`, so it also appears in a
v2 document. The other user endpoints are v1 only.

## Request and response examples

Every payload below matches the DTOs. Successful bodies are wrapped in the result envelope; only `value` or `data`
is reproduced here to keep the examples readable.

### Register, verify, log in

```http
POST /api/v1/auth/register
Content-Type: application/json
```

```json
{
  "fullName": "Ahmed Mohamed",
  "email": "candidate@example.com",
  "password": "Passw0rd",
  "address": "Faisal, Giza"
}
```

```json
{
  "isSuccess": true,
  "message": "If the email you provided exists, a verification code has been sent. Please check your inbox.",
  "data": {
    "id": "3f0a1b2c-4d5e-4f60-8a71-9b2c3d4e5f60",
    "fullName": "Ahmed Mohamed",
    "email": "candidate@example.com",
    "accessToken": "",
    "refreshToken": ""
  }
}
```

The tokens come back empty on purpose: the account cannot log in until the email is confirmed, so there is nothing
to hand out yet. The code arrives by email with the subject `HireSense | Verify your account.` and expires in five
minutes.

```http
POST /api/v1/auth/verify-email
Content-Type: application/json
```

```json
{ "email": "candidate@example.com", "code": "418302" }
```

```http
POST /api/v1/auth/login
Content-Type: application/json
```

```json
{ "email": "candidate@example.com", "password": "Passw0rd" }
```

```json
{
  "isSuccess": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "8f14e45f-ea4b-4c1d-9d0e-2f9d8a7c1b32.eyJhbGciOiJIUzI1NiIs..."
  }
}
```

The refresh token is `"{id}.{rawToken}"` and is sent back unchanged to `POST /api/v1/auth/refresh`, which revokes
the old row and returns a new pair.

### Upload a CV

```http
POST /api/v1/candidates/mine/cvs
Authorization: Bearer <candidate access token>
Content-Type: multipart/form-data; boundary=...

file=@Ahmed-Mohamed-CV.pdf
```

```json
{
  "isSuccess": true,
  "message": "CV uploaded. Text extraction has been queued and is processing in the background.",
  "data": {
    "id": "b21c3d4e-5f60-4a71-8b82-9c3d4e5f6071",
    "originalFileName": "Ahmed-Mohamed-CV.pdf",
    "contentType": "application/pdf",
    "fileSize": 117910,
    "processingStatus": 0,
    "uploadedAtUtc": "2026-12-21T20:04:11.482Z",
    "processedAtUtc": null
  }
}
```

`processingStatus` is the `CvProcesssingStatus` enum as a number: `0` Uploaded, `1` Processing, `2` Processed,
`3` Failed. Enum properties are serialized as integers because no `JsonStringEnumConverter` is registered, which
is worth knowing before writing a client.

### Create a job

```http
POST /api/v1/jobs
Authorization: Bearer <recruiter access token>
Content-Type: multipart/form-data; boundary=...
```

The fields below are shown as JSON for readability; `POST` binds them from the form, with the requirement list in
index notation (`Requirements[0].SkillId`, `Requirements[0].Description`, ...). `PUT /api/v1/jobs/{id}` takes the
same fields as a JSON body and does not change the job status.

```json
{
  "title": "Junior Backend Developer",
  "description": "C# and ASP.NET Core, Clean Architecture, EF Core.",
  "jobCategoryId": "7d3f1c2a-8b64-4e19-9a05-6f2c8d1b4e77",
  "employmentType": 0,
  "address": "Maadi, Cairo",
  "location": "Cairo",
  "latitude": 29.9602,
  "longitude": 31.2569,
  "applicationDeadlineUtc": "2027-01-15T00:00:00Z",
  "initialStatus": 1,
  "requirements": [
    { "skillId": null, "description": "C# and ASP.NET Core experience", "isRequired": true, "minYearsExperience": 1 },
    { "skillId": "5b2e9d7f-4a10-4f60-8a71-9b2c3d4e5f60", "description": null, "isRequired": false, "minYearsExperience": null }
  ]
}
```

`employmentType` and `initialStatus` are the `EmploymentType` and `JobStatus` enums as numbers:
`FullTime 0`, `PartTime 1`, `Internship 2`, `Contract 3`, `Freelance 4`, and `Draft 0`, `Published 1`, `Closed 2`,
`Cancelled 3`. A job created as `Draft` does not appear in search until its status is changed to `Published`.

### Apply

```http
POST /api/v1/job-applications/candidates/3f0a1b2c-4d5e-4f60-8a71-9b2c3d4e5f60
Authorization: Bearer <candidate access token>
Content-Type: application/json
```

```json
{
  "jobId": "9c1e2f30-8b64-4e19-9a05-6f2c8d1b4e77",
  "candidateCvId": "b21c3d4e-5f60-4a71-8b82-9c3d4e5f6071",
  "description": "I build REST APIs with C# and ASP.NET Core, and I have my CV attached."
}
```

```json
{
  "isSuccess": true,
  "message": "Job application submitted successfully.",
  "data": {
    "id": "c1f9a2b7-11d4-4f6e-8a3c-5b2e9d7f4a10",
    "jobId": "9c1e2f30-8b64-4e19-9a05-6f2c8d1b4e77",
    "jobTitle": "Junior Backend Developer",
    "candidateProfileId": "3f0a1b2c-4d5e-4f60-8a71-9b2c3d4e5f60",
    "description": "I build REST APIs with C# and ASP.NET Core, and I have my CV attached.",
    "status": "Applied"
  }
}
```

`status` is a string here because the DTO stores `application.Status.ToString()`, not the enum.

### List jobs

```http
GET /api/v1/jobs?page=1&pageSize=10&keyword=backend&location=cairo
```

```json
{
  "isSuccess": true,
  "items": [
    {
      "id": "9c1e2f30-8b64-4e19-9a05-6f2c8d1b4e77",
      "title": "Junior Backend Developer",
      "hrResponse": { "companyName": "TECH-HUB", "companyLogoURL": "CompanyLogo/company-logos/..." },
      "categoryResponse": { "categoryName": "Software" },
      "employmentType": 0,
      "jobStatus": 1,
      "address": "Maadi, Cairo",
      "location": "Cairo",
      "latitude": 29.9602,
      "longitude": 31.2569,
      "distanceKm": null,
      "applicationDeadlineUtc": "2027-01-15T00:00:00Z",
      "isAcceptingApplications": true,
      "createdAt": "2026-12-21T20:10:02.117Z",
      "isSavedByCurrentUser": false
    }
  ],
  "pagination": { "page": 1, "pageSize": 10, "totalCount": 1, "totalPages": 1 }
}
```

`GET /api/v1/jobs` returns `PaginatedResult` directly rather than wrapping it in a `GenericResult`, so the body
has `items` and `pagination` at the top level. `distanceKm` is always `null` today: the radius filter runs in SQL,
but the mapping ignores the field, so the response never reports the measured distance back.

### Move an application

```http
PATCH /api/v1/job-applications/c1f9a2b7-11d4-4f6e-8a3c-5b2e9d7f4a10/status
Authorization: Bearer <recruiter access token>
Content-Type: application/json
```

```json
{ "status": 3, "rejectionReason": null }
```

```json
{
  "isSuccess": true,
  "message": "Application status updated successfully.",
  "data": { "id": "c1f9a2b7-11d4-4f6e-8a3c-5b2e9d7f4a10", "status": "InterviewScheduled" }
}
```

`JobApplicationStatus` as a number: `Applied 0`, `UnderReview 1`, `InterviewScheduled 2`, `Accepted 3`,
`Rejected 4`, `Cancelled 5`, `Closed 6`. The response reports the resulting status as a string.

## Caching

Caching sits behind one interface, so a handler does not know it is talking to Redis:

```csharp
public interface IApplicationCache
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task CreateAsync<T>(string key, T value, CancellationToken cancellationToken = default);
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
    Task InvalidateAsync(string keyPrefix, CancellationToken cancellationToken = default);
}
```

`DistributedApplicationCache` uses `IConnectionMultiplexer` directly, prefixes every key with
`DistributedCache:InstanceName` (`HireSense:`), serializes with `System.Text.Json` web defaults, and expires every
entry after `DefaultExpirationMinutes` (5). A Redis failure is logged and swallowed, so a cache outage degrades to
slower reads rather than failed requests.

The keys are namespaced by concern and carry every input that changes the result:

| Key | Contents |
|---|---|
| `job:all:user:{userKey}:page:{page}:pageSize:{size}:keyword:...:category:...:employment:...:location:...:skills:...:lat:...:lon:...:radius:...:sort:...` | one page of the public job list, per caller |
| `job:by-id:{id}:...` | job details |
| `job-application:job:{jobId}:user:{userId}:page:...` | applications for one job, per recruiter |
| `job-application:by-id:{applicationId}:candidate:{profileId}:user:{userId}` | one application |
| `candidate:...` | candidate reads |

Invalidation is by prefix, because there is no way to enumerate keys through the abstraction otherwise:

```csharp
var keys = new List<RedisKey>(500);
foreach (var redisKey in server.Keys(database.Database, pattern, pageSize: 500))
{
    keys.Add(redisKey);
    if (keys.Count < 500) continue;
    await database.KeyDeleteAsync(keys.ToArray());
    keys.Clear();
}
```

Writes invalidate the prefixes they touch: creating an application clears `job-application:` and
`job:by-id:{jobId}:`, and creating, updating or deleting a job clears `job:` and `job-application:`. The scan is a
`SCAN` per endpoint in batches of 500, not `KEYS`, but it is still a server-side scan: on a large keyspace the
prefix invalidation is the part to revisit first.

## Errors and status codes

Expected failures come back as problem details, not as a 200 with a failure flag. `ResultExtensions` maps the
`Error` on a failed result:

```csharp
var problem = new ProblemDetails
{
    Status = statusCode,
    Title = TitleFor(error.Type),
    Detail = error.Message,
    Instance = controller.HttpContext.Request.Path,
    Type = $"https://httpstatuses.io/{statusCode}"
};

problem.Extensions["code"] = error.Code;
problem.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;
```

The status comes from one table:

| `ErrorType` | HTTP |
|---|---|
| `Validation`, `BadRequest`, `Failure` | `400` |
| `Unauthorized` | `401` |
| `Forbidden` | `403` |
| `NotFound` | `404` |
| `Conflict` | `409` |
| `Unexpected` | `500` |

A failure looks like this:

```json
{
  "status": 404,
  "title": "Not found",
  "detail": "Job not found.",
  "instance": "/api/v1/jobs/9c1e2f30-...",
  "type": "https://httpstatuses.io/404",
  "code": "Resource.NotFound",
  "traceId": "0HN7..."
}
```

A validation failure is built by the middleware from the FluentValidation errors, grouped by property:

```json
{
  "status": 400,
  "title": "Validation failed",
  "detail": "One or more validation errors occurred.",
  "instance": "/api/v1/auth/register",
  "type": "https://httpstatuses.io/400",
  "code": "Validation.Failed",
  "traceId": "0HN7...",
  "errors": {
    "RequestDTO.Email": ["Email is required."],
    "RequestDTO.Password": ["Password must be at least 8 characters."]
  }
}
```

The codes a client can rely on:

| Code | Status |
|---|---|
| `Validation.Failed` | 400 |
| `Request.Invalid` | 400 |
| `Operation.Failed` | 400 |
| `Auth.VerificationCodeExpired`, `Auth.VerificationCodeInvalid`, `Auth.PasswordSameAsCurrent`, `Auth.RegistrationFailed` | 400 |
| `Resource.Unauthorized`, `Auth.InvalidCredentials`, `Auth.AuthenticationRequired`, `Auth.RefreshTokenInvalid` | 401 |
| `Auth.UserNotVerified`, `Auth.UserRevoked`, `Resource.Forbidden` | 403 |
| `Resource.NotFound`, `Auth.UserNotFound`, `Auth.VerificationCodeNotFound` | 404 |
| `Auth.EmailAlreadyRegistered`, `Auth.CodeAlreadySent` | 409 |
| `Server.Unexpected` | 500 |

Rate limiting answers `429` with a `Retry-After` header and a problem body carrying `RateLimit.Exceeded`.

Two controllers still answer differently: `POST /api/v1/candidates` returns `409` with the raw result body when a
profile already exists, and the job endpoints return the raw result for `400` failures instead of problem details.
The rest go through the shared mapping.

## Configuration

Settings live in `ATS_Checker_Job_Application_Web_Service/appsettings.json`. Sections the app cannot start without
are validated on boot, so a broken configuration fails at startup instead of on the first request that needs it.

| Section | Bound to | Keys | Validation |
|---|---|---|---|
| `ConnectionStrings` | read directly | `DefaultConnection`, `HangfireConnection` | required by `AddInfrastructure` |
| `JwtSettings` | `JwtSettings` | `SecretKEY`, `ExpiryMinutes`, `RefreshTokenExpiryDays`, `Issuer`, `Audience` | `ValidateDataAnnotations` + `ValidateOnStart` |
| `Cors` | `CorsOptions` | `AllowedOrigins`, `AllowedMethods`, `AllowedHeaders` | absolute `http`/`https` origins, unique, explicit methods and headers, no wildcards |
| `RateLimiting` | `RateLimitingSettings` | `Global`, `Auth`, `Recruiter`, `Upload`, `Users`, each with `PermitLimit`, `WindowSeconds`, `QueueLimit` | defaults applied when a value is missing |
| `DistributedCache` | `DistributedCacheSettings` | `ConnectionString`, `InstanceName`, `DefaultExpirationMinutes` | throws when the connection or instance name is empty, or the expiry is not positive |
| `SMTP` | `SMTPOptions` | `Host`, `Port`, `User`, `Password`, `FromName` | throws when user or password is missing; spaces are stripped from a Gmail app password |
| `SupabaseStorage` | `SupabaseStorageServiceOptions` | `Endpoint`, `Region`, `AccessKey`, `SecretKey` | none, an empty key fails on the first upload |
| `Ocr` | `OcrSettings` | `TessDataPath`, `DefaultLanguage` | none, a missing folder throws when the OCR service is constructed |
| `AdminBootstrap` | read directly | `FullName`, `Email`, `Address`, `Password` | seeding is skipped when `Password` is empty; a non-admin email throws |
| `Hangfire:Dashboard` | read directly | `RequiredRole`, `AllowLocalRequestsInDevelopment`, `Username`, `Password` | defaults to `Admin` and local-only access in Development |
| `RoleSeed` | `RoleSeedSettings` | `Roles[]` | bound but unused, the roles come from model seed data |

Rate limiting is a fixed window per partition:

| Policy | Partition | Default |
|---|---|---|
| global | client IP | 100 requests / 60 s, queue 10 |
| `Auth` | client IP | 10 requests / 60 s |
| `Upload` | user id from the token, falling back to IP | 5 requests / 60 s |
| `Users` | user id from the token, falling back to IP | 30 requests / 60 s |
| `Recruiter` | user id from the token | 60 requests / 60 s, defined but not attached to an action |

CORS is a named policy built from configuration, with `Authorization`, `Content-Type` and `Accept-Language` as the
only allowed headers, and the three local development origins as the default list.

Secrets are not in the repository. The API project has a `UserSecretsId`, so these are the keys to set in
development:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sql server connection>" --project ./ATS_Checker_Job_Application_Web_Service
dotnet user-secrets set "ConnectionStrings:HangfireConnection" "<hangfire database>" --project ./ATS_Checker_Job_Application_Web_Service
dotnet user-secrets set "JwtSettings:SecretKEY" "<32+ character signing key>" --project ./ATS_Checker_Job_Application_Web_Service
dotnet user-secrets set "DistributedCache:ConnectionString" "<redis endpoint>" --project ./ATS_Checker_Job_Application_Web_Service
dotnet user-secrets set "SMTP:Password" "<gmail app password>" --project ./ATS_Checker_Job_Application_Web_Service
dotnet user-secrets set "SupabaseStorage:AccessKey" "<key>" --project ./ATS_Checker_Job_Application_Web_Service
dotnet user-secrets set "SupabaseStorage:SecretKey" "<secret>" --project ./ATS_Checker_Job_Application_Web_Service
```

In other environments the same keys come from environment variables (`JwtSettings__SecretKEY`,
`ConnectionStrings__DefaultConnection`, ...) or the host's secret store.

## Running locally

Prerequisites:

- .NET SDK 10
- SQL Server (Express, Developer or LocalDB), with the `geography` type available
- Redis
- A Supabase project with four buckets already created: `CandidateCV`, `ProfileImage`, `CompanyLogo`, `JobImage`
- An SMTP account (Gmail with an app password)
- A `tessdata` folder containing `eng.traineddata`, only if you need OCR on scanned files
- `dotnet-ef` for migrations: `dotnet tool install --global dotnet-ef`

```bash
git clone https://github.com/AHMED1523452/Job_Application_Web_Service.git
cd Job_Application_Web_Service
```

Set the secrets listed in [Configuration](#configuration), then create the database. The design-time factory reads
`ConnectionStrings__DefaultConnection` from the environment, so export it for this command:

```bash
export ConnectionStrings__DefaultConnection="<sql server connection>"

dotnet ef database update \
  --project ./JobApplication.Infrastructure \
  --startup-project ./ATS_Checker_Job_Application_Web_Service
```

Run it:

```bash
dotnet run --project ./ATS_Checker_Job_Application_Web_Service
```

`launchSettings.json` exposes two profiles: `http` on `http://localhost:5175` and `https` on
`https://localhost:7272` (with HTTP on 5175 alongside). HTTPS redirection is on, so use the `https` profile from a
browser client. CORS allows `http://localhost:3000`, `https://localhost:7272` and `http://localhost:5175`.

In Development the API serves:

| UI | Route |
|---|---|
| Swagger UI, one document per API version | `/` (the app root) |
| Hangfire dashboard | `/hangfire` |

Swagger carries a Bearer security definition, so a token can be pasted straight into the authorize box. The
dashboard allows a loopback request in Development, an `Admin` bearer token, or the credentials in
`Hangfire:Dashboard` when they are set.

On first start, three things happen in this order: the migrations you ran create the schema and seed the three
roles, `AdminAccountBootstrapper` creates the admin account from `AdminBootstrap` when a password is configured,
and nothing else is seeded. In particular there is no job category and no skill category in the database, and a job
cannot be posted without one, so insert a row into `JobCategories` before the first `POST /api/v1/jobs`.

## Tests

There is no test project in the repository. The only executable check is `LoadTesting`, an NBomber scenario that
hits `GET /api/candidates` on `https://localhost:7272` and reports latency; it is a smoke test, not a suite.

What is worth covering first, in the order that would have caught the most:

| Target | Why |
|---|---|
| `GetJobsHandler` filter | it decides what a signed-in candidate sees, and it is wrong today |
| `ChangeJobApplicationStatusHandler.CanTransition` | a pure function over a table of allowed moves, the cheapest possible test |
| `ValidatorService` signature checks | `%PDF`, `PK` and `D0 CF 11 E0` against a real file and a renamed one |
| `AuthService` refresh rotation | a revoked token must fail, a rotated one must succeed, a reused one must fail |
| `CvExtractionJob` | a text PDF, a scanned PDF and a DOCX, with storage and OCR faked |
| Ownership checks | every handler that takes an id from the URL, to pin the rules the API already claims |

## Roadmap

Bugs to fix first, in the order they would bite:

- **`GET /api/v1/jobs` returns an empty list for a signed-in candidate.** The last clause of the predicate is
  `(!userId.HasValue || recruiterId.HasValue && job.HrProfileId == recruiterId.Value)`. For an authenticated
  non-recruiter `recruiterId` is null, so every row is filtered out. Anonymous visitors see jobs, signed-in
  candidates see none. The recruiter branch was probably meant to be the else of the anonymous branch.
- **`GET` and `PUT /api/v1/users/{userId}` have no ownership check.** Both only require a bearer token, and
  `UserService` looks the user up by the id in the route without comparing it to the caller, so any signed-in
  account can read another user's email, name, address and status, or overwrite the name and address.
- **`POST /api/v1/jobs/{id}/views` is `[AllowAnonymous]` but the handler requires a login**, and the de-duplication
  is per job rather than per user, so only the first view of a job is ever recorded.
- **Nothing creates job categories or skill categories.** There is no controller and no seed for either, so a fresh
  database cannot post a job or create a skill until rows are inserted by hand.
- **OCR does not run as committed.** `ExtractWithOCR` throws when the `tessdata` directory is missing, and no
  `tessdata` folder or `eng.traineddata` is in the repository. When a PDF has no text, `CvExtractionJob` also passes
  the PDF bytes to the image OCR engine, which expects image bytes, so a scanned PDF fails instead of being read.
- **`migration.sql` is stale.** It records migrations `20260922215224_InitialCreate` and
  `20260926155712_UpdateTables`, neither of which exists any more, and creates 13 tables instead of the current 42.
  Use `dotnet ef database update` and delete the file.
- **`Program.cs` builds `ValidIssuer` and `ValidAudience` with `Configuration.GetSection(jwtOptions.Issuer).ToString()`**
  instead of the setting values. If that resolves to an empty string, every bearer token is rejected with a 401.
- **A message can be longer than its column.** The validator allows 5000 characters and `Messages.ContentMaxLength`
  is 4000, so a message between the two passes validation and fails on save.
- **Changing a job's status does not clear the caches.** `ChangeJobStatusHandler` writes the new status but does not
  invalidate `job:` or `job-application:`, so a job that was just published or closed keeps its old visibility for
  up to five minutes, until the cache entry expires.
- **Publishing through `PATCH /api/v1/jobs/{id}/status` does not schedule the deadline close.** Only create and
  update do, so a job created as a draft and published later never closes itself at the deadline.
- **Smaller ones:** `POST /api/auth/verify-email` accepts a code of any purpose; `logout` has no `[Authorize]`;
  `sortBy` is accepted and ignored; `distanceKm` is never populated; `GET /api/users` sits under both v1 and v2;
  the `Recruiter` rate-limit policy is unused; the token carries two `email` claims; `POST /api/candidates` answers
  `409` with the raw result instead of problem details; and a second `appsettings.json` at the repository root is
  not loaded.

Not built yet:

- ATS scoring: match the extracted CV text against the job requirements, write `RequirementMatch` rows and the
  `AtsAnalysis` aggregate, then expose it on the application.
- Recommendations: `JobRecommendation`, `CandidateRecommendation` and `MatchingHistory` are modelled with no code.
- Interviews: `Interview` exists with type, duration and status, and no endpoint.
- SMS: `SMSNotification` exists with no provider behind it.
- Idempotency: `IdempotencyRecord` has a unique key and nothing reads it, so a retried `POST` creates a second row.
- Search history and candidate views: `SearchHistory` and `CandidateView` are modelled and unused.
- Integration tests against a real SQL Server and Redis, for the pieces unit tests cannot reach: the spatial query,
  the cache invalidation scan and the Hangfire jobs.

## Placeholders

Values the code deliberately does not contain. Fill them in your environment, never in the repository.

- `ConnectionStrings:DefaultConnection` and `ConnectionStrings:HangfireConnection` - the SQL Server databases.
- `JwtSettings:SecretKEY` - the JWT signing key (32+ characters for HS256).
- `DistributedCache:ConnectionString` - the Redis endpoint; the app does not start without it.
- `SMTP:Password` - the Gmail app password used to send verification and notification mail.
- `SupabaseStorage:AccessKey` and `SupabaseStorage:SecretKey` - the storage keys for the four buckets.
- `AdminBootstrap:Password` - the seeded administrator's password, optional.
- `Hangfire:Dashboard:Username` and `Password` - optional HTTP Basic credentials for the dashboard.
- `Ocr:TessDataPath` and `eng.traineddata` - the Tesseract data the OCR path needs.
- `Cors:AllowedOrigins` - the frontend origins for your environment.

## Author

**Ahmed Mohamed Shaaban**

Backend developer, C# and ASP.NET Core Web API.
