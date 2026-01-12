using SalesTracker.Api.Extensions;
using SalesTracker.Api.Models.ApiModels;
using SalesTracker.DataAccess.Models;

namespace SalesTracker.Api.Mapper
{
    public static class SalespersonMapper
    {
        public static SalespersonDto ToSalespersonDto(this Salesperson salesperson)
        {
            if (salesperson == null)
                return null;

            return new SalespersonDto
            {
                SalespersonId = salesperson.SalespersonId,
                FirstName = salesperson.FirstName,
                LastName = salesperson.LastName,
                StartDate = salesperson.StartDate,
                TerminationDate = salesperson.TerminationDate,
                IsSalespersonActive = salesperson.IsSalespersonActive(),
                ManagerId = salesperson.ManagerId,
                ManagerName = $"{salesperson.ManagerFirstName} {salesperson.ManagerLastName}",
                StatusId = salesperson.StatusId,
                Addresses = salesperson.Addresses?.Select(a => a.ToSalespersonAddressDto()).ToList() ?? new(),
                Phones = salesperson.Phones?.Select(p => p.ToSalespersonPhoneDto()).ToList() ?? new()
            };
        }

        public static Salesperson ToSalesperson(this SalespersonDto dto)
        {
            if (dto == null)
                return null;

            return new Salesperson
            {
                SalespersonId = dto.SalespersonId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                StartDate = dto.StartDate,
                TerminationDate = dto.TerminationDate,
                ManagerId = dto.ManagerId,
                StatusId = dto.StatusId
            };
        }

        public static SalespersonAddressDto ToSalespersonAddressDto(this SalespersonAddress address)
        {
            if (address == null)
                return null;

            return new SalespersonAddressDto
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

        public static SalespersonAddress ToSalespersonAddress(this SalespersonAddressDto dto, int salespersonId)
        {
            if (dto == null)
                return null;

            return new SalespersonAddress
            {
                AddressId = dto.AddressId,
                SalespersonId = salespersonId,
                StreetAddress1 = dto.StreetAddress1,
                StreetAddress2 = dto.StreetAddress2,
                City = dto.City,
                State = dto.State,
                Zip = dto.Zip,
                Country = dto.Country,
                IsPrimary = dto.IsPrimary
            };
        }

        public static SalespersonPhoneDto ToSalespersonPhoneDto(this SalespersonPhone phone)
        {
            if (phone == null)
                return null;

            return new SalespersonPhoneDto
            {
                PhoneId = phone.PhoneId,
                PhoneNumber = phone.PhoneNumber,
                Extension = phone.Extension,
                IsPrimary = phone.IsPrimary
            };
        }

        public static SalespersonPhone ToSalespersonPhone(this SalespersonPhoneDto dto, int salespersonId)
        {
            if (dto == null)
                return null;

            return new SalespersonPhone
            {
                PhoneId = dto.PhoneId,
                SalespersonId = salespersonId,
                PhoneNumber = dto.PhoneNumber,
                Extension = dto.Extension,
                IsPrimary = dto.IsPrimary
            };
        }
    }
}
