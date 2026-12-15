# Brio Activaciones

Backend for prospect registration during brand activations.

## Current scope

The current implementation includes:

- Layered .NET backend architecture.
- Domain models for campaigns and prospects.
- The application use case for registering a prospect.
- Validation of campaign assignment, campaign validity, age range, document type, and current policy version.
- Duplicate detection per campaign and document.
- Gift allocation through the campaign aggregate.
- Policy consent evidence with version, timestamp, and promoter identifier.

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

`RegisterProspectHandler` coordinates the registration flow. Infrastructure will implement `IProspectRegistrationStore` and must persist the campaign gift claim and prospect creation in one transaction. The database must also enforce a unique constraint on `(CampaignId, DocumentType, DocumentNumber)` to protect against concurrent duplicate submissions.
