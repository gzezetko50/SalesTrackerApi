using System.Text.Json.Serialization;

namespace SalesTracker.Api.Models.ApiModels
{
    public class SalespersonDto
    {
        [JsonPropertyName("salespersonId")]
        public int SalespersonId { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }

        [JsonPropertyName("terminationDate")]
        public DateTime? TerminationDate { get; set; }

        [JsonPropertyName("managerId")]
        public int? ManagerId { get; set; }

        [JsonPropertyName("managerName")]
        public string ManagerName { get; set; }

        [JsonPropertyName("statusId")]
        public int StatusId { get; set; }

        [JsonPropertyName("isSalespersonActive")]
        public bool IsSalespersonActive { get; set; }

        [JsonPropertyName("addresses")]
        public List<SalespersonAddressDto> Addresses { get; set; } = new();

        [JsonPropertyName("phones")]
        public List<SalespersonPhoneDto> Phones { get; set; } = new();
    }

    public class SalespersonAddressDto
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

    public class SalespersonPhoneDto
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
