using LedgerLite.Domain.Common;

namespace LedgerLite.Domain.Accounts;

/// <summary>
/// A bank account. Owns its business rules: the balance can only change through
/// Deposit/Withdraw, and every change records a ledger entry (Transaction).
/// </summary>
public class Account
{
    private readonly List<Transaction> _transactions = [];

    public int AccountId { get; private set; }
    public int CustomerId { get; private set; }
    public string AccountNumber { get; private set; } = string.Empty;
    public AccountType AccountType { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public AccountStatus Status { get; private set; }
    public decimal Balance { get; private set; }
    public decimal CreditLimit { get; private set; }
    public decimal OverdraftLimit { get; private set; }
    public DateOnly OpenedDate { get; private set; }

    /// <summary>New ledger entries created in this unit of work (not the full history).</summary>
    public IReadOnlyCollection<Transaction> Transactions => _transactions;

    private Account() { }   // for EF Core

    /// <summary>Opens a new account. The only way to create an Account in code.</summary>
    public static Account Open(int customerId, string accountNumber, AccountType accountType,
                               string currency, decimal creditLimit = 0m)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new DomainException("Account number is required.");

        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new DomainException("Currency must be a 3-letter code.");

        if (accountType == AccountType.Credit && creditLimit <= 0)
            throw new DomainException("A credit account needs a credit limit greater than zero.");

        if (accountType != AccountType.Credit && creditLimit != 0)
            throw new DomainException("Only credit accounts can have a credit limit.");

        return new Account
        {
            CustomerId = customerId,
            AccountNumber = accountNumber,
            AccountType = accountType,
            Currency = currency.ToUpperInvariant(),
            Status = AccountStatus.Active,
            Balance = 0m,
            CreditLimit = creditLimit,
            OverdraftLimit = 0m,                                  // MVP: no overdraft
            OpenedDate = DateOnly.FromDateTime(DateTime.UtcNow)   // matches SQL 'date'
        };
    }

    // R3: how far below zero this account may go (computed on every read)
    private decimal Limit => AccountType switch
    {
        AccountType.Credit => CreditLimit,
        AccountType.Chequing => OverdraftLimit,
        _ => 0m   // Savings
    };

    public void Deposit(decimal amount)
    {
        EnsurePositive(amount);                                            // R1
        EnsureActive();                                                    // R2

        Balance += amount;
        _transactions.Add(Transaction.Credit(AccountId, amount, Balance)); // R6
    }

    public void Withdraw(decimal amount)
    {
        EnsurePositive(amount);                                            // R1
        EnsureActive();                                                    // R2 (Frozen and Closed both blocked)

        if (Balance - amount < -Limit)                                     // R3
            throw new DomainException("Insufficient funds.");

        Balance -= amount;
        _transactions.Add(Transaction.Debit(AccountId, amount, Balance));  // R6
    }

    private static void EnsurePositive(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Amount must be greater than zero.");
    }

    private void EnsureActive()
    {
        if (Status != AccountStatus.Active)
            throw new DomainException("Account is not active.");
    }
}