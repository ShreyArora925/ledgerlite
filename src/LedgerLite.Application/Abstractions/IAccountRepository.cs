using LedgerLite.Application.Accounts;
using LedgerLite.Domain.Accounts;

namespace LedgerLite.Application.Abstractions
{
    public interface IAccountRepository
    {
        // Write side
        Task<Account?> GetByIdAsync(int accountId, CancellationToken ct);
        Task<bool> CustomerExistsAsync(int customerId, CancellationToken ct);
        Task<string> NextAccountNumberAsync(CancellationToken ct);
        void Add(Account account);
        Task SaveChangesAsync(CancellationToken ct);

        // Read side
        Task<IReadOnlyList<Account>> ListAsync(int page, int pageSize, CancellationToken ct);
        Task<int> CountAsync(CancellationToken ct);
        Task<AccountDetailsResponse?> GetDetailsAsync(int accountId, int recentCount, CancellationToken ct);
        Task<PagedResponse<TransactionResponse>> GetTransactionsPageAsync(int accountId, int page, int pageSize, CancellationToken ct);

    }
}
