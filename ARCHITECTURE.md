# Backend Architecture

The solution is structured as a layered architecture with dependencies directed toward the domain:

```text
API  ->  Application  ->  Domain
  \\          ^
   \\-> Infrastructure
```

## Projects

- `Domain`: core business model and rules. It has no project dependencies.
- `Application`: use cases, contracts, DTOs, and input/output ports. It depends only on `Domain`.
- `Infrastructure`: concrete adapters for persistence, authentication, and external services. It will implement `Application` contracts.
- `Api`: HTTP composition, authentication, serialization, error handling, and dependency registration. It will not contain business rules.
- `UnitTests`: isolated domain and application tests.

## Planned organization

```text
src/
  Brio.Activaciones.Domain/
    Campaigns/
    Prospects/
    Common/
  Brio.Activaciones.Application/
    Campaigns/
    Prospects/
    Abstractions/
    Common/
  Brio.Activaciones.Infrastructure/
    Persistence/
    Authentication/
    Time/
  Brio.Activaciones.Api/
    Endpoints/
    Middleware/
    DependencyInjection/
tests/
  Brio.Activaciones.UnitTests/
```

