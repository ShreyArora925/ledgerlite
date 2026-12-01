using LedgerLite.Domain.Accounts;
using Microsoft.EntityFrameworkCore;

namespace LedgerLite.Infrastructure.Persistence
{
    public class LedgerDbContext(DbContextOptions<LedgerDbContext> options) : DbContext(options)
    {
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LedgerDbContext).Assembly);
        }
    }
}
