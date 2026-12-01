using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using National_Bank_Management_System.Modals;

namespace National_Bank_Management_System.Configrations
{
    internal class CustomerAccountsConfigration : IEntityTypeConfiguration<CustomerAccounts>
    {
        public void Configure(EntityTypeBuilder<CustomerAccounts> builder)
        {
            builder.ToTable("CustomerAccounts");

            builder.HasKey(ca => new { ca.AccountId, ca.CustomerId });

            builder.Property(ca => ca.OwnerShipStartDate)
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            builder.Property(ca => ca.OwnerShipType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(ca => ca.AccountStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId)
                .IsRequired();

            builder.HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountId)
                .IsRequired();
        }
    }
}