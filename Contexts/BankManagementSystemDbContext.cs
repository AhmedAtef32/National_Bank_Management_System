using Microsoft.EntityFrameworkCore;
using National_Bank_Management_System.Configrations;
using National_Bank_Management_System.Modals;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Contexts
{
    internal class BankManagementSystemDbContext : DbContext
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

        public DbSet<Branch> branches { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<Manager> managers { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<CustomerAccounts> customerAccounts { get; set; }
        public DbSet<Transaction> transactions { get; set; }
    }
}
