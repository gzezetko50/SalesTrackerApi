using SalesTracker.DataAccess.Models;

namespace SalesTracker.Api.Extensions
{
    public static class SalespersonExtensions
    {
        public static bool IsSalespersonActive(this Salesperson salesperson)
        {
            return salesperson?.TerminationDate == null || salesperson?.TerminationDate >= DateTime.Now;
        }
    }
}
