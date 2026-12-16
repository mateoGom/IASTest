# Decision Log — DS-FS-20261215-6101

Start: 18:00 (inferred) · Part 1 complete: 18:30 (time-box milestone) · Finish: 20:00

The exact start time was not captured during the session. The 18:00–20:00
window is recorded as an explicit inference from the 120-minute limit and the
20:00 finish time provided at delivery. The Part 1 timestamp reflects the
suggested 30-minute allocation, not an automatically measured timestamp.

## Time-boxed delivery status

This delivery was limited to the 120-minute exercise window. The backend
vertical slice and a simple web client were implemented and verified with the
available automated checks.
The following items remain incomplete and are documented rather than presented
as completed work:

- Client automated tests and formal automated accessibility review.
- SQL Server integration tests, HTTP contract tests, and concurrency tests.
- Performance and p95 measurements with the full 240,000-record dataset.

## Assumptions

| # | Assumption | Reason | What changes if false |
|---|---|---|---|
| A-01 | Campaign validity is evaluated using `DateTimeOffset`, preserving the Colombia offset supplied by the caller or infrastructure clock. | The brief defines validity in Colombia time. | Infrastructure must convert the instant to the official campaign timezone before evaluating it. |
| A-02 | Duplicate registration returns the existing prospect and never delivers another gift. | The brief explicitly requires the repeated submission response to prevent another gift. | The API contract and result model would need a different duplicate policy. |

## Decisions

### D-01 Application use case owns the registration orchestration

- **Topic:** architecture
- **Context:** Registration combines authorization, campaign rules, duplicate detection, consent evidence, and gift allocation.
- **Alternatives considered:** Put the flow in the API endpoint (simple but difficult to test and reuse); put it in the database adapter (couples business rules to persistence).
- **Decision:** Use `RegisterProspectHandler` in the Application layer.
- **Why:** It keeps HTTP and database concerns outside the use case while making the flow independently testable.
- **Consequences and trade-offs:** Requires application ports and dependency injection, but avoids duplicating rules across adapters.
- **Where it appears:** `src/Brio.Activaciones.Application/Prospects/RegisterProspect/`.

### D-02 Atomic registration port

- **Topic:** data | security | performance
- **Context:** A gift must not be claimed without a prospect, and a prospect must not be created without a consistent gift decision.
- **Alternatives considered:** Separate campaign update and prospect insert (can leave partial state); let the API coordinate both repositories (leaks transaction concerns upward).
- **Decision:** `IRegistrationUnitOfWork.CommitRegistrationAsync` receives the campaign and prospect together, while campaign and prospect reads use separate repositories.
- **Why:** The infrastructure implementation can commit both changes in one transaction and enforce concurrency at the database boundary.
- **Consequences and trade-offs:** The port is intentionally tailored to this use case and must be implemented with a unique constraint and concurrency-safe update.
- **Where it appears:** `src/Brio.Activaciones.Application/Abstractions/Persistence/`.

### D-03 Policy evidence is part of the prospect model

- **Topic:** security | design
- **Context:** The brief requires proof of the accepted policy, including version, time, and promoter.
- **Alternatives considered:** Store only a boolean (insufficient evidence); store consent in an unrelated audit system (more moving parts for the vertical slice).
- **Decision:** Store `PolicyConsent` with the prospect.
- **Why:** The evidence remains attached to the registration and can be persisted atomically.
- **Consequences and trade-offs:** Personal data requires careful logging and response projection in later layers.
- **Where it appears:** `Domain/Prospects/PolicyConsent.cs` and `Prospect.cs`.

### D-04 Duplicate detection uses campaign and document identity

- **Topic:** data
- **Context:** A holder can have one prospect per campaign and can participate in multiple campaigns.
- **Alternatives considered:** Global document uniqueness (incorrectly prevents participation in multiple campaigns); application-only duplicate checks (unsafe under concurrency).
- **Decision:** Search by campaign and normalized document identifier, then enforce the same key in the database.
- **Why:** It matches the domain rule and protects the system when multiple tablets submit concurrently.
- **Consequences and trade-offs:** Infrastructure must translate a unique-key conflict into the same duplicate outcome.
- **Where it appears:** `FindByDocumentAsync` and the README persistence note.

### D-05 Bounded pagination without a total count

- **Topic:** performance | security
- **Context:** The brief requires recent-first pages, a maximum page size of 50, and support for 240,000 prospects.
- **Alternatives considered:** Return a total count on every request (adds an expensive count query); use an unbounded page size (increases tablet payload and database work).
- **Decision:** Validate a maximum page size of 50 and fetch one extra record to calculate `HasNextPage`.
- **Why:** It avoids the expensive count observed in the incident and keeps each response bounded.
- **Consequences and trade-offs:** The client does not receive an exact total; infrastructure must provide an indexed ordered query.
- **Where it appears:** `src/Brio.Activaciones.Application/Prospects/ListProspects/`.

### D-06 Mask data in the application projection

