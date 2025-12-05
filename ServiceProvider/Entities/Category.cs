using System;

namespace ServiceProvider.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    }
}
