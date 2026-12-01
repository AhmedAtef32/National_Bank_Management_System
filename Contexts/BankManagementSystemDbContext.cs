using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Contexts
{
    internal class BankManagementSystemDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=BankManagementSystem;Trusted_Connection=True;ServerTrustCertificate=True");
        }
    }
}
