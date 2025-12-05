using ServiceProvider.Entities;
using ServiceProvider.Interfaces;
using static ServiceProvider.DTO.OfferDtos;

namespace ServiceProvider.Services
{
    public class OfferService
    {
        private readonly IOfferRepository _repo;
        private readonly ICategoryRepository _categoryRepo;
        public OfferService(IOfferRepository repo, ICategoryRepository categoryRepo)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
        }

        public async Task<OfferDto> CreateAsync(int providerId, CreateOfferDto dto)
        {
            // ensure category exists
            var cat = await _categoryRepo.GetAsync(dto.CategoryId) ?? throw new Exception("Category not found");
            var offer = new Offer
            {
                ProviderId = providerId,
                CategoryId = dto.CategoryId,
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                City = dto.City,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude
            };
            await _repo.AddAsync(offer);
            return new OfferDto(offer.Id, offer.ProviderId, offer.CategoryId, offer.Title, offer.Description, offer.Price, offer.City, offer.Featured, offer.Latitude, offer.Longitude);
        }

        public async Task<IEnumerable<OfferDto>> SearchAsync(int? category, string? city, string? q, double? lat, double? lon, bool? featured)
        {
            var results = await _repo.SearchAsync(category, city, q, lat, lon, featured);
            return results.Select(o => new OfferDto(o.Id, o.ProviderId, o.CategoryId, o.Title, o.Description, o.Price, o.City, o.Featured, o.Latitude, o.Longitude));
        }

        public async Task<OfferDto> GetByIdAsync(int id)
        {
            var o = await _repo.GetAsync(id) ?? throw new Exception("Offer not found");
            return new OfferDto(o.Id, o.ProviderId, o.CategoryId, o.Title, o.Description, o.Price, o.City, o.Featured, o.Latitude, o.Longitude);
        }

        public async Task UpdateAsync(int id, UpdateOfferDto dto)
        {
            var o = await _repo.GetAsync(id) ?? throw new Exception("Offer not found");
            o.CategoryId = dto.CategoryId;
            o.Title = dto.Title;
            o.Description = dto.Description;
            o.Price = dto.Price;
            o.City = dto.City;
            o.Featured = dto.Featured;
            o.Latitude = dto.Latitude;
            o.Longitude = dto.Longitude;
            await _repo.UpdateAsync(o);
        }

        public async Task<IEnumerable<OfferDto>> GetByProviderAsync(int providerId)
        {
            var q = await _repo.GetByProviderAsync(providerId);
            return q.Select(o => new OfferDto(o.Id, o.ProviderId, o.CategoryId, o.Title, o.Description, o.Price, o.City, o.Featured, o.Latitude, o.Longitude));
        }
    }
}