- **Topic:** security | design
- **Context:** The brief forbids sending complete personal data back to the tablet.
- **Alternatives considered:** Return domain entities and mask in the client (leaks sensitive data); return complete data from infrastructure (widens the exposure boundary).
- **Decision:** Map store entries to a dedicated `ProspectListItem` with masked document, phone, email, and name values.
- **Why:** The API receives a safe projection by construction and the client cannot accidentally display complete values.
- **Consequences and trade-offs:** The masking format is part of the application contract and must be covered by API tests.
- **Where it appears:** `ListProspectsHandler` and `ListProspectsResult`.

### D-07 Separate repositories from the transaction boundary

- **Topic:** architecture | data
- **Context:** Registration and listing need different read/write operations, while gift allocation and prospect creation must commit together.
- **Alternatives considered:** One large application store (simple wiring but couples unrelated operations); direct ORM access from handlers (leaks persistence details and makes testing harder).
- **Decision:** Expose `ICampaignRepository`, `IProspectRepository`, and `IRegistrationUnitOfWork` as application ports.
- **Why:** The interfaces express the required persistence behavior without prescribing an ORM or database engine.
- **Consequences and trade-offs:** Infrastructure has more than one adapter to implement, but each contract is small and testable.
- **Where it appears:** `src/Brio.Activaciones.Application/Abstractions/Persistence/`.

### D-08 SQL Server with EF Core and separate persistence records

- **Topic:** stack | data | security
- **Context:** The brief requires a real database and the project needs a small local setup suitable for the technical exercise.
- **Alternatives considered:** PostgreSQL in a container (closer to production but adds setup and delivery overhead); EF Core entities directly in Domain (couples the domain to persistence concerns).
- **Decision:** Use EF Core SQL Server in Infrastructure and map database records separately from domain entities.
- **Why:** SQL Server is the selected database for the solution and separate records preserve the domain layer's independence.
- **Consequences and trade-offs:** Local development requires a SQL Server instance and a configured connection string; repository ports keep provider details isolated.
- **Where it appears:** `src/Brio.Activaciones.Infrastructure/Persistence/` and the Infrastructure project file.

### D-09 Database-level integrity and concurrency

- **Topic:** data | performance | security
- **Context:** Repeated tablet submissions and up to 40 concurrent tablets must never exceed the gift quota or create duplicate prospects.
- **Alternatives considered:** Application checks only (racy under concurrent requests); database transaction without a unique index (does not fully protect duplicate identity).
- **Decision:** Add a unique campaign/document index, a campaign/registered-at listing index, and an optimistic conditional campaign update inside a transaction.
- **Why:** The database remains the final authority when multiple application instances or tablets race.
- **Consequences and trade-offs:** A concurrency conflict must be translated by the API into a retryable error; infrastructure tests must verify rollback behavior.
- **Where it appears:** `BrioDbContext` and `RegistrationUnitOfWork`.

### D-10 SQL Server dependency audit

- **Topic:** security | stack
- **Context:** The SQL Server provider graph resolved an older `System.Security.Cryptography.Pkcs` package that was flagged by NuGet audit.
- **Alternatives considered:** Disable NuGet audit (hides the issue); keep the vulnerable transitive version (unacceptable); explicitly resolve the patched package.
- **Decision:** Pin `System.Security.Cryptography.Pkcs` to 9.0.21.
- **Why:** The package advisory identifies 9.0.21 as the patched version for the affected 9.x range.
- **Consequences and trade-offs:** The pin must be reviewed when upgrading EF Core or Microsoft.Data.SqlClient.
- **Where it appears:** `Brio.Activaciones.Infrastructure.csproj`.

### D-11 Operator-owned SQL schema and scripts

- **Topic:** data | operation
- **Context:** The database must be provisioned through an explicit SQL Server script instead of application startup or Entity Framework migrations.
- **Alternatives considered:** Entity Framework migrations (convenient but couples deployment to application startup); application-created schema (unsafe and opaque for database operations); an explicit idempotent schema script.
- **Decision:** Provide `schema.sql` that creates `BrioActivaciones` if absent and then creates the schema; provide `seed.sql` for data loading. The backend maps explicitly to these tables and does not create, migrate, or drop the database at startup.
- **Why:** The database lifecycle remains explicit and reviewable while a clean environment can be provisioned with one schema command.
- **Consequences and trade-offs:** The database name is currently fixed as `BrioActivaciones`; deployments using another name must edit the script before execution.
- **Where it appears:** `database/schema.sql`, `database/seed.sql`, and `database/README.md`.

### D-11 Minimal API with contract-compatible external names

