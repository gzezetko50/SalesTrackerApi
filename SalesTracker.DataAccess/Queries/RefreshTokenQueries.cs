namespace SalesTracker.DataAccess.Queries
{
    public static class RefreshTokenQueries
    {
        public const string SelectBase = @"
SELECT rt.RefreshTokenId, rt.UserId, rt.Token, rt.ExpiresAt, rt.CreatedAt, rt.RevokedAt, rt.ReplacedByToken
FROM RefreshTokens rt";

        public const string GetById = SelectBase + @"
WHERE rt.RefreshTokenId = @RefreshTokenId";

        public const string GetByToken = SelectBase + @"
WHERE rt.Token = @Token";

        public const string GetByUserId = SelectBase + @"
WHERE rt.UserId = @UserId
ORDER BY rt.CreatedAt DESC";

        public const string GetActiveByUserId = SelectBase + @"
WHERE rt.UserId = @UserId AND rt.RevokedAt IS NULL AND rt.ExpiresAt > GETUTCDATE()
ORDER BY rt.CreatedAt DESC";

        public const string Insert = @"
INSERT INTO RefreshTokens (UserId, Token, ExpiresAt, CreatedAt)
VALUES (@UserId, @Token, @ExpiresAt, GETUTCDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public const string Revoke = @"
UPDATE RefreshTokens
SET RevokedAt = GETUTCDATE(),
    ReplacedByToken = @ReplacedByToken
WHERE RefreshTokenId = @RefreshTokenId";

        public const string RevokeAllByUserId = @"
UPDATE RefreshTokens
SET RevokedAt = GETUTCDATE()
WHERE UserId = @UserId AND RevokedAt IS NULL";

        public const string DeleteExpired = @"
DELETE FROM RefreshTokens
WHERE ExpiresAt < DATEADD(DAY, -7, GETUTCDATE())";
    }
}
