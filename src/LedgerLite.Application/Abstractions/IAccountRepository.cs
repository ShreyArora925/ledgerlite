using LedgerLite.Application.Accounts;
using LedgerLite.Domain.Accounts;

namespace LedgerLite.Application.Abstractions
{
    public interface IAccountRepository
    {
        Task<Account?> GetByIdAsync(int accountId, CancellationToken ct);
        Task<IReadOnlyList<Account>> ListAsync(int page, int pageSize, CancellationToken ct);
        Task<int> CountAsync(CancellationToken ct);
        void Add(Account account);
        Task<AccountDetailsResponse?> GetDetailsAsync(int accountId, int recentCount, CancellationToken ct);
        Task<PagedResponse<TransactionResponse>> GetTransactionsPageAsync(int accountId, int page, int pageSize, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);

    }
}
