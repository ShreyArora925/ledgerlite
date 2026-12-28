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

/// <summary>One ledger entry as the API shows it.</summary>
public sealed record TransactionResponse(
    long TransactionId,
    string Type,               // "CREDIT" | "DEBIT"
    decimal Amount,
    decimal BalanceAfter,
    DateTime CreatedAtUtc);

/// <summary>GET /api/accounts/{id}: the account plus its most recent ledger entries.</summary>
public sealed record AccountDetailsResponse(
    AccountResponse Account,
    IReadOnlyList<TransactionResponse> RecentTransactions);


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
/// <summary>POST /api/transfers</summary>
public sealed record TransferRequest(int FromAccountId, int ToAccountId, decimal Amount);