using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LedgerLite.Concepts.EfCore;

public sealed class ConceptsDbContext : DbContext
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();

    // Console app, no DI → OnConfiguring is fine here (in the API we use AddDbContext)
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlServer("Server=localhost;Database=LedgerLite_Concepts;Trusted_Connection=True;TrustServerCertificate=True;")
               .LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name], LogLevel.Information);

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Book>().Property(b => b.Price).HasPrecision(10, 2);
}