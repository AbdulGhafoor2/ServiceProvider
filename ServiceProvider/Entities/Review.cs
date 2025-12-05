namespace ServiceProvider.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }

        public int ProviderId { get; set; }
        public User? Provider { get; set; }

        public int CustomerId { get; set; }
        public User? Customer { get; set; }

        public int Rating { get; set; } // 1..5
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
