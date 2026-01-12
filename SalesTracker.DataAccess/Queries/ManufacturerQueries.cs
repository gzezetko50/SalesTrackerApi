namespace SalesTracker.DataAccess.Queries
{
    public static class ManufacturerQueries
    {
        public const string SelectById = @"
            SELECT ManufacturerId, ManufacturerName, StatusId, CreatedDate, ModifiedDate
            FROM Manufacturers
            WHERE ManufacturerId = @ManufacturerId";

        public const string SelectAll = @"
            SELECT ManufacturerId, ManufacturerName, StatusId, CreatedDate, ModifiedDate
            FROM Manufacturers
            WHERE StatusId = 1
            ORDER BY ManufacturerName";

        public const string CheckExists = @"
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM Manufacturers 
                WHERE ManufacturerName = @ManufacturerName AND StatusId = 1
            ) THEN 1 ELSE 0 END";

        public const string Insert = @"
            INSERT INTO Manufacturers (ManufacturerName, StatusId, CreatedDate, ModifiedDate)
            VALUES (@ManufacturerName, @StatusId, @CreatedDate, @ModifiedDate);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE Manufacturers
            SET ManufacturerName = @ManufacturerName,
                StatusId = @StatusId,
                ModifiedDate = @ModifiedDate
            WHERE ManufacturerId = @ManufacturerId";

        public const string Delete = @"
            UPDATE Manufacturers
            SET StatusId = 2, ModifiedDate = @ModifiedDate
            WHERE ManufacturerId = @ManufacturerId";
    }
}
