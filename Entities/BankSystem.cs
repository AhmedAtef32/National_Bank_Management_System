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


        public static void StartSystem(BankManagementSystemDbContext context)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("\n====================================");
                Console.WriteLine("       National Bank - Management");
                Console.WriteLine("====================================");
                Console.WriteLine("1 - Add a new Customer");
                Console.WriteLine("2 - Open a New Account For a Customer");
                Console.WriteLine("3 - Update Account Status (Active / Closed)");
                Console.WriteLine("4 - Remove an Account From a Customer");
                Console.WriteLine("5 - List All Customers (With Accounts)");
                Console.WriteLine("6 - Exit");
                Console.WriteLine("------------------------------------");

                int choice = Helpers.UserInputHelper.IntInput("Choose an Option: ", 6);

                switch (choice)
                {
                    case 1:
                        AddCustomer(context);
                        break;

                    case 2:
                        OpenAccount(context);
                        break;

                    case 3:
                        UpdateAccountStatus(context);
                        break;

                    case 4:
                        RemoveAnAccountFromACustomer(context);
                        break;

                    case 5:
                        CustomerList(context);
                        break;

                    case 6:
                        isRunning = false;
                        Console.WriteLine("Thank you for using National Bank Management System!");
                        continue;
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey();
            }
        }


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

            var customers = context.customers.ToList();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers are registered. Please create a customer first before opening a new account.");
                return;
            }

            int CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");

            while (!customers.Any(c => c.Id == CustomerId))
            {
                Console.WriteLine("Customer ID does not exist. Please try again.");
                CustomerId = Helpers.UserInputHelper.IntInput("Enter Customer ID: ");
            }

            int AccountNumber = Helpers.UserInputHelper.IntInput("Enter Account Number: ");

            bool isCustomerAlreadyLinked = context.customerAccounts
                .Any(ca => ca.AccountId == AccountNumber && ca.CustomerId == CustomerId);

            if (isCustomerAlreadyLinked)
            {
                Console.WriteLine("This customer is already linked to this account.");
                return;
            }

            var account = context.accounts
                .FirstOrDefault(a => a.AccountNumber == AccountNumber);

            if (account == null)
            {
                var branches = context.branches.ToList().Select((b, index) => new { Index = index + 1, b.Code }).ToList();

                if (branches.Count == 0)
                {
                    Console.WriteLine("No branches are available. Please create a branch first before opening a new account.");
                    return;
                }

                Console.WriteLine("Select Branch Number:");

                foreach (var branch in branches)
                {
                    Console.WriteLine($"{branch.Index} - {branch.Code}");
                }

                int branchIndex = Helpers.UserInputHelper.IntInput("Choose: ", branches.Count);

                string branchCode = branches.FirstOrDefault(b => b.Index == branchIndex).Code;

                Console.WriteLine("Select Account Type:");
                Console.WriteLine("1 - Saving");
                Console.WriteLine("2 - Current");
                Console.WriteLine("3 - Business");

                int AccountTypeNumber = Helpers.UserInputHelper.IntInput("Choice: ", 3);

                account = new Account()
                {
                    AccountNumber = AccountNumber,
                    BranchId = branchCode,
                    AccountType = (AccountType)AccountTypeNumber,
                    CurrentBalance = 0
                };

                context.accounts.Add(account);
                context.SaveChanges();

                Console.WriteLine("New account created successfully.");
            }
            else
            {
                Console.WriteLine("Account already exists. The customer will be linked to the existing account.");
            }

            Console.WriteLine("Select Ownership Role:");
            Console.WriteLine("1 - Primary");
            Console.WriteLine("2 - CoHolder");

            int OwnerShipRoleNumber = Helpers.UserInputHelper.IntInput("Choice: ", 2);

            var customerAccount = new CustomerAccounts()
            {
                AccountId = AccountNumber,
                CustomerId = CustomerId,
                OwnerShipType = (OWnerShipRole)OwnerShipRoleNumber,
                AccountStatus = AccountStatus.Active
            };

            context.customerAccounts.Add(customerAccount);
            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Customer {CustomerId} linked to Account {AccountNumber} successfully as {(OWnerShipRole)OwnerShipRoleNumber} Owner.");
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


            var customers = context.customers.Include(c => c.CustomerAccounts).ThenInclude(ca => ca.Account).ThenInclude(a => a.Branch).ToList();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers are registered.");
                return;
            }

            foreach (var c in customers)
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

