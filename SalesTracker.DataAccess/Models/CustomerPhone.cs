using System;

namespace SalesTracker.DataAccess.Models
{
    public class CustomerPhone
    {
        public int PhoneId { get; set; }
        public int CustomerId { get; set; }
        public string PhoneNumber { get; set; }
        public string Extension { get; set; }
        public bool IsPrimary { get; set; }
        public int StatusId { get; set; } = 1;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
