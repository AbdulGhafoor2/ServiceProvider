using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Services;
using static ServiceProvider.DTO.OfferDtos;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProviderController : ControllerBase
    {
        private readonly ServiceDbContext _db;
        private readonly OfferService _offerService;
        public ProviderController(ServiceDbContext db, OfferService offerService)
        {
            _db = db;
            _offerService = offerService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var user = await _db.Users.Include(u => u.Offers).FirstOrDefaultAsync(u => u.Id == id && u.Role == UserRole.Provider);
            if (user == null) return NotFound();
            var offers = user.Offers.Select(o => new OfferDto(o.Id, o.ProviderId, o.CategoryId, o.Title, o.Description, o.Price, o.City, o.Featured, o.Latitude, o.Longitude));
            var profile = new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.CompanyName,
                user.Phone,
                user.City,
                user.Bio,
                Offers = offers
            };
            return Ok(profile);
        }

        [HttpPut("{id}")]
        // [Authorize(Roles = "Provider")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] User update) // or create a DTO
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            // Ensure only provider updates their own profile - check claims in real app
            user.CompanyName = update.CompanyName;
            user.Phone = update.Phone;
            user.City = update.City;
            user.Bio = update.Bio;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id}/reviews")]
        public async Task<IActionResult> GetReviews(int id, [FromServices] ReviewService reviewService)
        {
            var reviews = await reviewService.GetByProviderAsync(id);
            return Ok(reviews);
        }
    }
}
