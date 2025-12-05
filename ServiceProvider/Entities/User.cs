using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceProvider.Entities
{
    public enum UserRole { Customer, Provider, Admin }
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
       
        [NotMapped]
        public string ConfirmPassword { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Customer;

        // provider profile fields (nullable for customers)
        public string? CompanyName { get; set; }
        public string? Phone { get; set; }
        public string? City { get; set; }
        public string? Bio { get; set; }

        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}


