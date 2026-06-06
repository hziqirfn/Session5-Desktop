using System;
using System.Collections.Generic;

namespace Session5_Desktop.models
{
    public partial class LoyaltyCustomer
    {
        public int CustomerId { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string? Email { get; set; }

        public string MembershipStatus { get; set; } = null!;

        public int Points { get; set; }

        public decimal TotalSpending { get; set; }
    }
}
