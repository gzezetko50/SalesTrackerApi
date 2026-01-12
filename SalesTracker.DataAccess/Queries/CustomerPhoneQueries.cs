namespace SalesTracker.DataAccess.Queries
{
    public static class CustomerPhoneQueries
    {
        public const string SelectById = @"
            SELECT PhoneId, CustomerId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM CustomerPhones
            WHERE PhoneId = @PhoneId";

        public const string SelectByCustomer = @"
            SELECT PhoneId, CustomerId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM CustomerPhones
            WHERE CustomerId = @CustomerId AND StatusId = 1
            ORDER BY IsPrimary DESC, PhoneId";

        public const string SelectPrimaryPhone = @"
            SELECT PhoneId, CustomerId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM CustomerPhones
            WHERE CustomerId = @CustomerId AND IsPrimary = 1 AND StatusId = 1";

        public const string Insert = @"
            INSERT INTO CustomerPhones (CustomerId, PhoneNumber, Extension, IsPrimary, StatusId, CreatedDate, ModifiedDate)
            VALUES (@CustomerId, @PhoneNumber, @Extension, @IsPrimary, @StatusId, @CreatedDate, @ModifiedDate);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE CustomerPhones
            SET PhoneNumber = @PhoneNumber,
                Extension = @Extension,
                IsPrimary = @IsPrimary,
                StatusId = @StatusId,
                ModifiedDate = @ModifiedDate
            WHERE PhoneId = @PhoneId";

        public const string Delete = @"
            UPDATE CustomerPhones
            SET StatusId = 2, ModifiedDate = @ModifiedDate
            WHERE PhoneId = @PhoneId";

        public const string ClearPrimaryFlag = @"
            UPDATE CustomerPhones
            SET IsPrimary = 0, ModifiedDate = @ModifiedDate
            WHERE CustomerId = @CustomerId AND StatusId = 1";

        public const string SetAsPrimary = @"
            UPDATE CustomerPhones
            SET IsPrimary = 1, ModifiedDate = @ModifiedDate
            WHERE PhoneId = @PhoneId";
    }
}
