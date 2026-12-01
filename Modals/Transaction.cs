using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Modals
{
    internal class Transaction
    {
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public decimal TransactionType { get; set; }

        public int AccountId { get; set; }

        public Account Account { get; set; } = null!;
    }
}
