using System.Text.Json.Serialization;

namespace SalesTracker.Api.Models.ApiModels
{
    public class CustomerDto
    {
        [JsonPropertyName("customerId")]
        public int CustomerId { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }

        [JsonPropertyName("statusId")]
        public int StatusId { get; set; }

        [JsonPropertyName("addresses")]
        public List<CustomerAddressDto> Addresses { get; set; } = new();

        [JsonPropertyName("phones")]
        public List<CustomerPhoneDto> Phones { get; set; } = new();
    }

    public class CustomerAddressDto
    {
        [JsonPropertyName("addressId")]
        public int AddressId { get; set; }

        [JsonPropertyName("streetAddress1")]
        public string StreetAddress1 { get; set; }

        [JsonPropertyName("streetAddress2")]
        public string StreetAddress2 { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("zip")]
        public string Zip { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("isPrimary")]
        public bool IsPrimary { get; set; }
    }

    public class CustomerPhoneDto
    {
        [JsonPropertyName("phoneId")]
        public int PhoneId { get; set; }

        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("extension")]
        public string Extension { get; set; }

        [JsonPropertyName("isPrimary")]
        public bool IsPrimary { get; set; }
    }
}
