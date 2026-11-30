\# 0001 – Architecture: Clean Architecture modular monolith



Status: Accepted (2026-11-27)



\## Context

Solo developer, MVP scope (accounts, deposits, withdrawals, transfers), one SQL Server.

Money rules must be correct and easy to test. The project will grow (auth, messaging, partner posting).



\## Decision

Clean Architecture modular monolith: Domain / Application / Infrastructure / Api projects,

one deployable. Dependencies point inward; Domain references nothing.



\## Why

\- Business rules isolated from EF, SQL and HTTP → fast unit tests, safe infrastructure changes.

\- One DB transaction covers a transfer (debit + credit + ledger entries) → all-or-nothing.

\- Module boundaries allow extracting a service later if a real need appears.



\## Rejected

\- N-layer: business logic depends on the data layer; rules are harder to test in isolation.

\- Microservices: no team or scale need; cross-service transfers would need sagas and

&#x20; distributed failure handling.



\## Consequences

More projects and some ceremony (interfaces, DI wiring). The whole app is the scaling unit:

scaling out runs more copies of all layers together.

