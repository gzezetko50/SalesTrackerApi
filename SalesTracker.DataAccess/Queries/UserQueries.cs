namespace SalesTracker.DataAccess.Queries
{
    public static class UserQueries
    {
        public const string SelectBase = @"
SELECT u.UserId, u.Username, u.PasswordHash, u.Email, u.FirstName, u.LastName, 
       u.SalespersonId, u.IsActive, u.CreatedDate, u.ModifiedDate, u.LastLoginDate
FROM Users u";

        public const string GetById = SelectBase + @"
WHERE u.UserId = @UserId";

        public const string GetByUsername = SelectBase + @"
WHERE u.Username = @Username AND u.IsActive = 1";

        public const string GetBySalespersonId = SelectBase + @"
WHERE u.SalespersonId = @SalespersonId AND u.IsActive = 1";

        public const string GetAll = SelectBase + @"
WHERE u.IsActive = 1";

        public const string Insert = @"
INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, SalespersonId, IsActive, CreatedDate, ModifiedDate)
VALUES (@Username, @PasswordHash, @Email, @FirstName, @LastName, @SalespersonId, @IsActive, GETUTCDATE(), GETUTCDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Update = @"
UPDATE Users
SET Username = ISNULL(@Username, Username),
    Email = @Email,
    FirstName = @FirstName,
    LastName = @LastName,
    SalespersonId = @SalespersonId,
    IsActive = ISNULL(@IsActive, IsActive),
    ModifiedDate = GETUTCDATE()
WHERE UserId = @UserId";

        public const string UpdatePassword = @"
UPDATE Users
SET PasswordHash = @PasswordHash,
    ModifiedDate = GETUTCDATE()
WHERE UserId = @UserId";

        public const string UpdateLastLogin = @"
UPDATE Users
SET LastLoginDate = GETUTCDATE(),
    ModifiedDate = GETUTCDATE()
WHERE UserId = @UserId";

        public const string Delete = @"
UPDATE Users
SET IsActive = 0,
    ModifiedDate = GETUTCDATE()
WHERE UserId = @UserId";
    }
}
