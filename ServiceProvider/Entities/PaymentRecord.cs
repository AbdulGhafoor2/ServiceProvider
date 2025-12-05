namespace ServiceProvider.Entities
{
    public class PaymentRecord
    {
        public int Id { get; set; }
        public string PaymentGatewayId { get; set; } = string.Empty; // external id
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
        public decimal Amount { get; set; }
        public bool Success { get; set; }
        public string? RawData { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
