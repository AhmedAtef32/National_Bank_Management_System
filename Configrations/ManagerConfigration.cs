using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using National_Bank_Management_System.Modals;

namespace National_Bank_Management_System.Configrations
{
    internal class ManagerConfigration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(m => m.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(m => m.PhoneNumber)
                .HasMaxLength(11)
                .IsRequired();

            builder.Property(m => m.HireDate)
                .HasDefaultValueSql("GetDate()")
                .IsRequired();

    
        }
    }
}