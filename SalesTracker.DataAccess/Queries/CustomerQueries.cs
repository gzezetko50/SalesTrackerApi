namespace SalesTracker.DataAccess.Queries
{
    public static class CustomerQueries
    {
        public const string SelectBase = @"
SELECT c.CustomerId, c.FirstName, c.LastName, 
       c.StartDate, c.StatusId, c.CreatedDate, c.ModifiedDate,
       ca.AddressId, ca.CustomerId, ca.IsPrimary, ca.StreetAddress1, ca.StreetAddress2, 
       ca.City, ca.[State], ca.Zip, ca.Country, ca.StatusId, ca.CreatedDate, ca.ModifiedDate,
       cp.PhoneId, cp.CustomerId, cp.IsPrimary, cp.PhoneNumber, cp.Extension, cp.StatusId, cp.CreatedDate, cp.ModifiedDate
FROM Customers c
LEFT JOIN CustomerAddresses ca ON ca.CustomerId = c.CustomerId AND ca.StatusId = 1
LEFT JOIN CustomerPhones cp ON cp.CustomerId = c.CustomerId AND cp.StatusId = 1";

        public const string SelectById = SelectBase + @"
WHERE c.CustomerId = @CustomerId";

        public const string SelectAll = SelectBase + @"
WHERE c.StatusId = 1
ORDER BY c.LastName, c.FirstName";

        public const string SearchCustomers = @"
DECLARE @searchTermLike NVARCHAR(102) = CASE WHEN @searchTerm IS NOT NULL THEN '%' + @searchTerm + '%' ELSE NULL END;
" + SelectBase + @"
WHERE c.StatusId = 1
  AND (@searchTermLike IS NULL OR CONCAT(c.FirstName, ' ', c.LastName) LIKE @searchTermLike)
ORDER BY c.LastName, c.FirstName";

        public const string Insert = @"
INSERT INTO Customers (FirstName, LastName, StartDate, StatusId, CreatedDate, ModifiedDate)
VALUES (@FirstName, @LastName, @StartDate, @StatusId, @CreatedDate, @ModifiedDate);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
UPDATE Customers
SET FirstName = ISNULL(@FirstName, FirstName),
    LastName = ISNULL(@LastName, LastName),
    StartDate = ISNULL(@StartDate, StartDate),
    StatusId = ISNULL(@StatusId, StatusId),
    ModifiedDate = GETUTCDATE()
WHERE CustomerId = @CustomerId";

        public const string Delete = @"
UPDATE Customers
SET StatusId = 2, ModifiedDate = @ModifiedDate
WHERE CustomerId = @CustomerId";
    }
}
