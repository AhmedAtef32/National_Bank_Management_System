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


            builder.HasData(


                new Manager
                {
                    Id = 1,
                    FullName = "John Doe",
                    Email = "john.doe@example.com",
                    PhoneNumber = "01278699333"
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Jane Smith",
                    Email = "jane.smith@example.com",
                    PhoneNumber = "01278699444",
                },
                new Manager
                {
                    Id = 3,
                    FullName = "Michael Johnson",
                    Email = "michael.johnson@example.com",
                    PhoneNumber = "01278699555"
                }

            );
        }
    }
}