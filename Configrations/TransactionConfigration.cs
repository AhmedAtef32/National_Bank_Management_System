using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using National_Bank_Management_System.Modals;

namespace National_Bank_Management_System.Configrations
{
    internal class TransactionConfigration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");

            builder.HasKey(t => t.TransactionNumber);

            builder.Property(t => t.TransactionDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.Amount)
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(t => t.TransactionType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId)
                .IsRequired();
        }
    }
}