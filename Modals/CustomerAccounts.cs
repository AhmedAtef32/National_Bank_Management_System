using National_Bank_Management_System.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Modals
{
    internal class CustomerAccounts
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int AccountId { get; set; }
        public Account Account { get; set; }
        public DateTime OwnerShipStartDate { get; set; }
        public OWnerShipRole OwnerShipType { get; set; }
        public AccountStatus AccountStatus { get; set; }

    }
}