- **Topic:** architecture | design
- **Context:** The brief defines exactly two HTTP endpoints and uses Spanish route and JSON names.
- **Alternatives considered:** Translate the external contract to English (breaks the stated API contract); use controllers (adds ceremony for two endpoints); use Minimal APIs with internal English types.
- **Decision:** Use Minimal APIs with English route and query parameter names, while temporarily preserving the original JSON property names.
- **Why:** The endpoint URLs should follow the project's English naming convention, while the existing request and response payloads remain compatible with the exercise contract.
- **Consequences and trade-offs:** The boundary currently has English URLs and Spanish JSON properties; a later contract decision can translate the payload names as well.
- **Where it appears:** `Api/Endpoints/ProspectEndpoints.cs` and `Api/Contracts/ProspectContracts.cs`.

### D-12 Test token resolver for the exercise

- **Topic:** security | operation
- **Context:** The brief provides fixed bearer tokens that simulate promoter login and explicitly excludes real authentication provider integration.
- **Alternatives considered:** Add JWT infrastructure (more realistic but outside the exercise scope); accept any bearer token (unsafe and does not verify assignment identity).
- **Decision:** Resolve only the three provided tokens to promoter identifiers and let Application plus persistence verify campaign assignment.
- **Why:** It models the supplied test contract without pretending to implement production identity management.
- **Consequences and trade-offs:** The resolver must be replaced by a real authentication handler before production use.
- **Where it appears:** `Api/Authentication/TestPromoterTokenResolver.cs`.

### D-13 Unit tests use in-memory fakes

- **Topic:** tests | architecture
- **Context:** Domain and Application behavior must be verified without requiring SQL Server or network access.
- **Alternatives considered:** Use a real SQL Server for every unit test (slower and environment-dependent); test only through HTTP (does not isolate business rules).
- **Decision:** Use xUnit v3 and in-memory fakes for application persistence ports, while testing domain objects directly.
- **Why:** The tests are deterministic, fast, and validate the rules at the layer where they live.
- **Consequences and trade-offs:** Database mappings and transactions still require integration tests in a later change.
- **Where it appears:** `tests/Brio.Activaciones.UnitTests/`.

### D-14 AI-assisted development

- **Topic:** process | architecture | data | documentation | debugging
- **Context:** The exercise allows the use of AI assistants, and the implementation required support across SQL schema creation, technical documentation, and troubleshooting during development.
- **Decision:** Use AI as a development assistant to help generate and refine SQL tables and constraints, draft and improve project documentation, and diagnose and resolve implementation bugs as they appeared.
- **Why:** AI assistance accelerated repetitive work and helped identify issues such as configuration errors, transaction execution-strategy incompatibility, and API setup problems while keeping the implementation aligned with the requirements.
- **Consequences and trade-offs:** AI-generated suggestions were reviewed, adapted to the project, and verified through code review, compilation, and automated tests. The final design decisions, implementation choices, and validation remain the developer's responsibility.
- **Where it appears:** `database/schema.sql`, `database/seed.sql`, `README.md`, `DECISIONES.md`, and the source files modified during debugging.

### D-15 Separate vanilla JavaScript web client

- **Topic:** architecture | design | accessibility | security
- **Context:** The exercise requires a tablet-facing screen that consumes the registration and listing API without storing personal data in browser storage.
- **Alternatives considered:** Add a full frontend framework (more structure but more setup for the small screen); serve HTML from the API (simpler deployment but couples the client to the backend); use a separate static client with vanilla JavaScript (small footprint and easy to run locally).
- **Decision:** Implement the web client as a separate `frontend` folder using HTML, CSS, and vanilla JavaScript. It provides the registration form, policy consent, campaign and token configuration, paginated listing, loading states, and API error feedback.
- **Why:** It satisfies the required web slice within the time-box while keeping the client independent from the .NET backend. The client does not use local storage, session storage, IndexedDB, or custom caching for prospect data.
- **Consequences and trade-offs:** The client has no build-time framework or automated browser test suite yet. Native form validation and keyboard-friendly controls provide the baseline interaction; a formal WCAG 2.2 AA audit remains pending.
- **Where it appears:** `frontend/index.html`, `frontend/styles.css`, `frontend/app.js`, and the CORS policy in `Api/Program.cs`.

## Out of scope for this change

- HTTP endpoint mapping and error response contracts.
- Entity Framework migrations and API startup database initialization.
- Production authentication and authorization provider integration.
- SQL Server integration tests and endpoint contract tests.
- Performance tests and p95 measurements for the API endpoints.

### Tests not executed

Performance tests are out of scope for this delivery. The p95 was not measured
for registration or paginated listing with the 240,000 `UNI-27` prospects, and
no concurrent load test with up to 40 tablets was executed. These tests require
preparing the complete dataset, an isolated SQL Server environment, and a load
testing tool to produce reproducible measurements. The currently executable
automated suite covers the domain and application rules through
`dotnet test Brio.Activaciones.sln`.

## If there were more time

- Add application unit tests with in-memory fakes.
- Add SQL Server integration tests with transaction and concurrency coverage.
- Implement a real database transaction and unique index.
- Add API contract tests and a performance test for the registration endpoint.
- Load the complete `UNI-27` dataset and measure GET/POST p95 against the
  400 ms / 300 ms limits defined in the brief.
