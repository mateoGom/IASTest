# Brio Activaciones

Backend for prospect registration during brand activations.

## Current scope

The current implementation includes:

- Layered .NET backend architecture.
- Domain models for campaigns and prospects.
- The application use case for registering a prospect.
- The application use case for listing campaign prospects.
- SQL Server database infrastructure with Entity Framework Core.
- Minimal API endpoints for prospect registration and listing.
- Bearer token validation for the provided promoter test tokens.
- Validation of campaign assignment, campaign validity, age range, document type, and current policy version.
- Duplicate detection per campaign and document.
- Gift allocation through the campaign aggregate.
- Policy consent evidence with version, timestamp, and promoter identifier.
- Masked prospect list projections with bounded pagination.
- Domain and application unit tests using in-memory fakes.
- A separate vanilla JavaScript web client with a responsive registration form,
  policy consent, paginated prospect listing, loading states, and API error
  feedback.

## Time-boxed delivery limitations

This submission was completed within the 120-minute exercise window. The
backend registration and listing vertical slice and the web client are
included. The following work remains outside this time-boxed delivery:

- Client automated tests and formal automated accessibility review.
- SQL Server integration, HTTP contract, and concurrency tests.
- Performance and p95 measurements using the full 240,000-record dataset.

Entity Framework migrations are not implemented because the database schema is operator-managed; seed data is provided as SQL scripts.

## Project structure

```text
src/
  Brio.Activaciones.Domain/
  Brio.Activaciones.Application/
  Brio.Activaciones.Infrastructure/
  Brio.Activaciones.Api/
tests/
  Brio.Activaciones.UnitTests/
```

## Build

```powershell
dotnet restore Brio.Activaciones.sln
dotnet build Brio.Activaciones.sln
dotnet test Brio.Activaciones.sln
```

The test suite runs eight unit tests covering domain invariants, document validation, registration, duplicate submissions, promoter authorization, pagination limits, and personal-data masking. The tests do not require SQL Server.

## Web client

The web client is located in `frontend/` and uses HTML, CSS, and vanilla
JavaScript. Start the API first, then serve the client from a local static
server so the browser can call the API through the configured development CORS
policy:

```powershell
dotnet run --project src/Brio.Activaciones.Api --launch-profile Brio.Activaciones.Api
cd frontend
py -m http.server 5500
```

Open `http://localhost:5500`. The default API URL is
`http://localhost:53040` and the default exercise token is `tok-prm-014`.

Detailed frontend behavior, token/campaign combinations, seed data, pagination
scenarios, and troubleshooting are documented in [`frontend/README.md`](frontend/README.md).

## Registration use case

`RegisterProspectHandler` coordinates the registration flow through `ICampaignRepository`, `IProspectRepository`, and `IRegistrationUnitOfWork`. Infrastructure must persist the campaign gift claim and prospect creation in one transaction. The database must also enforce a unique constraint on `(CampaignId, DocumentType, DocumentNumber)` to protect against concurrent duplicate submissions.

## Prospect listing use case

`ListProspectsHandler` authorizes the promoter, validates the page parameters, requests one extra row to determine `HasNextPage`, and maps only masked data to the response. The listing store must query by campaign ordered by `RegisteredAt` descending and should project only the fields required by `ProspectListEntry`. The maximum page size is 50.

## Persistence abstractions

Persistence ports live in `Application/Abstractions/Persistence`:

- `ICampaignRepository` reads campaigns and promoter assignments.
- `IProspectRepository` reads duplicate identities and recent masked listing projections.
- `IRegistrationUnitOfWork` commits the campaign gift claim and prospect creation atomically.

The infrastructure project now provides SQL Server persistence compatible with `database/schema.sql`, indexed queries, a unique campaign/document constraint, transaction handling, and optimistic concurrency protection. The API calls `AddDatabaseInfrastructure` during composition; database initialization remains an explicit SQL script step.

## Database scripts

The SQL Server scripts are in `database/`:

1. Run `database/schema.sql` against the database created by the operator.
2. Run `database/seed.sql` to load the exercise campaigns, assignments, examples, and 20 synthetic `UNI-27` records.

The schema script creates `BrioActivaciones` if it does not exist, never drops it, and does not use Entity Framework migrations.

Set `@SyntheticProspectsToInsert` to `239997` in `seed.sql` only when the full performance dataset is required.

Configure the SQL Server connection through `ConnectionStrings:Brio`. Example development configuration:

```json
{
  "ConnectionStrings": {
    "Brio": "Server=localhost;Database=example;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

After running `database/schema.sql` and `database/seed.sql`, start the API with the same `ConnectionStrings:Brio` value. The application does not create, migrate, or drop the database at startup.

## HTTP API

The two endpoints from the brief are available under `/api/v1`:

- `POST /api/v1/campaigns/{campaignCode}/prospects`
- `GET /api/v1/campaigns/{campaignCode}/prospects?page=1&pageSize=20`
- `DELETE /api/v1/campaigns/{campaignCode}/prospects/{prospectId}` (soft delete; requires the promoter to be assigned to the campaign)

All requests require `Authorization: Bearer <token>`. The test tokens from the brief are configured in `TestPromoterTokenResolver`.

The route and query parameter names are in English. The request and response JSON names remain aligned with the original exercise contract for now. Registration errors map to `401`, `403`, `404`, `409`, or `422` using the documented error envelope.



