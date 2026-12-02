using National_Bank_Management_System.Contexts;
using National_Bank_Management_System.Entities;

namespace National_Bank_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

           using BankManagementSystemDbContext context = new BankManagementSystemDbContext();

            BankSystem.UpdateAccountStatus(context);
        }
    }
}
