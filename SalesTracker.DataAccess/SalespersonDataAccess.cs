using Dapper;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using SalesTracker.DataAccess.Queries;
using System.Data;

namespace SalesTracker.DataAccess
{
    public class SalespersonDataAccess : DataAccessBase, ISalespersonDataAccess
    {
        public SalespersonDataAccess(Func<IDbConnection> connectionFactory) : base(connectionFactory)
        {
        }

        public async Task<Salesperson> GetById(int salespersonId)
        {
            var salespersonDict = new Dictionary<int, Salesperson>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Salesperson, SalespersonAddress, SalespersonPhone, Salesperson>(
                SalespersonQueries.SelectById,
                (salesperson, address, phone) =>
                {
                    if (!salespersonDict.TryGetValue(salesperson.SalespersonId, out var entry))
                    {
                        entry = salesperson;
                        salespersonDict.Add(entry.SalespersonId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                new { SalespersonId = salespersonId },
                splitOn: "AddressId,PhoneId");

            return salespersonDict.Values.FirstOrDefault();
        }

        public async Task<IEnumerable<Salesperson>> GetAll()
        {
            var salespersonDict = new Dictionary<int, Salesperson>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Salesperson, SalespersonAddress, SalespersonPhone, Salesperson>(
                SalespersonQueries.SelectAll,
                (salesperson, address, phone) =>
                {
                    if (!salespersonDict.TryGetValue(salesperson.SalespersonId, out var entry))
                    {
                        entry = salesperson;
                        salespersonDict.Add(entry.SalespersonId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                splitOn: "AddressId,PhoneId");

            return salespersonDict.Values.ToList();
        }

        public async Task<IEnumerable<Salesperson>> GetByManager(int managerId)
        {
            var salespersonDict = new Dictionary<int, Salesperson>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Salesperson, SalespersonAddress, SalespersonPhone, Salesperson>(
                SalespersonQueries.SelectByManager,
                (salesperson, address, phone) =>
                {
                    if (!salespersonDict.TryGetValue(salesperson.SalespersonId, out var entry))
                    {
                        entry = salesperson;
                        salespersonDict.Add(entry.SalespersonId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                new { ManagerId = managerId },
                splitOn: "AddressId,PhoneId");

            return salespersonDict.Values.ToList();
        }

        public async Task<IEnumerable<Salesperson>> GetActiveOnly()
        {
            var salespersonDict = new Dictionary<int, Salesperson>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Salesperson, SalespersonAddress, SalespersonPhone, Salesperson>(
                SalespersonQueries.SelectActiveOnly,
                (salesperson, address, phone) =>
                {
                    if (!salespersonDict.TryGetValue(salesperson.SalespersonId, out var entry))
                    {
                        entry = salesperson;
                        salespersonDict.Add(entry.SalespersonId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                splitOn: "AddressId,PhoneId");

            return salespersonDict.Values.ToList();
        }

        public async Task<IEnumerable<Salesperson>> Search(string searchTerm)
        {
            var salespersonDict = new Dictionary<int, Salesperson>();

            await using var conn = await GetConnection();
            await conn.QueryAsync<Salesperson, SalespersonAddress, SalespersonPhone, Salesperson>(
                SalespersonQueries.SearchSalespersons,
                (salesperson, address, phone) =>
                {
                    if (!salespersonDict.TryGetValue(salesperson.SalespersonId, out var entry))
                    {
                        entry = salesperson;
                        salespersonDict.Add(entry.SalespersonId, entry);
                    }
                    if (address != null && address.AddressId > 0 && !entry.Addresses.Any(a => a.AddressId == address.AddressId))
                        entry.Addresses.Add(address);
                    if (phone != null && phone.PhoneId > 0 && !entry.Phones.Any(p => p.PhoneId == phone.PhoneId))
                        entry.Phones.Add(phone);
                    return entry;
                },
                new { searchTerm },
                splitOn: "AddressId,PhoneId");

            return salespersonDict.Values.ToList();
        }

        public async Task<bool> Exists(string firstName, string lastName)
        {
            await using var conn = await GetConnection();
            var result = await conn.ExecuteScalarAsync<int>(
                SalespersonQueries.CheckExists,
                new { FirstName = firstName, LastName = lastName });
            return result == 1;
        }

        public async Task<int> Insert(Salesperson salesperson)
        {
            if (await Exists(salesperson.FirstName, salesperson.LastName))
            {
                throw new InvalidOperationException(
                    $"A salesperson with name '{salesperson.FirstName} {salesperson.LastName}' and start date '{salesperson.StartDate:yyyy-MM-dd}' already exists.");
            }

            salesperson.CreatedDate = DateTime.UtcNow;
            salesperson.ModifiedDate = DateTime.UtcNow;

            await using var conn = await GetConnection();
            var id = await conn.QuerySingleAsync<int>(SalespersonQueries.Insert, salesperson);
            salesperson.SalespersonId = id;
            return id;
        }

        public async Task<bool> Update(Salesperson salesperson)
        {
            salesperson.ModifiedDate = DateTime.UtcNow;
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(SalespersonQueries.Update, salesperson);
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(int salespersonId)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                SalespersonQueries.Delete,
                new { SalespersonId = salespersonId, ModifiedDate = DateTime.UtcNow });
            return rowsAffected > 0;
        }

        public async Task<bool> Terminate(int salespersonId, DateTime terminationDate)
        {
            await using var conn = await GetConnection();
            var rowsAffected = await conn.ExecuteAsync(
                SalespersonQueries.Terminate,
                new { SalespersonId = salespersonId, TerminationDate = terminationDate });
            return rowsAffected > 0;
        }
    }
}
