namespace LedgerLite.Domain.Accounts;

public class Transaction
{
    public long TransactionId { get; private set; }
    public int AccountId { get; private set; }
    public TransactionType TransactionType { get; private set; }
    public decimal Amount { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Transaction() { }

    internal static Transaction Create(int accountId, TransactionType transactionType, decimal amount, decimal balanceAfter) =>
        new()
        {
            AccountId = accountId,
            TransactionType = TransactionType.Credit,
            Amount = amount,
            BalanceAfter = balanceAfter,
            CreatedAtUtc = DateTime.UtcNow
        };

    internal static Transaction Debit(int accountId, decimal amount, decimal balanceAfter) =>
        new()
        {
            AccountId = accountId,
            TransactionType = TransactionType.Debit,
            Amount = amount,
            BalanceAfter = balanceAfter,
            CreatedAtUtc = DateTime.UtcNow
        };


}
