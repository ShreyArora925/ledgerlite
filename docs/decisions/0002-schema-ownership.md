\# 0002 – Schema ownership: SQL scripts own LedgerSource; EF Core maps only



Status: Accepted (2026-11-28)



\## Context

LedgerSource already exists (001\_create\_and\_seed.sql: named constraints, IDENTITY, datetime2(3), seed).

SSIS and the reporting load read it directly, so its schema is shared.



\## Decision

Schema changes are numbered SQL scripts (002\_, 003\_, …) in database/LedgerSource/.

EF Core maps entities through configuration classes. No EF migrations.



\## Why

\- The schema is a contract shared with the ETL and reporting; changes must be explicit,

&#x20; reviewable SQL visible to every consumer, not a side effect of renaming a C# property.

\- Full control over constraint names, types and indexes (DBA-reviewable).



\## Trade-off

Mapping can drift from the real schema → caught by integration tests against a real database.



\## Rejected

EF Core code-first migrations (the right choice for a greenfield DB owned only by the API).



\## Later

ETL read contract through views (parked).

