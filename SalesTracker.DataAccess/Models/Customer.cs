using System;
using System.Collections.Generic;

namespace SalesTracker.DataAccess.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime StartDate { get; set; }
        public int StatusId { get; set; } = 1;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        public List<CustomerAddress> Addresses { get; set; } = new();
        public List<CustomerPhone> Phones { get; set; } = new();
    }
}
