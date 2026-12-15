# Decision Log — DS-FS-20261215-6101

Start: not recorded · Part 1 complete: not recorded · Finish: not recorded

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

## Out of scope for this change

- HTTP endpoint mapping and error response contracts.
- Database implementation, migrations, seed data, and concurrency tokens.
- Authentication token parsing and campaign assignment storage.
- Automated tests and performance measurements.

## If there were more time

- Add application unit tests with in-memory fakes.
- Implement a real database transaction and unique index.
- Add API contract tests and a performance test for the registration endpoint.
