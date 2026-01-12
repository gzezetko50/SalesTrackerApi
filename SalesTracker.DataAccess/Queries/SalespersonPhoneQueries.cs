namespace SalesTracker.DataAccess.Queries
{
    public static class SalespersonPhoneQueries
    {
        public const string SelectById = @"
            SELECT PhoneId, SalespersonId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM SalespersonPhones
            WHERE PhoneId = @PhoneId";

        public const string SelectBySalesperson = @"
            SELECT PhoneId, SalespersonId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM SalespersonPhones
            WHERE SalespersonId = @SalespersonId AND StatusId = 1
            ORDER BY IsPrimary DESC, PhoneId";

        public const string SelectPrimaryPhone = @"
            SELECT PhoneId, SalespersonId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM SalespersonPhones
            WHERE SalespersonId = @SalespersonId AND IsPrimary = 1 AND StatusId = 1";

        public const string Insert = @"
            INSERT INTO SalespersonPhones (SalespersonId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate)
            VALUES (@SalespersonId, @PhoneNumber, @Extension, @IsPrimary, @StatusId, @CreatedDate, @ModifiedDate);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE SalespersonPhones
            SET PhoneNumber = @PhoneNumber,
                Extension = @Extension,
                IsPrimary = @IsPrimary,
                StatusId = @StatusId,
                ModifiedDate = @ModifiedDate
            WHERE PhoneId = @PhoneId";

        public const string Delete = @"
            UPDATE SalespersonPhones
            SET StatusId = 2, ModifiedDate = @ModifiedDate
            WHERE PhoneId = @PhoneId";

        public const string ClearPrimaryFlag = @"
            UPDATE SalespersonPhones
            SET IsPrimary = 0, ModifiedDate = @ModifiedDate
            WHERE SalespersonId = @SalespersonId AND StatusId = 1";

        public const string SetAsPrimary = @"
            UPDATE SalespersonPhones
            SET IsPrimary = 1, ModifiedDate = @ModifiedDate
            WHERE PhoneId = @PhoneId";
    }
}
