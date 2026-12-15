# Brio Activaciones

Backend for prospect registration during brand activations.

## Current scope

The current implementation includes:

- Layered .NET backend architecture.
- Domain models for campaigns and prospects.
- The application use case for registering a prospect.
- The application use case for listing campaign prospects.
- Validation of campaign assignment, campaign validity, age range, document type, and current policy version.
- Duplicate detection per campaign and document.
- Gift allocation through the campaign aggregate.
- Policy consent evidence with version, timestamp, and promoter identifier.
- Masked prospect list projections with bounded pagination.

HTTP endpoints, database adapters, authentication, seed data, and automated tests are not implemented yet.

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
```

## Registration use case

`RegisterProspectHandler` coordinates the registration flow through `ICampaignRepository`, `IProspectRepository`, and `IRegistrationUnitOfWork`. Infrastructure must persist the campaign gift claim and prospect creation in one transaction. The database must also enforce a unique constraint on `(CampaignId, DocumentType, DocumentNumber)` to protect against concurrent duplicate submissions.

## Prospect listing use case

`ListProspectsHandler` authorizes the promoter, validates the page parameters, requests one extra row to determine `HasNextPage`, and maps only masked data to the response. The listing store must query by campaign ordered by `RegisteredAt` descending and should project only the fields required by `ProspectListEntry`. The maximum page size is 50.

## Persistence abstractions

Persistence ports live in `Application/Abstractions/Persistence`:

- `ICampaignRepository` reads campaigns and promoter assignments.
- `IProspectRepository` reads duplicate identities and recent masked listing projections.
- `IRegistrationUnitOfWork` commits the campaign gift claim and prospect creation atomically.

The infrastructure project currently contains no database implementation. It must provide indexed queries, a unique campaign/document constraint, transaction handling, and optimistic or pessimistic concurrency protection before the API is enabled.
