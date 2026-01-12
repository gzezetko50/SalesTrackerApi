using System.Text.Json.Serialization;

namespace SalesTracker.Api.Models.ApiModels
{
    public class ProductDto
    {
        [JsonPropertyName("productId")]
        public int ProductId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("manufacturerId")]
        public int ManufacturerId { get; set; }

        [JsonPropertyName("manufacturerName")]
        public string ManufacturerName { get; set; }

        [JsonPropertyName("styleId")]
        public int? StyleId { get; set; }

        [JsonPropertyName("styleName")]
        public string StyleName { get; set; }

        [JsonPropertyName("purchasePrice")]
        public decimal PurchasePrice { get; set; }

        [JsonPropertyName("salePrice")]
        public decimal SalePrice { get; set; }

        [JsonPropertyName("qtyOnHand")]
        public int QtyOnHand { get; set; }

        [JsonPropertyName("commissionPercentage")]
        public decimal CommissionPercentage { get; set; }

        [JsonPropertyName("statusId")]
        public int StatusId { get; set; }
    }
}
