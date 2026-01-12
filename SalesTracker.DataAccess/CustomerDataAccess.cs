using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class CustomerDataAccess : DataAccessBase, ICustomerDataAccess
    {
        public CustomerDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<Customer> GetById(int customerId)
        {
            var customerDict = new Dictionary<int, Customer>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Customer, CustomerAddress, CustomerPhone, Customer>(
                CustomerQueries.SelectById,
                (customer, address, phone) =>
                {
                    if (!customerDict.TryGetValue(customer.CustomerId, out var entry))
                    {
                        entry = customer;
                        customerDict.Add(entry.CustomerId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                new { CustomerId = customerId },
                splitOn: "AddressId,PhoneId");

            return customerDict.Values.FirstOrDefault();
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            var customerDict = new Dictionary<int, Customer>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Customer, CustomerAddress, CustomerPhone, Customer>(
                CustomerQueries.SelectAll,
                (customer, address, phone) =>
                {
                    if (!customerDict.TryGetValue(customer.CustomerId, out var entry))
                    {
                        entry = customer;
                        customerDict.Add(entry.CustomerId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                splitOn: "AddressId,PhoneId");

            return customerDict.Values.ToList();
        }

        public async Task<IEnumerable<Customer>> Search(string searchTerm)
        {
            var customerDict = new Dictionary<int, Customer>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Customer, CustomerAddress, CustomerPhone, Customer>(
                CustomerQueries.SearchCustomers,
                (customer, address, phone) =>
                {
                    if (!customerDict.TryGetValue(customer.CustomerId, out var entry))
                    {
                        entry = customer;
                        customerDict.Add(entry.CustomerId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                new { searchTerm },
                splitOn: "AddressId,PhoneId");

            return customerDict.Values.ToList();
        }

        public async Task<int> Insert(Customer customer)
        {
            customer.CreatedDate = DateTime.UtcNow;
            customer.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(CustomerQueries.Insert, customer);
            customer.CustomerId = id;
            return id;
        }

        public async Task<bool> Update(Customer customer)
        {
            customer.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(CustomerQueries.Update, customer);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int customerId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                CustomerQueries.Delete,
                new { CustomerId = customerId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }
    }
}
