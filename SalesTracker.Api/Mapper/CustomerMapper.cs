using SalesTracker.Api.Models.ApiModels;
using SalesTracker.DataAccess.Models;

namespace SalesTracker.Api.Mapper
{
    public static class CustomerMapper
    {
        public static CustomerDto ToCustomerDto(this Customer customer)
        {
            if (customer == null)
                return null;

            return new CustomerDto
            {
                CustomerId = customer.CustomerId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                StartDate = customer.StartDate,
                StatusId = customer.StatusId,
                Addresses = customer.Addresses?.Select(a => a.ToCustomerAddressDto()).ToList() ?? new(),
                Phones = customer.Phones?.Select(p => p.ToCustomerPhoneDto()).ToList() ?? new()
            };
        }

        public static Customer ToCustomer(this CustomerDto dto)
        {
            if (dto == null)
                return null;

            return new Customer
            {
                CustomerId = dto.CustomerId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                StartDate = dto.StartDate,
                StatusId = dto.StatusId
            };
        }

        public static CustomerAddressDto ToCustomerAddressDto(this CustomerAddress address)
        {
            if (address == null)
                return null;

            return new CustomerAddressDto
            {
                AddressId = address.AddressId,
                StreetAddress1 = address.StreetAddress1,
                StreetAddress2 = address.StreetAddress2,
                City = address.City,
                State = address.State,
                Zip = address.Zip,
                Country = address.Country,
                IsPrimary = address.IsPrimary
            };
        }

        public static CustomerAddress ToCustomerAddress(this CustomerAddressDto dto, int customerId)
        {
            if (dto == null)
                return null;

            return new CustomerAddress
            {
                AddressId = dto.AddressId,
                CustomerId = customerId,
                StreetAddress1 = dto.StreetAddress1,
                StreetAddress2 = dto.StreetAddress2,
                City = dto.City,
                State = dto.State,
                Zip = dto.Zip,
                Country = dto.Country,
                IsPrimary = dto.IsPrimary
            };
        }

        public static CustomerPhoneDto ToCustomerPhoneDto(this CustomerPhone phone)
        {
            if (phone == null)
                return null;

            return new CustomerPhoneDto
            {
                PhoneId = phone.PhoneId,
                PhoneNumber = phone.PhoneNumber,
                Extension = phone.Extension,
                IsPrimary = phone.IsPrimary
            };
        }

        public static CustomerPhone ToCustomerPhone(this CustomerPhoneDto dto, int customerId)
        {
            if (dto == null)
                return null;

            return new CustomerPhone
            {
                PhoneId = dto.PhoneId,
                CustomerId = customerId,
                PhoneNumber = dto.PhoneNumber,
                Extension = dto.Extension,
                IsPrimary = dto.IsPrimary
            };
        }
    }
}
