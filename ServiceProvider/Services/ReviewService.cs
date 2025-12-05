using ServiceProvider.Entities;
using ServiceProvider.Interfaces;
using static ServiceProvider.DTO.ReviewDtos;

namespace ServiceProvider.Services
{
    public class ReviewService
    {
        private readonly IReviewRepository _reviewRepo;
        private readonly IBookingRepository _bookingRepo;
        public ReviewService(IReviewRepository reviewRepo, IBookingRepository bookingRepo)
        {
            _reviewRepo = reviewRepo;
            _bookingRepo = bookingRepo;
        }

        public async Task<ReviewDto> CreateAsync(int customerId, CreateReviewDto dto)
        {
            var booking = await _bookingRepo.GetAsync(dto.BookingId) ?? throw new Exception("Booking not found");
            if (booking.CustomerId != customerId) throw new Exception("Not booking owner");
            if (booking.Status != BookingStatus.Completed) throw new Exception("Only after completion");

            var review = new Review
            {
                BookingId = dto.BookingId,
                ProviderId = booking.ProviderId,
                CustomerId = customerId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };
            await _reviewRepo.AddAsync(review);
            return new ReviewDto(review.Id, review.BookingId, review.ProviderId, review.CustomerId, review.Rating, review.Comment);
        }

        public async Task<IEnumerable<ReviewDto>> GetByProviderAsync(int providerId)
        {
            var list = await _reviewRepo.GetByProviderAsync(providerId);
            return list.Select(r => new ReviewDto(r.Id, r.BookingId, r.ProviderId, r.CustomerId, r.Rating, r.Comment));
        }
    }
}