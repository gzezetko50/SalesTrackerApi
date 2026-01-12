using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesTracker.Api.Models;
using SalesTracker.Api.Services;
using SalesTracker.DataAccess.Interfaces;
using System.Security.Claims;

namespace SalesTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;
        IUserDataAccess _userDataAccess;
        public AuthController(IJwtService jwtService, IUserDataAccess userDataAccess)
        {
            _jwtService = jwtService;
            _userDataAccess = userDataAccess;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _jwtService.Authenticate(request.Username, request.Password);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var response = await _jwtService.RefreshToken(request.RefreshToken);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("revoke")]
        [Authorize]
        public async Task<IActionResult> Revoke([FromBody] RefreshTokenRequest request)
        {
            await _jwtService.RevokeToken(request.RefreshToken);
            return Ok(new { message = "Token revoked" });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var user = await _userDataAccess.GetById(userId);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            {
                return BadRequest(new { message = "Current password is incorrect" });
            }

            var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userDataAccess.UpdatePassword(userId, newPasswordHash);

            return Ok(new { message = "Password changed successfully" });
        }

        [HttpPost("reset-password")]
        [Authorize]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var currentUserId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var currentUser = await _userDataAccess.GetById(currentUserId);

            if (currentUser == null)
            {
                return Unauthorized(new { message = "User not found" });
            }

            // Only admin (user without SalespersonId) can reset other users' passwords
            if (currentUser.SalespersonId.HasValue)
            {
                return Forbid();
            }

            var targetUser = await _userDataAccess.GetById(request.UserId);
            if (targetUser == null)
            {
                return NotFound(new { message = "Target user not found" });
            }

            var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userDataAccess.UpdatePassword(request.UserId, newPasswordHash);

            return Ok(new { message = "Password reset successfully" });
        }
    }
}
