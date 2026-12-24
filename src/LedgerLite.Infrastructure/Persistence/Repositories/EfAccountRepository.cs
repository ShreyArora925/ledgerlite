using LedgerLite.Application.Abstractions;
using LedgerLite.Domain.Accounts;
using Microsoft.EntityFrameworkCore;

namespace LedgerLite.Infrastructure.Persistence.Repositories;

internal sealed class EfAccountRepository(LedgerDbContext db) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(int accountId, CancellationToken ct) 
        => db.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId, ct);

    public async Task<IReadOnlyList<Account>> ListAsync(int page, int pageSize, CancellationToken ct)
        => await db.Accounts
        .AsNoTracking()
        .OrderBy(a => a.AccountId)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(ct); 

    public Task<int> CountAsync(CancellationToken ct)
        => db.Accounts.CountAsync(ct);

    public void Add(Account account)
        => db.Accounts.Add(account);

    public Task SaveChangesAsync(CancellationToken ct)
        => db.SaveChangesAsync(ct);

}