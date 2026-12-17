using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.DTOs;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    /// <summary>Fund Transaction Entry (old UI/FundTransactionEntry.aspx).</summary>
    [ApiController]
    [Route("api/fund-transaction-entry")]
    public class FundTransEntryController : ControllerBase
    {
        private readonly FundTransEntryService _service;
        private readonly ILogger<FundTransEntryController> _logger;

        public FundTransEntryController(FundTransEntryService service, ILogger<FundTransEntryController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private string? CurrentUserId => User.FindFirst("userId")?.Value;

        // GET api/fund-transaction-entry/fund-dropdown
        [Authorize]
        [HttpGet("fund-dropdown")]
        public async Task<IActionResult> GetFundDropdown()
        {
            try { return Ok(await _service.GetFundDropdownAsync()); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/fund-transaction-entry/company-dropdown
        [Authorize]
        [HttpGet("company-dropdown")]
        public async Task<IActionResult> GetCompanyDropdown()
        {
            try { return Ok(await _service.GetCompanyDropdownAsync()); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/fund-transaction-entry?date=2026-12-17&fCd=3
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetByDate(DateTime date, int? fCd)
        {
            try { return Ok(await _service.GetByDateAsync(date, fCd)); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // POST api/fund-transaction-entry
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] FundTransEntryInsertDto dto)
        {
            var userId = CurrentUserId;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            try
            {
                var message = await _service.InsertAsync(dto, userId);
                _logger.LogInformation("FUND_TRANS_HB {Type} saved: fund {F_CD}, comp {COMP_CD}, {Date} by {User}",
                    dto.TRAN_TP, dto.F_CD, dto.COMP_CD, dto.VCH_DT.ToString("dd-MMM-yyyy"), userId);
                return Ok(new { message });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
    }
}
