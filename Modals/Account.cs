using National_Bank_Management_System.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Modals
{
    internal class Account
    {
        public int AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime OpeningDate { get; set; }


        public string BranchId { get; set; }

        public Branch Branch { get; set; } = null!;


        public ICollection<CustomerAccounts> CustomerAccounts { get; set; } = [];

        public ICollection<Transaction> Transactions{ get; set; } = [];


    }
}
