namespace ServiceProvider.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedByIp { get; set; } = string.Empty;
        public int UserId { get; set; }
        public User? User { get; set; }

        // Optional: store replaced by token for rotation management
        public string? ReplacedByToken { get; set; }
    }
}
