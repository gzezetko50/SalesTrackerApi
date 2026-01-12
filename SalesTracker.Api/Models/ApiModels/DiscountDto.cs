using System.Text.Json.Serialization;

namespace SalesTracker.Api.Models.ApiModels
{
    public class DiscountDto
    {
        [JsonPropertyName("discountId")]
        public int DiscountId { get; set; }

        [JsonPropertyName("productId")]
        public int ProductId { get; set; }

        [JsonPropertyName("beginDate")]
        public DateTime BeginDate { get; set; }

        [JsonPropertyName("endDate")]
        public DateTime EndDate { get; set; }

        [JsonPropertyName("discountPercentage")]
        public decimal DiscountPercentage { get; set; }

        [JsonPropertyName("statusId")]
        public int StatusId { get; set; }
    }
}
