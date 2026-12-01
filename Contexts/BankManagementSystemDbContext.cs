using Microsoft.EntityFrameworkCore;
using National_Bank_Management_System.Configrations;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Contexts
{
    internal class BankManagementSystemDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=BankManagementSystem;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new BranchConfigration());
            modelBuilder.ApplyConfiguration(new AccountConfigration());
            modelBuilder.ApplyConfiguration(new CustomerAccountsConfigration());
            modelBuilder.ApplyConfiguration(new CustomerConfigration());
            modelBuilder.ApplyConfiguration(new ManagerConfigration());
            modelBuilder.ApplyConfiguration(new TransactionConfigration());
        }
    }
}
