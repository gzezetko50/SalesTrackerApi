using System;

namespace SalesTracker.DataAccess.Models
{
    public class SalespersonPhone
    {
        public int PhoneId { get; set; }
        public int SalespersonId { get; set; }
        public string PhoneNumber { get; set; }
        public string Extension { get; set; }
        public bool IsPrimary { get; set; }
        public int StatusId { get; set; } = 1;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
