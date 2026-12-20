using LedgerLite.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LedgerLite.Infrastructure.Persistence.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Account", "dbo");
        builder.HasKey(a => a.AccountId);

        builder.Property(a => a.CustomerId)
            .IsRequired();

        builder.Property(a => a.AccountNumber)
            .HasMaxLength(20)
            .IsUnicode(false);
        builder.HasIndex(a => a.AccountNumber).IsUnique();

        builder.Property(a => a.AccountType)
            .IsRequired()
            .HasMaxLength(10)
            .IsUnicode(false)
            .HasConversion(
                v => v.ToString().ToUpperInvariant(),
                v => Enum.Parse<AccountType>(v, true));

        builder.Property(a => a.Currency)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsUnicode(false);

        builder.Property(a => a.Status)
            .HasMaxLength(10)
            .IsUnicode(false)
            .HasConversion(
                v => v.ToString().ToUpperInvariant(),
                v => Enum.Parse<AccountStatus>(v, true));

        builder.Property(a => a.Balance)
            .HasPrecision(18, 2)
            .IsRequired();
        builder.Property(a => a.CreditLimit)
            .HasPrecision(18, 2)
            .IsRequired();
        builder.Property(a => a.OverdraftLimit)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.OpenedDate)
            .HasColumnType("date")
            .IsRequired();

        // 5. Shadow property: in SQL and in EF's model, NOT in Account.cs
        builder.Property<byte[]>("RowVersion").IsRowVersion();

        // 6. One Account → many Transactions, no navigation back; EF uses the _transactions field
        builder.HasMany(a => a.Transactions)
               .WithOne()
               .HasForeignKey(t => t.AccountId);
        builder.Navigation(a => a.Transactions)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}