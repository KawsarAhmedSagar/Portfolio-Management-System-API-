using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagement.Services;

namespace PortfolioManagement.Controllers
{
    /// <summary>All Company Info (old UI/AllCompInfo.aspx).</summary>
    [ApiController]
    [Route("api/all-comp-info")]
    public class AllCompInfoController : ControllerBase
    {
        private readonly AllCompInfoService _service;

        public AllCompInfoController(AllCompInfoService service)
        {
            _service = service;
        }

        // GET api/all-comp-info
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try { return Ok(await _service.GetAllAsync()); }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
    }
}
