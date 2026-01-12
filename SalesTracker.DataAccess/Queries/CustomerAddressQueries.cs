namespace SalesTracker.DataAccess.Queries
{
    public static class CustomerAddressQueries
    {
        public const string SelectById = @"
            SELECT AddressId, CustomerId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                   IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM CustomerAddresses
            WHERE AddressId = @AddressId";

        public const string SelectByCustomer = @"
            SELECT AddressId, CustomerId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                   IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM CustomerAddresses
            WHERE CustomerId = @CustomerId AND StatusId = 1
            ORDER BY IsPrimary DESC, AddressId";

        public const string SelectPrimaryAddress = @"
            SELECT AddressId, CustomerId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                   IsPrimary, StatusId, CreatedDate, ModifiedDate
            FROM CustomerAddresses
            WHERE CustomerId = @CustomerId AND IsPrimary = 1 AND StatusId = 1";

        public const string Insert = @"
            INSERT INTO CustomerAddresses (CustomerId, StreetAddress1, StreetAddress2, City, State, Zip, Country,
                                           IsPrimary, StatusId, CreatedDate, ModifiedDate)
            VALUES (@CustomerId, @StreetAddress1, @StreetAddress2, @City, @State, @Zip, @Country,
                    @IsPrimary, @StatusId, @CreatedDate, @ModifiedDate);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
            UPDATE CustomerAddresses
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
            UPDATE CustomerAddresses
            SET StatusId = 2, ModifiedDate = @ModifiedDate
            WHERE AddressId = @AddressId";

        public const string ClearPrimaryFlag = @"
            UPDATE CustomerAddresses
            SET IsPrimary = 0, ModifiedDate = @ModifiedDate
            WHERE CustomerId = @CustomerId AND StatusId = 1";

        public const string SetAsPrimary = @"
            UPDATE CustomerAddresses
            SET IsPrimary = 1, ModifiedDate = @ModifiedDate
            WHERE AddressId = @AddressId";
    }
}
