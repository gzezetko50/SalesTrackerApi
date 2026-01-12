namespace SalesTracker.Api.Models
{
    public class SaleListItem
    {
        public int SaleId { get; set; }
        public DateTime SalesDate { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal SalePrice { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string SalespersonName { get; set; } = string.Empty;
        public int SalespersonId { get; set; }
        public bool IsSalespersonActive { get; set; }
        public decimal CommissionPercentage { get; set; }
        public decimal CommissionAmount { get; set; }
    }

    public class CreateSaleRequest
    {
        public int ProductId { get; set; }
        public int SalespersonId { get; set; }
        public int CustomerId { get; set; }
        public DateTime SalesDate { get; set; }
    }

    public class QuarterlyCommissionReport
    {
        public int Year { get; set; }
        public List<SalespersonQuarterlyCommission> Salespersons { get; set; } = new();
    }

    public class SalespersonQuarterlyCommission
    {
        public int SalespersonId { get; set; }
        public string SalespersonName { get; set; } = string.Empty;
        public decimal TotalSales { get; set; }
        public decimal TotalCommission { get; set; }
        public bool IsSalespersonActive { get; set; }
    }
}
