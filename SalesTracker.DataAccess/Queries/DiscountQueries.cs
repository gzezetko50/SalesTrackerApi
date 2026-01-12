namespace SalesTracker.DataAccess.Queries
{
    public static class DiscountQueries
    {
        public const string SelectBase = @"
SELECT d.DiscountId, d.ProductId, d.BeginDate, d.EndDate, 
       d.DiscountPercentage, d.StatusId, d.CreatedDate, d.ModifiedDate
FROM Discounts d";

        public const string SelectById = SelectBase + @"
WHERE d.DiscountId = @DiscountId";

        public const string SelectAll = SelectBase + @"
WHERE d.StatusId = 1
ORDER BY d.BeginDate DESC";

        public const string SelectByProduct = SelectBase + @"
WHERE d.ProductId = @ProductId AND d.StatusId = 1
ORDER BY d.BeginDate DESC";

        public const string SelectActiveDiscounts = SelectBase + @"
WHERE @AsOfDate >= d.BeginDate AND @AsOfDate <= d.EndDate AND d.StatusId = 1
ORDER BY d.DiscountPercentage DESC";

        public const string SelectActiveDiscountForProduct = @"
SELECT TOP 1 d.DiscountId, d.ProductId, d.BeginDate, d.EndDate, 
       d.DiscountPercentage, d.StatusId, d.CreatedDate, d.ModifiedDate
FROM Discounts d
WHERE d.ProductId = @ProductId
  AND @AsOfDate >= d.BeginDate 
  AND @AsOfDate <= d.EndDate
  AND d.StatusId = 1
ORDER BY d.DiscountPercentage DESC";

        public const string Insert = @"
INSERT INTO Discounts (ProductId, BeginDate, EndDate, 
                       DiscountPercentage, StatusId, CreatedDate, ModifiedDate)
VALUES (@ProductId, @BeginDate, @EndDate, 
        @DiscountPercentage, @StatusId, @CreatedDate, @ModifiedDate);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
UPDATE Discounts
SET ProductId = ISNULL(@ProductId, ProductId),
    BeginDate = ISNULL(@BeginDate, BeginDate),
    EndDate = ISNULL(@EndDate, EndDate),
    DiscountPercentage = ISNULL(@DiscountPercentage, DiscountPercentage),
    StatusId = ISNULL(@StatusId, StatusId),
    ModifiedDate = GETUTCDATE()
WHERE DiscountId = @DiscountId";

        public const string Delete = @"
UPDATE Discounts
SET StatusId = 2, ModifiedDate = @ModifiedDate
WHERE DiscountId = @DiscountId";
    }
}
