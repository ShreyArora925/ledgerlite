\# LedgerLite – Accounts API Design (MVP)



\## Users and MVP

| User | Main need | Entry point |

|---|---|---|

| Customer | View own accounts, balance, history; deposit, withdraw, transfer | Web UI → Accounts API |

| Ops staff | Open accounts, look up customers, fix rejected partner rows, run reports | Accounts API (more permissions) + Reporting |

| Partner system | Deliver settlement files (e.g. card transactions) | File drop → Staging → ETL (not the API) |



MVP endpoints: list accounts (paged), get account, open account, deposit, withdraw.

Next: transfer, paged transaction history.



\## Database roles

\- \*\*LedgerSource\*\* – system of record (customers, accounts, balances, ledger). Only the

&#x20; application writes to it (API + posting of validated partner rows). ETL only reads it.

\- \*\*LedgerStaging\*\* – quarantine for untrusted partner files: format/mapping checks, mandatory

&#x20; values, account exists/active, duplicates, file totals, reconciliation. Rows are short-lived;

&#x20; original files are archived in cheap storage.

\- \*\*LedgerReporting\*\* – read-only copy loaded on a schedule. Heavy reports run here so they never

&#x20; slow the live DB. Trade-off: data is as fresh as the last load.



\## Money flows

\- Real time: customer → API → LedgerSource.

\- Batch: partner file → Staging (validate) → application posts valid rows → LedgerSource.

\- Card authorization holds are not modelled in the MVP (settlement only).



\## Entities

\- \*\*Customer\*\* – existing.

\- \*\*Account\*\* – + Balance decimal(18,2), CreditLimit, OverdraftLimit, RowVersion (concurrency token).

\- \*\*Transaction\*\* – append-only ledger entry: AccountId, Type (CREDIT/DEBIT), Amount, BalanceAfter,

&#x20; CreatedAtUtc. Never updated or deleted; corrections are reversing entries.

\- \*\*Transfer\*\* – (next) links a debit and a credit entry.



Why a ledger and a balance: the ledger is the truth (history, disputes, audit; Balance must equal

SUM of entries). Balance is a stored running total for fast reads. Both are written in one DB transaction.



\## Domain rules

\- R1 Amount must be > 0 (direction comes from the operation).

\- R2 Account must be ACTIVE for deposit and withdraw (statuses: ACTIVE, CLOSED).

\- R3 Withdraw allowed only if Balance - amount >= -Limit

&#x20; (CREDIT = CreditLimit, CHEQUING = OverdraftLimit (0 in MVP), SAVINGS = 0).

\- R4 Transfer: same currency only; cross-currency rejected (FX parked).

\- R5 Transfer: source ≠ destination.

\- R6 Every balance change creates a Transaction entry (created inside Account) in the same DB transaction.



\## Request flow

\~\~\~text

Client → Api (controllers) → Application (AccountService, validators)

&#x20;      → Domain (Account rules) ← Infrastructure (EF Core, LedgerDbContext) → SQL Server (LedgerSource)

\~\~\~


\## Non-functional

Balances never wrong (domain rules + one DB transaction + RowVersion), audit trail (ledger),

auth (JWT, next), predictable errors (ProblemDetails), structured logging, async + CancellationToken.

Many concurrent users: handled in the concurrency session.



\## Tech choices

| Choice | Ours | Alternative | Why |

|---|---|---|---|

| Architecture | Clean modular monolith | N-layer, microservices | ADR 0001 |

| Schema ownership | SQL scripts, EF maps only | EF migrations | ADR 0002 |

| Data access | EF Core (+ ADO.NET where it fits) | Dapper (parked) | ADR 0003 |

| Request handling | Plain application services | MediatR | ADR 0003 |

| API style | Controllers | Minimal APIs | Structure, filters, matches enterprise codebases |

| Database | SQL Server | PostgreSQL | Existing DB, SSIS ecosystem, rowversion, Azure SQL |

| Validation | FluentValidation (input) + domain rules | DataAnnotations | Conditional rules, testable |

| Logging | ILogger<T> + Serilog provider | Built-in providers only | Structured logs; code depends on the abstraction |



\## Lab backlog

\- VAL-01 DataAnnotations vs FluentValidation (conditional CreditLimit rule)

\- LOG-01 String interpolation vs message templates



\## Parked

Authorization holds, FX transfers, Dapper for reports, ETL read contract (views), outbox/messaging,

FROZEN status, concurrency scenarios.

