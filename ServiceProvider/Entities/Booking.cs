namespace ServiceProvider.Entities
{
    public enum BookingStatus { Pending, Accepted, Started, Completed, Cancelled }

    public class Booking
    {
        public int Id { get; set; }
        public int OfferId { get; set; }
        public Offer? Offer { get; set; }

        public int CustomerId { get; set; }
        public User? Customer { get; set; }

        public int ProviderId { get; set; }   // convenience FK to provider
        public User? Provider { get; set; }

        public DateTime ScheduledAt { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public decimal Amount { get; set; }
        public bool IsPaid { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
