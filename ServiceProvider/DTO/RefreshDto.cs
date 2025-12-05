namespace ServiceProvider.DTO
{
    public class RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
    public class RefreshResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;         // New access token
        public string RefreshToken { get; set; } = string.Empty;  // New refresh token (rotated)
    }
}
