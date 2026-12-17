using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.DTOs;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        // No "register" endpoint here on purpose:
        // users are created and given access in the User Management System.

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            _logger.LogInformation("Login attempt: user '{UserId}'", model.UserId);

            if (string.IsNullOrWhiteSpace(model.UserId) || string.IsNullOrWhiteSpace(model.Password))
            {
                _logger.LogWarning("Login failed: user ID or password is empty");
                return BadRequest(new { error = "User ID and password are required." });
            }

            try
            {
                var result = await _authService.LoginAsync(model);
                _logger.LogInformation("Login OK: user '{UserId}'", result.UserId);

                return Ok(new
                {
                    token = result.Token,
                    userId = result.UserId,
                    userName = result.UserName,
                    passwordUpToDate = result.PasswordUpToDate
                });
            }
            catch (Oracle.ManagedDataAccess.Client.OracleException ex)
            {
                // Database problem (connection, table, column) - full details in this terminal
                _logger.LogError(ex, "Login failed for user '{UserId}': database error {Number}", model.UserId, ex.Number);
                return StatusCode(500, new { error = $"Database error ORA-{ex.Number:00000}: {ex.Message}" });
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Login failed for user '{UserId}': {Reason}", model.UserId, ex.Message);
                return Unauthorized(new { error = ex.Message });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutDto model)
        {
            try
            {
                var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "").Trim();
                var userId = User.FindFirst("userId")?.Value ?? model.UserId;

                await _authService.BlacklistTokenAsync(token);
                await _authService.UpdateLogoutTimeAsync(userId, model.ProjectId);

                return Ok(new { message = "Logout successful" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
