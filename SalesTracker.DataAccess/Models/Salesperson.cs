using System;
using System.Collections.Generic;

namespace SalesTracker.DataAccess.Models
{
    public class Salesperson
    {
        public int SalespersonId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public int? ManagerId { get; set; }
        public string ManagerFirstName { get; set; }
        public string ManagerLastName { get; set; }
        public int StatusId { get; set; } = 1;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        public List<SalespersonAddress> Addresses { get; set; } = new();
        public List<SalespersonPhone> Phones { get; set; } = new();
    }
}
