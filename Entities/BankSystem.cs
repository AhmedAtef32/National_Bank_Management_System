using Microsoft.EntityFrameworkCore;
using National_Bank_Management_System.Contexts;
using National_Bank_Management_System.Enums;
using National_Bank_Management_System.Modals;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Entities
{
    internal static class BankSystem
    {
        public static void AddCustomer(BankManagementSystemDbContext context)
        {

            string fullname = default;
            string nationalId = default;
            DateOnly dateOfBirth = default;
            string email = default;
            string phoneNumber = default;
            string address = default;
            CustomerType customerType = default;

            Console.WriteLine("---- Add Customer ----");

            fullname = Helpers.UserInputHelper.StringInput("FullName: ");
            nationalId = Helpers.UserInputHelper.ValidateStringInput("National ID: ", 14);
            dateOfBirth = Helpers.UserInputHelper.DateInput("Date of Birth: ");
            email = Helpers.UserInputHelper.StringInput("Email: ");
            phoneNumber = Helpers.UserInputHelper.ValidateStringInput("Phone Number: ", 11);
            address = Helpers.UserInputHelper.StringInput("Address: ");

            Console.WriteLine("Customer Type: ");
            Console.WriteLine("1. Individual");
            Console.WriteLine("2. Business");
            int choice = Helpers.UserInputHelper.IntInput("Choose : ", 2);
            customerType = (CustomerType)choice;

            var customer = new Customer()
            {
                FullName = fullname,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phoneNumber,
                Address = address,
                CustomerType = customerType

            };

            context.customers.Add(customer);

            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Customer Created successfully. CustomerId = {customer.Id}");
            Console.ResetColor();

        }


        public static void OpenAccount(BankManagementSystemDbContext context)
        {
            Console.WriteLine("---- Open New Account ----");

            int branchindex;
            string branchCode;
            int CustomerId;
            int AccountTypeNumber;
            int OwnerShipRoleNumber;

            var branches = context.branches.ToList().Select((b, index) => new { index = index + 1, b.Code });

            if (branches.Count() == 0)
            {
                Console.WriteLine("No branches are available. Please create a branch first before opening a new account.");
                return;
            }

            var customers = context.customers.ToList();

            if (customers.Count() == 0)
            {
                Console.WriteLine("No customers are registered. Please create a customer first before opening a new account.");
                return;
            }

            Console.WriteLine("select Branch Number : ");

            foreach (var b in branches)
            {
                Console.WriteLine($"{b.index} - {b.Code}");
            }


            branchindex = Helpers.UserInputHelper.IntInput("Choose : ", branches.Count());

            branchCode = branches.Where(b => b.index == branchindex).Select(b => b.Code).FirstOrDefault()!;




            CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");

            bool isCustomerIdExist = customers.Any(c => c.Id == CustomerId);

            while (!isCustomerIdExist)
            {
                Console.WriteLine("Customer ID does not exist. Please try again.");
                CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");
                isCustomerIdExist = customers.Any(c => c.Id == CustomerId);
            }

            Console.WriteLine("Select Account Type :");
            Console.WriteLine("1 - Saving");
            Console.WriteLine("2 - Current");
            Console.WriteLine("3 - Business");

            AccountTypeNumber = Helpers.UserInputHelper.IntInput("Choice : ", 3);

            Console.WriteLine("Select Ownership Role :");
            Console.WriteLine("1 - Primary");
            Console.WriteLine("2 - CoHolder");

            OwnerShipRoleNumber = Helpers.UserInputHelper.IntInput("Choice : ", 2);

            var account = new Account() { BranchId = branchCode, AccountType = (AccountType)AccountTypeNumber, CurrentBalance = 0 };


            context.accounts.Add(account);

            context.SaveChanges();


            var customerAccount = new CustomerAccounts() { AccountId = account.AccountNumber, CustomerId = CustomerId, OwnerShipType = (OWnerShipRole)OwnerShipRoleNumber, AccountStatus = AccountStatus.Active };

            context.customerAccounts.Add(customerAccount);

            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Account {customerAccount.AccountId} Created successfully and Linked to CustomerId = {customerAccount.CustomerId} as {(OWnerShipRole)OwnerShipRoleNumber}");
            Console.ResetColor();
        }


        public static void UpdateAccountStatus(BankManagementSystemDbContext context)
        {
            Console.WriteLine("---- Update Account Status ----");

            int AccountNumber;
            int CustomerId;

            var accounts = context.accounts.ToList();

            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts are available. Please open an account first.");
                return;
            }

            var customers = context.customers.ToList();

            if (customers.Count() == 0)
            {
                Console.WriteLine("No customers are registered. Please create a customer first before opening a new account.");
                return;
            }

            AccountNumber = Helpers.UserInputHelper.IntInput("Enter Account Number: ");

            var account = accounts
                .FirstOrDefault(a => a.AccountNumber == AccountNumber);

            while (account == null)
            {
                Console.WriteLine("Account Number does not exist. Please try again.");

                AccountNumber = Helpers.UserInputHelper.IntInput("Enter Account Number: ");

                account = accounts
                    .FirstOrDefault(a => a.AccountNumber == AccountNumber);
            }


            CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");

            bool isCustomerIdExist = customers.Any(c => c.Id == CustomerId);

            while (!isCustomerIdExist)
            {
                Console.WriteLine("Customer ID does not exist. Please try again.");
                CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");
                isCustomerIdExist = customers.Any(c => c.Id == CustomerId);
            }

            var customer = context.customers
               .FirstOrDefault(c => c.Id == CustomerId);

            while (customer == null)
            {
                Console.WriteLine("Customer ID does not exist. Please try again.");

                CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");

                customer = context.customers
                    .FirstOrDefault(c => c.Id == CustomerId);
            }

            var customerAccount = context.customerAccounts
                .FirstOrDefault(ca =>
                    ca.AccountId == AccountNumber &&
                    ca.CustomerId == CustomerId);

            while (customerAccount == null)
            {
                Console.WriteLine("This customer is not linked to the specified account. Please try again.");

                CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");

                customerAccount = context.customerAccounts
                    .FirstOrDefault(ca =>
                        ca.AccountId == AccountNumber &&
                        ca.CustomerId == CustomerId);
            }

            Console.WriteLine("\nSelect New Account Status:");
            Console.WriteLine("1 - Active");
            Console.WriteLine("2 - Closed");

            int statusNumber = Helpers.UserInputHelper.IntInput("Choice: ", 2);

            customerAccount.AccountStatus = (AccountStatus)statusNumber;

            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(
                $"Account {AccountNumber} status for Customer {CustomerId} updated successfully to {customerAccount.AccountStatus}.");

            Console.ResetColor();
        }


        public static void RemoveAnAccountFromACustomer(BankManagementSystemDbContext context)
        {
            Console.WriteLine("---- Remove An Account From A Customer ----");

            int CustomerId;
            int AccountNumber;

            var customers = context.customers.ToList();
            var accounts = context.accounts.ToList();


            if (customers.Count == 0)
            {
                Console.WriteLine("No customers are registered. Please create a customer first.");
                return;
            }

            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts are available. Please open an account first.");
                return;
            }


            CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");

            var customer = customers.FirstOrDefault(c => c.Id == CustomerId);

            while (customer == null)
            {
                Console.WriteLine("Customer ID does not exist. Please try again.");

                CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");

                customer = customers.FirstOrDefault(c => c.Id == CustomerId);
            }

            AccountNumber = Helpers.UserInputHelper.IntInput("Enter Account Number: ");

            var account = accounts.FirstOrDefault(a => a.AccountNumber == AccountNumber);

            while (account == null)
            {
                Console.WriteLine("Account Number does not exist. Please try again.");

                AccountNumber = Helpers.UserInputHelper.IntInput("Enter Account Number: ");

                account = accounts.FirstOrDefault(a => a.AccountNumber == AccountNumber);
            }


            bool isAccountLinkedToCustomer = context.customerAccounts.Any(ca => ca.AccountId == AccountNumber && ca.CustomerId == CustomerId);

            while (!isAccountLinkedToCustomer)
            {
                Console.WriteLine("This account is not linked to the specified customer. Please try again.");

                AccountNumber = Helpers.UserInputHelper.IntInput("Enter Account Number: ");

                isAccountLinkedToCustomer = context.customerAccounts
                    .Any(ca => ca.AccountId == AccountNumber && ca.CustomerId == CustomerId);
            }

            var customerAccount = context.customerAccounts.FirstOrDefault(ca => ca.AccountId == AccountNumber && ca.CustomerId == CustomerId);

            context.customerAccounts.Remove(customerAccount);

            context.SaveChanges();


            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine($"Ownership Link Deleted");

            Console.ResetColor();

            var CustomerAccounts = context.customerAccounts.Where(ca => ca.AccountId == AccountNumber).ToList();

            if (CustomerAccounts.Count == 0)
            {

                context.accounts.Remove(account);
                context.SaveChanges();

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine($"That was The last Owner - account '{account.AccountNumber}' was also Removed");

                Console.ResetColor();
            }

        }

        public static void CustomerList(BankManagementSystemDbContext context)
        {
            Console.WriteLine("========== Customers List ==========\n");


            var customers = context.customers.Include(c => c.CustomerAccounts).ThenInclude(ca=>ca.Account).ThenInclude(a=>a.Branch).ToList();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers are registered.");
                return;
            }

            foreach(var c in customers)
            {
                Console.WriteLine($"{c.FullName} ({c.CustomerType})");

                if (c.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("(No Accounts)");
                }
                else
                {
                    foreach (var account in c.CustomerAccounts)
                    {
                        Console.WriteLine($"Branch Code :{account.Account.BranchId}, Account Number : {account.Account.AccountNumber} ,Account Type : {account.Account.AccountType}, Account Balance : {account.Account.CurrentBalance}, OwnerShip Type : {account.OwnerShipType}, AccountStatus : {account.AccountStatus}, Branch Name : {account.Account.Branch.Name}");
                    }

                }

                Console.WriteLine();

            }

        }


    }


}

