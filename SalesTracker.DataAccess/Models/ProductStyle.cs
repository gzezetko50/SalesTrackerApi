using System;

namespace SalesTracker.DataAccess.Models
{
    public class ProductStyle
    {
        public int StyleId { get; set; }
        public string StyleName { get; set; }
        public int StatusId { get; set; } = 1;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
