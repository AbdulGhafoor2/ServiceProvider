using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceProvider.Services;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AdminService _service;
        public AdminController(AdminService service) => _service = service;

        [HttpGet("stats")]
        // [Authorize(Roles="Admin")]
        public async Task<IActionResult> Stats() => Ok(await _service.GetStatsAsync());

        [HttpPut("offer/{id}/feature")]
        // [Authorize(Roles="Admin")]
        public async Task<IActionResult> FeatureOffer(int id, [FromQuery] bool feature)
        {
            await _service.FeatureOfferAsync(id, feature);
            return NoContent();
        }
    }
}
