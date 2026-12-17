using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.DTOs;
using PortfolioManagement.Helpers;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IConfiguration _config;

        public UserController(UserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }

        // The logged-in user from the JWT (so a user cannot act for someone else)
        private string? CurrentUserId => User.FindFirst("userId")?.Value;

        [HttpPost("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordDto model)
        {
            if (!string.Equals(CurrentUserId, model.UserId?.Trim(), StringComparison.OrdinalIgnoreCase))
                return Forbid();

            try
            {
                bool updated = await _userService.UpdateUserPasswordAsync(model.UserId!, model.OldPassword, model.NewPassword);
                if (!updated)
                    return BadRequest(new { error = "Password update failed." });

                return Ok(new { message = "Password updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("menus")]
        public async Task<IActionResult> GetUserMenus(string userId, int projectId)
        {
            if (!string.Equals(CurrentUserId, userId?.Trim(), StringComparison.OrdinalIgnoreCase))
                return Forbid();

            try
            {
                var menus = await _userService.GetUserMenusAsync(userId!, projectId);
                return Ok(menus);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("project")]
        public async Task<IActionResult> GetProjectById(int projectId)
        {
            try
            {
                var project = await _userService.GetProjectByIdAsync(projectId);
                if (project == null)
                    return NotFound(new { message = "Project not found" });

                return Ok(project);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // Employee photo from the shared folder (same as User Management)
        [HttpGet("image/{fileName}")]
        public IActionResult GetEmployeeImage(string fileName)
        {
            var imageFolder = _config["NetworkShare:ImagePath"];
            if (string.IsNullOrWhiteSpace(imageFolder))
                return NotFound();

            // Only a plain file name is accepted (no folders)
            fileName = Path.GetFileName(fileName);

            var credentials = new System.Net.NetworkCredential(
                _config["NetworkShare:Username"], _config["NetworkShare:Password"], _config["NetworkShare:Domain"]);

            try
            {
                using (new NetworkConnection(imageFolder, credentials))
                {
                    var filePath = Directory.GetFiles(imageFolder)
                        .FirstOrDefault(f => Path.GetFileName(f).Equals(fileName, StringComparison.OrdinalIgnoreCase))
                        ?? Directory.GetFiles(imageFolder)
                        .FirstOrDefault(f => Path.GetFileName(f).Equals("default.jpg", StringComparison.OrdinalIgnoreCase));

                    if (filePath == null)
                        return NotFound();

                    var contentType = Path.GetExtension(filePath).ToLower() switch
                    {
                        ".jpg" or ".jpeg" => "image/jpeg",
                        ".png" => "image/png",
                        ".gif" => "image/gif",
                        _ => "application/octet-stream"
                    };

                    return File(System.IO.File.ReadAllBytes(filePath), contentType);
                }
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
