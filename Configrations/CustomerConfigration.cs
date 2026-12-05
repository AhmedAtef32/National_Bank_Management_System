using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using National_Bank_Management_System.Modals;

namespace National_Bank_Management_System.Configrations
{
    internal class CustomerConfigration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.NationalId)
                .HasMaxLength(14)
                .IsRequired();

            builder.Property(c => c.FullName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(c => c.Address)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(c => c.PhoneNumber)
                .HasMaxLength(11)
                .IsRequired();

            builder.Property(c => c.CustomerType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.DateOfBirth)
                .IsRequired();

            builder.ToTable(t => t.HasCheckConstraint("CK_Customers_Email_Format", "[Email] LIKE '%_@_%._%'"));


        }
    }
}