using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.DTOs;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    /// <summary>Book Closer Entry (old UI/BookCloserEntry.aspx).</summary>
    [ApiController]
    [Route("api/book-closer")]
    public class BookCloserController : ControllerBase
    {
        private readonly BookCloserService _service;
        private readonly ILogger<BookCloserController> _logger;

        public BookCloserController(BookCloserService service, ILogger<BookCloserController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private string? CurrentUserId => User.FindFirst("userId")?.Value;

        // GET api/book-closer/company-dropdown
        [Authorize]
        [HttpGet("company-dropdown")]
        public async Task<IActionResult> GetCompanyDropdown()
        {
            try { return Ok(await _service.GetCompanyDropdownAsync()); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/book-closer/search?compCd=12&fy=2025  -> row or null
        [Authorize]
        [HttpGet("search")]
        public async Task<IActionResult> Search(long compCd, string fy)
        {
            try { return Ok(await _service.SearchAsync(compCd, fy ?? "")); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/book-closer?compCd=12
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetByCompany(long compCd)
        {
            try { return Ok(await _service.GetByCompanyAsync(compCd)); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // POST api/book-closer
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] BookClDto dto)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var row = await _service.InsertAsync(dto);
                _logger.LogInformation("BOOK_CL added: comp {COMP_CD} fy {FY} by {User}", dto.COMP_CD, dto.FY, CurrentUserId);
                return Ok(row);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // PUT api/book-closer
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] BookClDto dto)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var row = await _service.UpdateAsync(dto);
                _logger.LogInformation("BOOK_CL updated: comp {COMP_CD} fy {FY} by {User}", dto.COMP_CD, dto.FY, CurrentUserId);
                return Ok(row);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
    }
}
