# Pilot Incident Analysis

## Current status

The registration use case now prevents a repeated document from receiving another gift and models the policy evidence. Database atomicity, idempotency under timeout retries, and query performance are still pending infrastructure work.

## Evidence-based analysis

The strongest evidence points to database saturation and an expensive prospect-list query:

- Database CPU reached 97% and all 20 connections were active, with 143 requests waiting.
- `COUNT(*)` and the ordered prospect query scanned thousands of campaign rows.
- List latency increased from 88 ms to 6,800 ms p95 while registration latency increased to 6,200 ms p95.
- A registration request returned `504`, but the database later confirmed the insert. A retry therefore created a duplicate and delivered another gift.
- Increasing the connection pool did not solve the problem; database CPU reached 100% afterward.
- A short cache reduced list latency and database CPU, supporting the query-saturation hypothesis.

## Root cause

The root cause was a server/database design failure: an unbounded or inefficient list/count workload saturated the database connection pool, while the client had no safe retry/idempotency behavior for a request that may already have committed.

## Actions incorporated

- The domain and application flow detect an existing prospect by campaign and document before claiming a gift.
- The result explicitly distinguishes `AlreadyRegistered` and sets `GiftDelivered` to `false` for duplicates.
- The registration store contract allows campaign gift claiming and prospect creation to be committed atomically.
- The persistence boundary now expresses that atomic operation through `IRegistrationUnitOfWork`, separate from campaign and prospect read repositories.
- The listing use case avoids a total-count query and requests only one extra row for `HasNextPage`.
- The listing response masks personal data before it can reach the API boundary.
- The database infrastructure adds a campaign/registered-at index and avoids a total-count query for listing.
- The registration unit of work uses a conditional campaign update and transaction to prevent quota overselling.
- The API returns a distinct duplicate result and maps concurrency conflicts to `409` instead of allowing an ambiguous success response.
- The API does not log request bodies and listing responses use the masked application projection.
- Unit tests cover duplicate prevention, gift allocation, authorization, pagination limits, and masking.

## Actions still required

- Add a database unique constraint for campaign/document identity.
- Add an idempotency key or deterministic retry strategy for tablet submissions.
- Replace expensive offset/count list queries with an indexed, bounded query and a suitable pagination strategy.
- Add a read cache or throttling policy consistent with the 30-second tablet refresh limit.
- Measure registration and list p95 under the required dataset and concurrent tablet load.
- Add and verify an index that supports campaign filtering and recent-first ordering without a large sort.
- Add the database unique constraint and transaction behavior to automated integration tests.
- Replace the exercise token resolver with production authentication and add endpoint-level load tests.
- Add SQL Server integration tests for the unique constraint and concurrent quota updates.
