namespace SalesTracker.DataAccess.Queries
{
    public static class SalespersonQueries
    {
        public const string SelectBase = @"
SELECT s.SalespersonId, s.FirstName, s.LastName, 
       s.StartDate, s.TerminationDate, s.ManagerId, mgr.FirstName as ManagerFirstName, mgr.LastName as ManagerLastName, s.StatusId, s.CreatedDate, s.ModifiedDate,
       sa.AddressId, sa.SalespersonId, sa.IsPrimary, sa.StreetAddress1, sa.StreetAddress2, 
       sa.City, sa.[State], sa.Zip, sa.Country, sa.StatusId, sa.CreatedDate, sa.ModifiedDate,
       sp.PhoneId, sp.SalespersonId, sp.IsPrimary, sp.PhoneNumber, sp.Extension, sp.StatusId, sp.CreatedDate, sp.ModifiedDate
FROM Salespersons s
LEFT JOIN SalespersonAddresses sa ON sa.SalespersonId = s.SalespersonId AND sa.StatusId = 1
LEFT JOIN SalespersonPhones sp ON sp.SalespersonId = s.SalespersonId AND sp.StatusId = 1
LEFT JOIN Salespersons mgr on mgr.SalespersonId = s.ManagerId AND mgr.StatusId = 1";

        public const string SelectById = SelectBase + @"
WHERE s.SalespersonId = @SalespersonId";

        public const string SelectAll = SelectBase + @"
WHERE s.StatusId = 1
ORDER BY s.LastName, s.FirstName";

        public const string SelectByManager = SelectBase + @"
WHERE s.ManagerId = @ManagerId AND s.StatusId = 1
ORDER BY s.LastName, s.FirstName";

        public const string SelectActiveOnly = SelectBase + @"
WHERE s.TerminationDate IS NULL AND s.StatusId = 1
ORDER BY s.LastName, s.FirstName";

        public const string SearchSalespersons = @"
DECLARE @searchTermLike NVARCHAR(102) = CASE WHEN @searchTerm IS NOT NULL THEN '%' + @searchTerm + '%' ELSE NULL END;
" + SelectBase + @"
WHERE s.StatusId = 1
  AND (@searchTermLike IS NULL OR CONCAT(s.FirstName, ' ', s.LastName) LIKE @searchTermLike)
ORDER BY s.LastName, s.FirstName";

        public const string CheckExists = @"
SELECT CASE WHEN EXISTS (
    SELECT 1 FROM Salespersons 
    WHERE FirstName = @FirstName 
      AND LastName = @LastName 
      AND StatusId = 1
) THEN 1 ELSE 0 END";

        public const string Insert = @"
INSERT INTO Salespersons (FirstName, LastName, StartDate, TerminationDate, ManagerId, StatusId, CreatedDate, ModifiedDate)
VALUES (@FirstName, @LastName, @StartDate, @TerminationDate, @ManagerId, @StatusId, @CreatedDate, @ModifiedDate);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
UPDATE Salespersons
SET FirstName = ISNULL(@FirstName, FirstName),
    LastName = ISNULL(@LastName, LastName),
    StartDate = ISNULL(@StartDate, StartDate),
    TerminationDate = @TerminationDate,
    ManagerId = @ManagerId,
    StatusId = ISNULL(@StatusId, StatusId),
    ModifiedDate = GETUTCDATE()
WHERE SalespersonId = @SalespersonId";

        public const string Delete = @"
UPDATE Salespersons
SET StatusId = 2, ModifiedDate = @ModifiedDate
WHERE SalespersonId = @SalespersonId";

        public const string Terminate = @"
UPDATE Salespersons
SET TerminationDate = @TerminationDate,
    ModifiedDate = GETUTCDATE()
WHERE SalespersonId = @SalespersonId";
    }
}
