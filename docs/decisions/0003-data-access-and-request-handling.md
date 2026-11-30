\# 0003 – Data access: EF Core; request handling: plain application services



Status: Accepted (2026-11-28)



\## Context

MVP operations are simple reads and writes on Account and Transaction. Balance updates need

transactions and optimistic concurrency. About six use cases.



\## Decision

\- EF Core for the API: domain entities + SaveChangesAsync, AsNoTracking for reads,

&#x20; RowVersion as concurrency token.

\- ADO.NET directly where it fits (e.g. SqlBulkCopy). Dapper parked for heavy report queries.

\- Plain application services (AccountService) called by controllers via DI. CQRS kept as a

&#x20; naming split (commands vs queries) without a library.



\## Why

\- EF Core: change tracking, one transaction per SaveChanges, built-in optimistic concurrency.

\- Plain services: explicit call path (easy to read and debug), no extra dependency.



\## Rejected

\- Dapper as main tool: hand-written SQL for simple CRUD; no change tracking.

\- MediatR: indirection not worth it for \~6 use cases; since v13 (July 2025) it is dual-licensed

&#x20; with a commercial license (free Community edition under $5M revenue), which adds a licensing

&#x20; decision for employers. Revisit if cross-cutting pipelines grow.

