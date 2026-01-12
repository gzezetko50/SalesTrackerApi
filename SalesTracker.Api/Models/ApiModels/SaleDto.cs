using System.Text.Json.Serialization;

namespace SalesTracker.Api.Models.ApiModels
{
    public class SaleDto
    {
        [JsonPropertyName("salesId")]
        public int SalesId { get; set; }

        [JsonPropertyName("productId")]
        public int ProductId { get; set; }

        [JsonPropertyName("salespersonId")]
        public int SalespersonId { get; set; }

        [JsonPropertyName("customerId")]
        public int CustomerId { get; set; }

        [JsonPropertyName("salesDate")]
        public DateTime SalesDate { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("unitPrice")]
        public decimal UnitPrice { get; set; }

        [JsonPropertyName("totalPrice")]
        public decimal TotalPrice { get; set; }

        [JsonPropertyName("commissionAmount")]
        public decimal CommissionAmount { get; set; }

        [JsonPropertyName("statusId")]
        public int StatusId { get; set; }
    }
}
