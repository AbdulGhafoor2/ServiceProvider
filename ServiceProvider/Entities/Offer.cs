namespace ServiceProvider.Entities
{
    public class Offer
    {
     public int Id { get; set; }
    public int ProviderId { get; set; }         // FK to User as Provider
    public User? Provider { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string City { get; set; } = string.Empty;
    public bool Featured { get; set; } = false;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
}
