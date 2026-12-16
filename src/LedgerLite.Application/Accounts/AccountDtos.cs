using LedgerLite.Domain.Accounts;

namespace LedgerLite.Application.Accounts;

// ---------- Requests (what a client may send) ----------

/// <summary>POST /api/accounts</summary>
public sealed record OpenAccountRequest(
    int CustomerId,
    string AccountType,        // "CHEQUING" | "SAVINGS" | "CREDIT", validated in 5.3
    string Currency,           // "CAD" | "USD"
    decimal CreditLimit = 0m);

/// <summary>POST /api/accounts/{id}/deposits and /withdrawals</summary>
public sealed record MoneyRequest(decimal Amount);

// ---------- Responses (what we choose to show) ----------

public sealed record AccountResponse(
    int AccountId,
    string AccountNumber,
    int CustomerId,
    string AccountType,
    string Currency,
    string Status,
    decimal Balance,
    decimal CreditLimit,
    DateOnly OpenedDate);

/// <summary>One page of results plus the numbers a UI needs for paging controls.</summary>
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

// ---------- Mapping: entity → response ----------

public static class AccountMappings
{
    public static AccountResponse ToResponse(this Account a) => new(
        a.AccountId,
        a.AccountNumber,
        a.CustomerId,
        a.AccountType.ToString().ToUpperInvariant(),
        a.Currency,
        a.Status.ToString().ToUpperInvariant(),
        a.Balance,
        a.CreditLimit,
        a.OpenedDate);
}