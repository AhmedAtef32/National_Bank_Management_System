using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using National_Bank_Management_System.Modals;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Configrations
{
    internal class AccountConfigration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.AccountNumber);

            builder.Property(a => a.AccountNumber).ValueGeneratedNever();

            builder.Property(a => a.CurrentBalance)
                .HasPrecision(10,2)
                .IsRequired();

            builder.Property(a => a.AccountType).HasMaxLength(30)
                .HasConversion<string>();

            builder.Property(a => a.OpeningDate)
                .HasDefaultValueSql("GetDate()");

            builder.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a=>a.BranchId)
                .IsRequired();

        }
    }
}
