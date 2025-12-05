namespace ServiceProvider.DTO
{
    public class BookingDtos
    {
        public record CreateBookingDto(int OfferId, DateTime ScheduledAt, decimal Amount);
        public record BookingDto(int Id, int OfferId, int CustomerId, int ProviderId, DateTime ScheduledAt, string Status, decimal Amount, bool IsPaid);
        public record UpdateBookingStatusDto(string Status); // start/complete/cancel

    }
}
