using ServiceProvider.Entities;
using ServiceProvider.Interfaces;
using static ServiceProvider.DTO.BookingDtos;

namespace ServiceProvider.Services
{
    public class BookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IOfferRepository _offerRepo;
        private readonly IUserRepository _userRepo;
        public BookingService(IBookingRepository bookingRepo, IOfferRepository offerRepo, IUserRepository userRepo)
        {
            _bookingRepo = bookingRepo;
            _offerRepo = offerRepo;
            _userRepo = userRepo;
        }

        public async Task<BookingDto> CreateAsync(int customerId, CreateBookingDto dto)
        {
            var offer = await _offerRepo.GetAsync(dto.OfferId) ?? throw new Exception("Offer not found");
            var booking = new Booking
            {
                OfferId = offer.Id,
                CustomerId = customerId,
                ProviderId = offer.ProviderId,
                ScheduledAt = dto.ScheduledAt,
                Amount = dto.Amount
            };
            await _bookingRepo.AddAsync(booking);
            return new BookingDto(booking.Id, booking.OfferId, booking.CustomerId, booking.ProviderId, booking.ScheduledAt, booking.Status.ToString(), booking.Amount, booking.IsPaid);
        }

        public async Task AcceptAsync(int bookingId, int providerId)
        {
            var b = await _bookingRepo.GetAsync(bookingId) ?? throw new Exception("Booking not found");
            if (b.ProviderId != providerId) throw new Exception("Not authorized");
            if (b.Status != BookingStatus.Pending) throw new Exception("Cannot accept non-pending");
            b.Status = BookingStatus.Accepted;
            await _bookingRepo.UpdateAsync(b);
        }

        public async Task UpdateStatusAsync(int bookingId, string statusStr, int actorId)
        {
            var b = await _bookingRepo.GetAsync(bookingId) ?? throw new Exception("Booking not found");
            // actorId can be provider or customer if allowed; simple rules:
            if (!Enum.TryParse<BookingStatus>(statusStr, true, out var status))
                throw new Exception("Invalid status");

            // Example rules:
            if (status == BookingStatus.Cancelled)
            {
                if (b.CustomerId != actorId && b.ProviderId != actorId) throw new Exception("Not authorized to cancel");
                b.Status = BookingStatus.Cancelled;
            }
            else if (status == BookingStatus.Started)
            {
                if (b.ProviderId != actorId) throw new Exception("Only provider can start");
                b.Status = BookingStatus.Started;
            }
            else if (status == BookingStatus.Completed)
            {
                if (b.ProviderId != actorId) throw new Exception("Only provider can complete");
                b.Status = BookingStatus.Completed;
            }
            else
            {
                throw new Exception("Unsupported transition");
            }
            await _bookingRepo.UpdateAsync(b);
        }

        public async Task<IEnumerable<BookingDto>> ListAsync(int? providerId = null, int? customerId = null)
        {
            IEnumerable<Booking> items;
            if (providerId.HasValue) items = await _bookingRepo.GetByProviderAsync(providerId.Value);
            else if (customerId.HasValue) items = await _bookingRepo.GetByCustomerAsync(customerId.Value);
            else items = await _bookingRepo.GetAllAsync();

            return items.Select(b => new BookingDto(b.Id, b.OfferId, b.CustomerId, b.ProviderId, b.ScheduledAt, b.Status.ToString(), b.Amount, b.IsPaid));
        }
    }
}
