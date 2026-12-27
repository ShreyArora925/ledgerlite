using LedgerLite.Application.Abstractions;
using LedgerLite.Application.Accounts;
using LedgerLite.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace LedgerLite.Infrastructure.Persistence.Repositories;

internal sealed class EfAccountRepository(LedgerDbContext db) : IAccountRepository
{
    // ---------------- Write side ----------------

    public Task<Account?> GetByIdAsync(int accountId, CancellationToken ct)
        => db.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId, ct);

    public void Add(Account account)
        => db.Accounts.Add(account);

    public Task SaveChangesAsync(CancellationToken ct)
        => db.SaveChangesAsync(ct);

    // ---------------- Read side ----------------

    public async Task<IReadOnlyList<Account>> ListAsync(int page, int pageSize, CancellationToken ct)
        => await db.Accounts
            .AsNoTracking()
            .OrderBy(a => a.AccountId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    public Task<int> CountAsync(CancellationToken ct)
        => db.Accounts.CountAsync(ct);

    public Task<AccountDetailsResponse?> GetDetailsAsync(int accountId, int recentCount, CancellationToken ct)
        => db.Accounts
            .Where(a => a.AccountId == accountId)
            .Select(a => new AccountDetailsResponse(
                new AccountResponse(
                    a.AccountId,
                    a.AccountNumber,
                    a.CustomerId,
                    a.AccountType.ToString().ToUpper(),
                    a.Currency,
                    a.Status.ToString().ToUpper(),
                    a.Balance,
                    a.CreditLimit,
                    a.OpenedDate),
                a.Transactions                                  // navigate inside Select, no Include
                    .OrderByDescending(t => t.CreatedAtUtc)
                    .ThenByDescending(t => t.TransactionId)      // tie-breaker: stable order
                    .Take(recentCount)
                    .Select(t => new TransactionResponse(
                        t.TransactionId,
                        t.Type.ToString().ToUpper(),
                        t.Amount,
                        t.BalanceAfter,
                        t.CreatedAtUtc))
                    .ToList()))
            .FirstOrDefaultAsync(ct);

    public async Task<PagedResponse<TransactionResponse>> GetTransactionsPageAsync(
        int accountId, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Transactions.Where(t => t.AccountId == accountId);   // IQueryable, nothing runs yet

        var total = await query.CountAsync(ct);                           // SQL 1: SELECT COUNT(*)

        var items = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .ThenByDescending(t => t.TransactionId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TransactionResponse(
                t.TransactionId,
                t.Type.ToString().ToUpper(),
                t.Amount,
                t.BalanceAfter,
                t.CreatedAtUtc))
            .ToListAsync(ct);                                             // SQL 2: the page

        return new PagedResponse<TransactionResponse>(items, page, pageSize, total);
    }

    public Task<bool> CustomerExistsAsync(int customerId, CancellationToken ct)
    => db.Customers.AnyAsync(c => c.CustomerId == customerId, ct);

    public async Task<string> NextAccountNumberAsync(CancellationToken ct)
    {
        var rows = await db.Database
            .SqlQuery<long>($"SELECT NEXT VALUE FOR dbo.AccountNumberSeq AS [Value]")
            .ToListAsync(ct);

        return $"ACC{rows[0]}";
    }
}