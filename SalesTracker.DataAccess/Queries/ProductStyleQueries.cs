namespace SalesTracker.DataAccess.Queries
{
    public static class ProductStyleQueries
    {
        public const string SelectById = @"
            SELECT StyleId, StyleName, StatusId, CreatedDate, ModifiedDate
            FROM ProductStyles
            WHERE StyleId = @StyleId";

        public const string SelectAll = @"
            SELECT StyleId, StyleName, StatusId, CreatedDate, ModifiedDate
            FROM ProductStyles
            WHERE StatusId = 1
            ORDER BY StyleName";

        public const string CheckExists = @"
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM ProductStyles 
                WHERE StyleName = @StyleName AND StatusId = 1
            ) THEN 1 ELSE 0 END";

        public const string Insert = @"
            INSERT INTO ProductStyles (StyleName, StatusId, CreatedDate, ModifiedDate)
            VALUES (@StyleName, @StatusId, @CreatedDate, @ModifiedDate);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE ProductStyles
            SET StyleName = @StyleName,
                StatusId = @StatusId,
                ModifiedDate = @ModifiedDate
            WHERE StyleId = @StyleId";

        public const string Delete = @"
            UPDATE ProductStyles
            SET StatusId = 2, ModifiedDate = @ModifiedDate
            WHERE StyleId = @StyleId";
    }
}
