# Extension Guide: Revoke an Authorized Channel

This feature is intentionally not implemented. The following steps describe how to add it without bypassing the existing layers.

The existing listing flow is located under `Application/Prospects/ListProspects/`; keep its masked projection unchanged when adding actions to the prospect list.

Use `IProspectRepository` for prospect reads and updates. Do not add database or ORM calls to the endpoint or handler. If the new action changes state, define its transaction boundary explicitly through an application persistence port.

Implement the persistence adapter in `Infrastructure/Persistence` and register it through `AddDatabaseInfrastructure`. Do not expose `BrioDbContext` outside Infrastructure. Add a migration or schema update for any new table or index, then cover the transaction and authorization rules with integration tests.

Add unit tests under `tests/Brio.Activaciones.UnitTests` for domain and application rules. Use in-memory fakes for application ports; do not require SQL Server for unit tests. Database mappings, transactions, and unique constraints belong in a separate integration-test suite.

For API work, add routes in `Api/Endpoints` and external request/response types in `Api/Contracts`. Preserve the Spanish names required by the current contract, map bearer identity to the Application command, and use the existing error envelope. Do not put domain rules or database calls in an endpoint.

## Expected behavior

Add an authenticated endpoint that revokes one channel for a prospect in a campaign. The operation must be idempotent: revoking an already revoked channel succeeds without changing unrelated channels.

## Files to add or change

1. Add an application command and handler under `Application/Prospects/RevokeCommunicationChannel/`.
2. Add an application port method to load and update the prospect authorization state.
3. Add the domain method on `Prospect` to return a new authorization set without the requested channel.
4. Implement the persistence operation in `Infrastructure/Persistence` inside a transaction.
5. Add the endpoint under `Api/Endpoints` and map application errors to the existing error contract.
6. Add the screen action only after the API contract is stable.

## Rules

- Require a valid bearer token.
- Require the promoter to be assigned to the campaign.
- Accept only `Email`, `Sms`, or `WhatsApp`.
- Do not revoke or change the policy consent evidence.
- Do not return full personal data.
- Treat a missing channel as an idempotent success.

## Tests

- Revoke an existing channel.
- Revoke an already absent channel.
- Preserve other authorized channels.
- Reject an invalid channel.
- Reject an unassigned promoter.
- Reject a nonexistent campaign or prospect.
- Verify that the audit/policy evidence remains unchanged.

## Common mistakes

- Mutating the policy consent when only a communication channel changes.
- Authorizing by prospect identifier without checking the campaign assignment.
- Replacing the whole channel set with one channel instead of removing only the requested value.
- Returning the prospect's complete personal data from the endpoint.
