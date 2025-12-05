using ServiceProvider.Entities;
using ServiceProvider.Interfaces;
using static ServiceProvider.DTO.PaymentDtos;

namespace ServiceProvider.Services
{
    public class PaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IBookingRepository _bookingRepo;
        public PaymentService(IPaymentRepository paymentRepo, IBookingRepository bookingRepo)
        {
            _paymentRepo = paymentRepo;
            _bookingRepo = bookingRepo;
        }

        public async Task<CheckoutResponseDto> CheckoutAsync(CheckoutRequestDto dto)
        {
            var booking = await _bookingRepo.GetAsync(dto.BookingId) ?? throw new Exception("Booking not found");
            // simulate creating a checkout session
            var checkoutId = Guid.NewGuid().ToString();
            // store a PaymentRecord with pending state
            var pr = new PaymentRecord
            {
                PaymentGatewayId = checkoutId,
                BookingId = booking.Id,
                Amount = dto.Amount,
                Success = false,
                RawData = "checkout-created"
            };
            await _paymentRepo.AddAsync(pr);
            return new CheckoutResponseDto(checkoutId, "created");
        }

        public async Task HandleWebhookAsync(PaymentWebhookDto dto)
        {
            var pr = await _paymentRepo.GetByGatewayIdAsync(dto.GatewayId);
            if (pr == null)
            {
                pr = new PaymentRecord
                {
                    PaymentGatewayId = dto.GatewayId,
                    BookingId = dto.BookingId,
                    Amount = dto.Amount,
                    Success = dto.Success,
                    RawData = dto.GatewayEvent
                };
                await _paymentRepo.AddAsync(pr);
            }
            else
            {
                pr.Success = dto.Success;
                pr.RawData = dto.GatewayEvent;
                await _paymentRepo.UpdateAsync(pr);
            }

            if (dto.Success)
            {
                var booking = await _bookingRepo.GetAsync(dto.BookingId);
                if (booking != null)
                {
                    booking.IsPaid = true;
                    await _bookingRepo.UpdateAsync(booking);
                }
            }
        }
    }

}
