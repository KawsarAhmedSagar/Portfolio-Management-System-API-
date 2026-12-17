using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.DTOs;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    /// <summary>Fund Entry (old UI/FundEntry.aspx + UI/AddFund.aspx).</summary>
    [ApiController]
    [Route("api/fund-entry")]
    public class FundEntryController : ControllerBase
    {
        private readonly FundEntryService _service;
        private readonly ILogger<FundEntryController> _logger;

        public FundEntryController(FundEntryService service, ILogger<FundEntryController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private string? CurrentUserId => User.FindFirst("userId")?.Value;

        // GET api/fund-entry
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try { return Ok(await _service.GetAllAsync()); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/fund-entry/options
        [Authorize]
        [HttpGet("options")]
        public async Task<IActionResult> GetOptions()
        {
            try { return Ok(await _service.GetOptionsAsync()); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/fund-entry/5
        [Authorize]
        [HttpGet("{fCd:int}")]
        public async Task<IActionResult> GetById(int fCd)
        {
            try
            {
                var fund = await _service.GetByIdAsync(fCd);
                if (fund == null) return NotFound(new { error = $"Fund {fCd} not found." });
                return Ok(fund);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // POST api/fund-entry
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] FundEntryDto dto)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var fund = await _service.InsertAsync(dto);
                _logger.LogInformation("Fund {F_CD} added by {User}", dto.F_CD, CurrentUserId);
                return Ok(fund);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // PUT api/fund-entry/5
        [Authorize]
        [HttpPut("{fCd:int}")]
        public async Task<IActionResult> Update(int fCd, [FromBody] FundEntryDto dto)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var fund = await _service.UpdateAsync(fCd, dto);
                _logger.LogInformation("Fund {F_CD} updated by {User}", fCd, CurrentUserId);
                return Ok(fund);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
    }
}
