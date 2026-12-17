using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.DTOs;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    /// <summary>Market price update (old PortfolioMPUpdate.aspx).</summary>
    [ApiController]
    [Route("api/market-price")]
    public class MarketPriceController : ControllerBase
    {
        private readonly MarketPriceService _service;
        private readonly ILogger<MarketPriceController> _logger;

        public MarketPriceController(MarketPriceService service, ILogger<MarketPriceController> logger)
        {
            _service = service;
            _logger = logger;
        }

        private string? CurrentUserId => User.FindFirst("userId")?.Value;

        // GET api/market-price/status?date=2026-12-15
        [Authorize]
        [HttpGet("status")]
        public async Task<IActionResult> GetStatus(DateTime date)
        {
            try { return Ok(await _service.GetStatusAsync(date)); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/market-price/dse?date=2026-12-15  (read the DSE XML, nothing saved)
        [Authorize]
        [HttpGet("dse")]
        public async Task<IActionResult> ReadDse(DateTime date)
        {
            try { return Ok(await _service.ReadDseAsync(date)); }
            catch (Exception ex) { return BadRequest(new { error = "File read failed: " + ex.Message }); }
        }

        // POST api/market-price/dse/save  { "mP_DATE": "2026-12-15" }
        [Authorize]
        [HttpPost("dse/save")]
        public async Task<IActionResult> SaveDse([FromBody] MarketPriceDateRequest request)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var result = await _service.SaveDseAsync(request.MP_DATE);
                _logger.LogInformation("DSE price saved for {Date} by {User}: {Count}", request.MP_DATE.ToString("dd-MMM-yyyy"), CurrentUserId, result.updatedCount);
                return Ok(result);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // GET api/market-price/cse?date=2026-12-15
        [Authorize]
        [HttpGet("cse")]
        public async Task<IActionResult> ReadCse(DateTime date)
        {
            try { return Ok(await _service.ReadCseAsync(date)); }
            catch (Exception ex) { return BadRequest(new { error = "File read failed: " + ex.Message }); }
        }

        // POST api/market-price/cse/save
        [Authorize]
        [HttpPost("cse/save")]
        public async Task<IActionResult> SaveCse([FromBody] MarketPriceDateRequest request)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var result = await _service.SaveCseAsync(request.MP_DATE);
                _logger.LogInformation("CSE price saved for {Date} by {User}: {Count}", request.MP_DATE.ToString("dd-MMM-yyyy"), CurrentUserId, result.updatedCount);
                return Ok(result);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        // POST api/market-price/average
        [Authorize]
        [HttpPost("average")]
        public async Task<IActionResult> SaveAverage([FromBody] MarketPriceDateRequest request)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return Unauthorized();
            try
            {
                var result = await _service.SaveAverageAsync(request.MP_DATE);
                _logger.LogInformation("Average price saved for {Date} by {User}: {Count}", request.MP_DATE.ToString("dd-MMM-yyyy"), CurrentUserId, result.updatedCount);
                return Ok(result);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
    }
}
