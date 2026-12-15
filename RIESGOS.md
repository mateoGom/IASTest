# Technical Risks

| Risk | Probability | Impact | Mitigation | Verification |
|---|---|---|---|---|
| Concurrent requests claim the same last gift. | High | High | Use an atomic database update or row lock when persisting the campaign claim. | Concurrent test with more requests than the remaining quota; assert delivered gifts never exceed the quota. |
| A timeout causes a committed registration to be retried. | High | High | Add an idempotency key and a unique campaign/document constraint. | Force a response timeout after commit and retry the same request. |
| Personal data is logged or returned in full. | Medium | High | Redact request logging and project only masked fields in list responses. | Automated log inspection and API response assertions. |
| A stale policy version is accepted. | Medium | High | Compare the command version with the campaign current version in the application flow. | Test with an outdated policy version and expect validation failure. |
| Campaign assignment is bypassed. | Medium | High | Check promoter assignment before registration and keep authentication outside the domain model. | Test an authenticated promoter assigned to another campaign. |
| Large campaign lists overload the database. | High | High | Use covering indexes, bounded queries, refresh throttling, and measured caching. | Load test with 240,000 prospects and verify the required p95. |
| A listing projection exposes complete personal data. | Medium | High | Use `ProspectListItem` masking in the application layer and select only required fields. | Assert that list responses contain no complete document, phone number, or email. |
| Offset pagination becomes slow on deep pages. | Medium | Medium | Start with bounded indexed pagination and replace offset with a seek cursor if measurements require it. | Benchmark shallow and deep pages against the full UNI-27 dataset. |
| A repository implementation bypasses the transaction boundary. | Medium | High | Require registration writes through `IRegistrationUnitOfWork` and review infrastructure adapter tests. | Simulate a failed prospect insert and assert that the gift claim is rolled back. |
| Infrastructure returns a full domain prospect for listing. | Medium | High | Implement the listing query as a `ProspectListEntry` projection and never serialize domain entities. | Inspect SQL projections and API response contract tests. |
| SQL Server-specific behavior differs between local and production instances. | Medium | Medium | Keep provider-specific code inside Infrastructure and verify the repository contract with integration tests against SQL Server. | Run persistence tests against the same SQL Server version used by the target environment. |
| The SQL Server connection string is missing or misconfigured. | Medium | High | Require `ConnectionStrings:Brio` during dependency registration and keep credentials outside source control. | Start the application with an invalid configuration and verify a clear startup failure. |
| A transitive SQL Server dependency reintroduces a vulnerable cryptography package. | Low | High | Keep NuGet audit enabled and pin the patched package version when the provider graph requires it. | Run restore with warnings as errors and inspect the transitive package graph in CI. |
| A future or mismatched timezone causes incorrect validity or age decisions. | Medium | Medium | Use a single clock abstraction and explicit `DateTimeOffset` values. | Boundary tests around campaign start/end and birthdays. |
