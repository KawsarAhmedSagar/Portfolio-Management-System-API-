using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    [ApiController]
    [Route("api/masters")]
    [Authorize]
    public class MasterController : ControllerBase
    {
        private readonly MasterService _masterService;
        private readonly ILogger<MasterController> _logger;

        public MasterController(MasterService masterService, ILogger<MasterController> logger)
        {
            _masterService = masterService;
            _logger = logger;
        }

        // GET api/masters/funds?activeOnly=true
        [HttpGet("funds")]
        public async Task<IActionResult> GetFunds(bool activeOnly = true)
        {
            try
            {
                return Ok(await _masterService.GetFundsAsync(activeOnly));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetFunds failed");
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET api/masters/companies?sectorCode=&search=
        [HttpGet("companies")]
        public async Task<IActionResult> GetCompanies(string? sectorCode, string? search)
        {
            try
            {
                return Ok(await _masterService.GetCompaniesAsync(sectorCode, search));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCompanies failed");
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET api/masters/sectors
        [HttpGet("sectors")]
        public async Task<IActionResult> GetSectors()
        {
            try
            {
                return Ok(await _masterService.GetSectorsAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSectors failed");
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
