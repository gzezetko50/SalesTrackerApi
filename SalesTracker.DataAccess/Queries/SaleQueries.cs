namespace SalesTracker.DataAccess.Queries
{
    public static class SaleQueries
    {
        public const string SelectBase = @"
SELECT s.SalesId, s.ProductId, s.SalespersonId, s.CustomerId, s.SalesDate, 
       s.Quantity, s.UnitPrice, s.TotalPrice, s.CommissionAmount, s.StatusId, s.CreatedDate, s.ModifiedDate
FROM Sales s";

        public const string SelectById = SelectBase + @"
WHERE s.SalesId = @SalesId";

        public const string SelectAll = SelectBase + @"
WHERE s.StatusId = 1
ORDER BY s.SalesDate DESC";

        public const string SelectByProduct = SelectBase + @"
WHERE s.ProductId = @ProductId AND s.StatusId = 1
ORDER BY s.SalesDate DESC";

        public const string SelectBySalesperson = SelectBase + @"
WHERE s.SalespersonId = @SalespersonId AND s.StatusId = 1
ORDER BY s.SalesDate DESC";

        public const string SelectByCustomer = SelectBase + @"
WHERE s.CustomerId = @CustomerId AND s.StatusId = 1
ORDER BY s.SalesDate DESC";

        public const string SelectByDateRange = SelectBase + @"
WHERE s.SalesDate >= @StartDate AND s.SalesDate <= @EndDate AND s.StatusId = 1
ORDER BY s.SalesDate DESC";

        public const string Insert = @"
INSERT INTO Sales (ProductId, SalespersonId, CustomerId, SalesDate, 
                   Quantity, UnitPrice, TotalPrice, CommissionAmount, StatusId, CreatedDate, ModifiedDate)
VALUES (@ProductId, @SalespersonId, @CustomerId, @SalesDate, 
        @Quantity, @UnitPrice, @TotalPrice, @CommissionAmount, @StatusId, @CreatedDate, @ModifiedDate);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
UPDATE Sales
SET ProductId = ISNULL(@ProductId, ProductId),
    SalespersonId = ISNULL(@SalespersonId, SalespersonId),
    CustomerId = ISNULL(@CustomerId, CustomerId),
    SalesDate = ISNULL(@SalesDate, SalesDate),
    Quantity = ISNULL(@Quantity, Quantity),
    UnitPrice = ISNULL(@UnitPrice, UnitPrice),
    TotalPrice = ISNULL(@TotalPrice, TotalPrice),
    CommissionAmount = ISNULL(@CommissionAmount, CommissionAmount),
    StatusId = ISNULL(@StatusId, StatusId),
    ModifiedDate = GETUTCDATE()
WHERE SalesId = @SalesId";

        public const string Delete = @"
UPDATE Sales
SET StatusId = 2, ModifiedDate = @ModifiedDate
WHERE SalesId = @SalesId";
    }
}
