namespace SalesTracker.DataAccess.Queries
{
    public static class SalespersonAddressQueries
    {
        public const string SelectById = @"
            SELECT AddressId, SalespersonId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                   IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM SalespersonAddresses
            WHERE AddressId = @AddressId";

        public const string SelectBySalesperson = @"
            SELECT AddressId, SalespersonId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                   IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM SalespersonAddresses
            WHERE SalespersonId = @SalespersonId AND StatusId = 1
            ORDER BY IsPrimary DESC, AddressId";

        public const string SelectPrimaryAddress = @"
            SELECT AddressId, SalespersonId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                   IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM SalespersonAddresses
            WHERE SalespersonId = @SalespersonId AND IsPrimary = 1 AND StatusId = 1";

        public const string Insert = @"
            INSERT INTO SalespersonAddresses (SalespersonId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                                              IsPrimary, StatusId, CreatedDate, ModifiedDate)
            VALUES (@SalespersonId, @StreetAddress1, @StreetAddress2, @City, @State, @Zip, @Country,
                    @IsPrimary, @StatusId, @CreatedDate, @ModifiedDate);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE SalespersonAddresses
            SET StreetAddress1 = @StreetAddress1,
                StreetAddress2 = @StreetAddress2,
                City = @City,
                State = @State,
                Zip = @Zip,
                Country = @Country,
                IsPrimary = @IsPrimary,
                StatusId = @StatusId,
                ModifiedDate = @ModifiedDate
            WHERE AddressId = @AddressId";

        public const string Delete = @"
            UPDATE SalespersonAddresses
            SET StatusId = 2, ModifiedDate = @ModifiedDate
            WHERE AddressId = @AddressId";

        public const string ClearPrimaryFlag = @"
            UPDATE SalespersonAddresses
            SET IsPrimary = 0, ModifiedDate = @ModifiedDate
            WHERE SalespersonId = @SalespersonId AND StatusId = 1";

        public const string SetAsPrimary = @"
            UPDATE SalespersonAddresses
            SET IsPrimary = 1, ModifiedDate = @ModifiedDate
            WHERE AddressId = @AddressId";
    }
}
