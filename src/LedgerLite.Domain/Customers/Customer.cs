using System;
using System.Collections.Generic;
using System.Text;
using LedgerLite.Domain.Accounts;

namespace LedgerLite.Domain.Customers
{
    public class Customer
    {
        private readonly List<Account> _accounts = [];
        public int CustomerId { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyList<Account> Accounts => _accounts;
        private Customer() { }
    }
}
