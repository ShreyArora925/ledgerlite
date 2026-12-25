using LedgerLite.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace LedgerLite.Infrastructure.Persistence.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customer", "dbo");
            builder.HasKey(c => c.CustomerId);

            builder.Property(c => c.FirstName).HasMaxLength(50);   // nvarchar(50): Unicode is the default
            builder.Property(c => c.LastName).HasMaxLength(50);
            builder.Property(c => c.Email).HasMaxLength(100);
            builder.Property(c => c.City).HasMaxLength(50);

            builder.HasMany(c => c.Accounts)
                .WithOne()
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(c => c.Accounts)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

        }

    }
}
