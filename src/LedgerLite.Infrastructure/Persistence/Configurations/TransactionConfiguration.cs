using Microsoft.EntityFrameworkCore;
using LedgerLite.Domain.Accounts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LedgerLite.Infrastructure.Persistence.Configurations;

internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    { 
        builder.ToTable("AccountTransaction");
        builder.HasKey(t => t.TransactionId);

        builder.Property(t => t.Amount)
            .HasPrecision(18, 2);

        builder.Property(t => t.BalanceAfter)
            .HasPrecision(18, 2);

        builder.Property(t => t.CreatedAtUtc)
            .HasColumnType("datetime2(3)");

        builder.Property(t => t.Type)
            .IsRequired()
            .HasMaxLength(6)
            .IsUnicode(false)
            .HasConversion(t => t.ToString().ToUpperInvariant(), 
            t => (TransactionType)Enum.Parse<TransactionType>( t, true));
    }
    
}