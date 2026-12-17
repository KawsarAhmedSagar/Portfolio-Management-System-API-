using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    /// <summary>Daily exchange file upload (old PortfolioFileUpload.aspx).</summary>
    [ApiController]
    [Route("api/file-upload")]
    public class FileUploadController : ControllerBase
    {
        private readonly FileUploadService _service;
        private readonly ILogger<FileUploadController> _logger;

        public FileUploadController(FileUploadService service, ILogger<FileUploadController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private string? CurrentUserId => User.FindFirst("userId")?.Value;

        // GET api/file-upload/status?date=2026-12-15
        [Authorize]
        [HttpGet("status")]
        public IActionResult GetStatus(DateTime date)
        {
            try { return Ok(_service.GetStatus(date)); }
            catch (Exception ex) { return BadRequest(new { error = "Cannot read the trade folder: " + ex.Message }); }
        }

        // POST api/file-upload  (multipart: date, fileType, file)
        [Authorize]
        [HttpPost]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> Upload([FromForm] DateTime date, [FromForm] string fileType, IFormFile file)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var name = await _service.SaveAsync(date, fileType, file);
                _logger.LogInformation("File {File} uploaded by {User}", name, CurrentUserId);
                return Ok(new { fileName = name, message = "File saved successfully" });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
    }
}
