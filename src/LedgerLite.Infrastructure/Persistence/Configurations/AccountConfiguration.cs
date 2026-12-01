using LedgerLite.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LedgerLite.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Account", "dbo");
        builder.HasKey(a => a.AccountId);

        builder.Property(a => a.AccountNumber).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.HasIndex(a => a.AccountNumber).IsUnique();   // mirrors UQ_Account_AccountNumber

        // enum <-> UPPERCASE text ('CHEQUING', 'ACTIVE', ...)
        builder.Property(a => a.AccountType)
            .HasConversion(v => v.ToString().ToUpperInvariant(),
                           v => Enum.Parse<AccountType>(v, true))
            .HasMaxLength(10).IsUnicode(false);

        builder.Property(a => a.Status)
            .HasConversion(v => v.ToString().ToUpperInvariant(),
                           v => Enum.Parse<AccountStatus>(v, true))
            .HasMaxLength(10).IsUnicode(false);

        builder.Property(a => a.Currency).HasMaxLength(3).IsFixedLength().IsUnicode(false);

        builder.Property(a => a.Balance).HasPrecision(18, 2);
        builder.Property(a => a.CreditLimit).HasPrecision(18, 2);
        builder.Property(a => a.OverdraftLimit).HasPrecision(18, 2);
        builder.Property(a => a.OpenedDate).HasColumnType("date");

        // Concurrency token as a SHADOW property: EF knows it, the domain class doesn't
        builder.Property<byte[]>("RowVersion").IsRowVersion();

        // New ledger entries: EF reads/writes the private _transactions field
        builder.HasMany(a => a.Transactions)
               .WithOne()
               .HasForeignKey(t => t.AccountId);
        builder.Navigation(a => a.Transactions)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
