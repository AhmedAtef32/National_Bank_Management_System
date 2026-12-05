using System;
using System.Collections.Generic;
using System.Text;

namespace National_Bank_Management_System.Modals
{
    internal class Branch
    {
        public string Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }

        public Manager BranchManager { get; set; } = null!;
        public int ManagerId{ get; set; }

        public ICollection<Account> Accounts { get; set; } = [];
    }
}
