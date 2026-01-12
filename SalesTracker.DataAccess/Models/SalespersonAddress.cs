using System;

namespace SalesTracker.DataAccess.Models
{
    public class SalespersonAddress
    {
        public int AddressId { get; set; }
        public int SalespersonId { get; set; }
        public string StreetAddress1 { get; set; }
        public string StreetAddress2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Country { get; set; } = "USA";
        public bool IsPrimary { get; set; }
        public int StatusId { get; set; } = 1;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
