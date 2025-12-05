using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceProvider.Services;
using System.Security.Claims;
using static ServiceProvider.DTO.ReviewDtos;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _service;
        public ReviewController(ReviewService service) => _service = service;

        [HttpPost]
        // [Authorize(Roles="Customer")]
        public async Task<IActionResult> Create(CreateReviewDto dto)
        {
            var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var created = await _service.CreateAsync(customerId, dto);
            return CreatedAtAction(nameof(GetByProvider), new { id = created.ProviderId }, created);
        }

        [HttpGet("provider/{id}")]
        public async Task<IActionResult> GetByProvider(int id)
        {
            var reviews = await _service.GetByProviderAsync(id);
            return Ok(reviews);
        }
    }
}
