using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceProvider.Services;
using System.Security.Claims;
using static ServiceProvider.DTO.BookingDtos;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly BookingService _service;
        public BookingController(BookingService service) => _service = service;

        [HttpPost]
        // [Authorize(Roles="Customer")]
        public async Task<IActionResult> Create(CreateBookingDto dto)
        {
            var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var created = await _service.CreateAsync(customerId, dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}/accept")]
        // [Authorize(Roles="Provider")]
        public async Task<IActionResult> Accept(int id)
        {
            var providerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            await _service.AcceptAsync(id, providerId);
            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateBookingStatusDto dto)
        {
            var actorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            await _service.UpdateStatusAsync(id, dto.Status, actorId);
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] int? providerId, [FromQuery] int? customerId)
        {
            var items = await _service.ListAsync(providerId, customerId);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var list = await _service.ListAsync(null, null);
            var item = list.FirstOrDefault(b => b.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }
    }
}
