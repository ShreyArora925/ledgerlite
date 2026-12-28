using LedgerLite.Application.Abstractions;
using LedgerLite.Application.Common;
using LedgerLite.Domain.Common;
using Microsoft.Extensions.Options;

namespace LedgerLite.Application.Accounts;

/// <summary>Moves money between two accounts as one atomic unit of work.</summary>
public sealed class TransferService(IAccountRepository accounts , IOptionsSnapshot<TransferSettings> options )
{
    private readonly TransferSettings transferSettings = options.Value;
    public async Task TransferAsync(int fromAccountId, int toAccountId, decimal amount, CancellationToken ct)
    {
        if (fromAccountId == toAccountId)
            throw new DomainException("Cannot transfer to the same account.");

        // 1. Load both (tracked: same DbContext, same change tracker)
        var from = await accounts.GetByIdAsync(fromAccountId, ct)
                   ?? throw new NotFoundException($"Account {fromAccountId} not found.");
        var to = await accounts.GetByIdAsync(toAccountId, ct)
                 ?? throw new NotFoundException($"Account {toAccountId} not found.");

        if (from.Currency != to.Currency)
            throw new DomainException("Transfers between different currencies are not supported.");

        // 2. Domain rules, in memory. If either throws, nothing reaches the database.
        from.Withdraw(amount);   // positive, active, within limit → DEBIT ledger entry
        to.Deposit(amount);      // positive, active              → CREDIT ledger entry

        // 3. ONE SaveChanges = ONE transaction: 2 UPDATEs + 2 INSERTs, all or nothing
        await accounts.SaveChangesAsync(ct);
    }
}