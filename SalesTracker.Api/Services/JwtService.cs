using Microsoft.IdentityModel.Tokens;
using SalesTracker.Api.Models;
using SalesTracker.DataAccess.Interfaces;
using SalesTracker.DataAccess.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SalesTracker.Api.Services
{
    public interface IJwtService
    {
        Task<LoginResponse> Authenticate(string username, string password);
        Task<LoginResponse> RefreshToken(string refreshToken);
        Task RevokeToken(string refreshToken);
    }

    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserDataAccess _userDataAccess;
        private readonly IRefreshTokenDataAccess _refreshTokenDataAccess;
        private readonly ISalespersonDataAccess _salespersonDataAccess;

        public JwtService(
            IConfiguration configuration,
            IUserDataAccess userDataAccess,
            IRefreshTokenDataAccess refreshTokenDataAccess,
            ISalespersonDataAccess salespersonDataAccess)
        {
            _configuration = configuration;
            _userDataAccess = userDataAccess;
            _refreshTokenDataAccess = refreshTokenDataAccess;
            _salespersonDataAccess = salespersonDataAccess;
        }

        public async Task<LoginResponse> Authenticate(string username, string password)
        {
            var user = await _userDataAccess.GetByUsername(username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid username or password");
            }

            await _userDataAccess.UpdateLastLogin(user.UserId);

            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddMinutes(GetAccessTokenExpirationMinutes());

            await _refreshTokenDataAccess.Insert(new RefreshToken
            {
                UserId = user.UserId,
                Token = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(GetRefreshTokenExpirationDays())
            });

            var salespersonName = string.Empty;
            if (user.SalespersonId.HasValue)
            {
                var salesperson = await _salespersonDataAccess.GetById(user.SalespersonId.Value);
                if (salesperson != null)
                {
                    salespersonName = $"{salesperson.FirstName} {salesperson.LastName}";
                }
            }

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                User = new UserInfo
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email ?? string.Empty,
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    SalespersonId = user.SalespersonId,
                    SalespersonName = salespersonName
                }
            };
        }

        public async Task<LoginResponse> RefreshToken(string refreshToken)
        {
            var storedToken = await _refreshTokenDataAccess.GetByToken(refreshToken);

            if (storedToken == null || !storedToken.IsActive)
            {
                throw new UnauthorizedAccessException("Invalid or expired refresh token");
            }

            var user = await _userDataAccess.GetById(storedToken.UserId);

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException("User not found or inactive");
            }

            var newAccessToken = GenerateAccessToken(user);
            var newRefreshToken = GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddMinutes(GetAccessTokenExpirationMinutes());

            await _refreshTokenDataAccess.Revoke(storedToken.RefreshTokenId, newRefreshToken);
            await _refreshTokenDataAccess.Insert(new RefreshToken
            {
                UserId = user.UserId,
                Token = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(GetRefreshTokenExpirationDays())
            });

            var salespersonName = string.Empty;
            if (user.SalespersonId.HasValue)
            {
                var salesperson = await _salespersonDataAccess.GetById(user.SalespersonId.Value);
                if (salesperson != null)
                {
                    salespersonName = $"{salesperson.FirstName} {salesperson.LastName}";
                }
            }

            return new LoginResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = expiresAt,
                User = new UserInfo
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email ?? string.Empty,
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    SalespersonId = user.SalespersonId,
                    SalespersonName = salespersonName
                }
            };
        }

        public async Task RevokeToken(string refreshToken)
        {
            var storedToken = await _refreshTokenDataAccess.GetByToken(refreshToken);

            if (storedToken != null)
            {
                await _refreshTokenDataAccess.Revoke(storedToken.RefreshTokenId);
            }
        }

        private string GenerateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(GetAccessTokenExpirationMinutes()),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        private int GetAccessTokenExpirationMinutes()
        {
            return int.TryParse(_configuration["Jwt:AccessTokenExpirationMinutes"], out var minutes) ? minutes : 30;
        }

        private int GetRefreshTokenExpirationDays()
        {
            return int.TryParse(_configuration["Jwt:RefreshTokenExpirationDays"], out var days) ? days : 7;
        }
    }
}
