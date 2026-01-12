using System.Data;
using System.Data.Common;

namespace SalesTracker.DataAccess
{
    public abstract class DataAccessBase
    {
        private readonly Func<IDbConnection> _connectionFactory;
        private bool _disposed = false;

        protected DataAccessBase(Func<IDbConnection> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        protected async Task<DbConnection> GetConnection()
        {
            var conn = (DbConnection)_connectionFactory();
            await conn.OpenAsync();
            return conn;
        }
    }
}