using LedgerLite.Application.Abstractions;
using LedgerLite.Application.Common;
using LedgerLite.Domain.Accounts;
using LedgerLite.Domain.Common;

namespace LedgerLite.Application.Accounts;

public class AccountService(IAccountRepository accounts)
{
    private const int RecentTransactionCount = 10;

    // ---------- Reads ----------

    public async Task<AccountDetailsResponse> GetAsync(int accountId, CancellationToken ct)
        => await accounts.GetDetailsAsync(accountId, RecentTransactionCount, ct)
           ?? throw new NotFoundException($"Account {accountId} not found.");

    public async Task<PagedResponse<AccountResponse>> ListAsync(int page, int pageSize, CancellationToken ct)
    {
        var total = await accounts.CountAsync(ct);
        var items = await accounts.ListAsync(page, pageSize, ct);

        return new PagedResponse<AccountResponse>(
            items.Select(a => a.ToResponse()).ToList(), page, pageSize, total);
    }

    public async Task<PagedResponse<TransactionResponse>> GetTransactionsAsync(
        int accountId, int page, int pageSize, CancellationToken ct)
    {
        _ = await accounts.GetByIdAsync(accountId, ct)
            ?? throw new NotFoundException($"Account {accountId} not found.");

        return await accounts.GetTransactionsPageAsync(accountId, page, pageSize, ct);
    }

    // ---------- Writes ----------

    public async Task<AccountResponse> OpenAsync(OpenAccountRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<AccountType>(request.AccountType, ignoreCase: true, out var accountType))
            throw new DomainException($"Unknown account type '{request.AccountType}'.");

        if (!await accounts.CustomerExistsAsync(request.CustomerId, ct))
            throw new NotFoundException($"Customer {request.CustomerId} not found.");

        var accountNumber = await accounts.NextAccountNumberAsync(ct);

        var account = Account.Open(
            request.CustomerId, accountNumber, accountType, request.Currency, request.CreditLimit);

        accounts.Add(account);
        await accounts.SaveChangesAsync(ct);   // AccountId gets its real value here

        return account.ToResponse();
    }

    public async Task<AccountResponse> DepositAsync(int accountId, decimal amount, CancellationToken ct)
    {
        var account = await accounts.GetByIdAsync(accountId, ct)
            ?? throw new NotFoundException($"Account {accountId} not found.");

        account.Deposit(amount);
        await accounts.SaveChangesAsync(ct);

        return account.ToResponse();
    }

    public async Task<AccountResponse> WithdrawAsync(int accountId, decimal amount, CancellationToken ct)
    {
        var account = await accounts.GetByIdAsync(accountId, ct)
            ?? throw new NotFoundException($"Account {accountId} not found.");

        account.Withdraw(amount);
        await accounts.SaveChangesAsync(ct);

        return account.ToResponse();
    }
}