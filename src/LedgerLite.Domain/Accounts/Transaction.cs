namespace LedgerLite.Domain.Accounts;

/// <summary>
/// One immutable ledger entry. Created only by Account (via Credit/Debit),
/// never updated or deleted; corrections are new reversing entries.
/// </summary>
public class Transaction
{
    public long TransactionId { get; private set; }
    public int AccountId { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }          // always positive; Type gives the direction
    public decimal BalanceAfter { get; private set; }    // snapshot of the balance after this entry
    public DateTime CreatedAtUtc { get; private set; }

    // For EF Core: it creates an empty object, then fills properties from the row.
    // Private, so our own code can't create an unvalidated Transaction.
    private Transaction() { }

    internal static Transaction Credit(int accountId, decimal amount, decimal balanceAfter) =>
        new()
        {
            AccountId = accountId,
            Type = TransactionType.Credit,
            Amount = amount,
            BalanceAfter = balanceAfter,
            CreatedAtUtc = DateTime.UtcNow
        };

    internal static Transaction Debit(int accountId, decimal amount, decimal balanceAfter) =>
        new()
        {
            AccountId = accountId,
            Type = TransactionType.Debit,
            Amount = amount,
            BalanceAfter = balanceAfter,
            CreatedAtUtc = DateTime.UtcNow
        };
}