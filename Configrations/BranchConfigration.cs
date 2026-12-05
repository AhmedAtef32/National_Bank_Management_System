using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using National_Bank_Management_System.Modals;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Configrations
{
    internal class BranchConfigration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable(name: "Branches");
            builder.HasKey(b => b.Code);
            builder.Property(b => b.Code).HasMaxLength(30);
            builder.Property(b => b.Name).HasMaxLength(80).IsRequired();
            builder.Property(b => b.Address).HasMaxLength(150).IsRequired();
            builder.Property(b => b.PhoneNumber).HasMaxLength(11).IsRequired();

            builder.HasOne(b => b.BranchManager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Branch>(b => b.ManagerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasData(

                new Branch
                {
                    Code = "BR001",
                    Name = "Downtown Branch",
                    Address = "123 Main Street, Downtown",
                    PhoneNumber = "01278699200",
                    ManagerId = 1
                },
                new Branch
                {
                    Code = "BR002",
                    Name = "Uptown Branch",
                    Address = "456 Elm Street, Uptown",
                    PhoneNumber = "01278699201",
                    ManagerId = 2
                },
                new Branch
                {
                    Code = "BR003",
                    Name = "Suburban Branch",
                    Address = "789 Oak Avenue, Suburbia",
                    PhoneNumber = "01278699202",
                    ManagerId = 3
                }
            );

        }
    }
}
