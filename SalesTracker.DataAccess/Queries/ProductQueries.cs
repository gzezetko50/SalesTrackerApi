namespace SalesTracker.DataAccess.Queries
{
    public static class ProductQueries
    {
        public const string SelectBase = @"
SELECT p.ProductId, p.Name, p.ManufacturerId, m.ManufacturerName AS ManufacturerName, 
       p.StyleId, s.StyleName, p.PurchasePrice, p.SalePrice, 
       p.QtyOnHand, p.CommissionPercentage, p.StatusId, p.CreatedDate, p.ModifiedDate
FROM Products p
LEFT JOIN Manufacturers m ON p.ManufacturerId = m.ManufacturerId and m.StatusId = 1
LEFT JOIN ProductStyles s ON p.StyleId = s.StyleId and s.StatusId = 1 ";

        public const string SelectById = SelectBase + @"
WHERE p.ProductId = @ProductId";

        public const string SelectAll = SelectBase + @"
WHERE p.StatusId = 1
ORDER BY p.Name";

        public const string SelectByManufacturer = SelectBase + @"
WHERE p.ManufacturerId = @ManufacturerId AND p.StatusId = 1
ORDER BY p.Name";

        public const string SearchProducts = @"
DECLARE @searchTermLike NVARCHAR(102) = CASE WHEN @searchTerm IS NOT NULL THEN '%' + @searchTerm + '%' ELSE NULL END;
" + SelectBase + @"
WHERE p.StatusId = 1
  AND (@searchTermLike IS NULL OR p.Name LIKE @searchTermLike)
ORDER BY p.Name";

        public const string CheckExists = @"
SELECT CASE WHEN EXISTS (
    SELECT 1 FROM Products 
    WHERE Name = @Name AND StatusId = 1
) THEN 1 ELSE 0 END";

        public const string Insert = @"
INSERT INTO Products (Name, ManufacturerId, StyleId, PurchasePrice, SalePrice, 
                      QtyOnHand, CommissionPercentage, StatusId, CreatedDate, ModifiedDate)
VALUES (@Name, @ManufacturerId, @StyleId, @PurchasePrice, @SalePrice, 
        @QtyOnHand, @CommissionPercentage, @StatusId, @CreatedDate, @ModifiedDate);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
UPDATE Products
SET Name = ISNULL(@Name, Name),
    ManufacturerId = ISNULL(@ManufacturerId, ManufacturerId),
    StyleId = @StyleId,
    PurchasePrice = ISNULL(@PurchasePrice, PurchasePrice),
    SalePrice = ISNULL(@SalePrice, SalePrice),
    QtyOnHand = ISNULL(@QtyOnHand, QtyOnHand),
    CommissionPercentage = ISNULL(@CommissionPercentage, CommissionPercentage),
    StatusId = ISNULL(@StatusId, StatusId),
    ModifiedDate = GETUTCDATE()
WHERE ProductId = @ProductId";

        public const string Delete = @"
UPDATE Products
SET StatusId = 2, ModifiedDate = @ModifiedDate
WHERE ProductId = @ProductId";

        public const string UpdateQuantity = @"
UPDATE Products
SET QtyOnHand = QtyOnHand + @QuantityChange,
    ModifiedDate = GETUTCDATE()
WHERE ProductId = @ProductId";
    }
}
