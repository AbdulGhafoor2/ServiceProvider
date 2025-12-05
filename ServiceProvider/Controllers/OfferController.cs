using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceProvider.Context;
using ServiceProvider.Services;
using System.Security.Claims;
using static ServiceProvider.DTO.OfferDtos;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfferController : ControllerBase
    {
        private readonly OfferService _service;
        private readonly ServiceDbContext _db;
        public OfferController(OfferService service, ServiceDbContext db)
        {
            _service = service;
            _db = db;
        }

        [HttpPost]
        // [Authorize(Roles="Provider")]
        public async Task<IActionResult> Create(CreateOfferDto dto)
        {
            // providerId: extract from claims in real app
            var providerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0"); // replace with real auth
            var created = await _service.CreateAsync(providerId, dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] int? category, [FromQuery] string? city, [FromQuery] string? q, [FromQuery] double? lat, [FromQuery] double? lon, [FromQuery] bool? featured)
        {
            var results = await _service.SearchAsync(category, city, q, lat, lon, featured);
            return Ok(results);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [HttpPut("{id}")]
        // [Authorize(Roles="Provider")]
        public async Task<IActionResult> Update(int id, UpdateOfferDto dto)
        {
            // verify provider owns offer in real app
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }
    }
}
