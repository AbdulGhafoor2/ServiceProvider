using ServiceProvider.DTO;
using ServiceProvider.Entities;
using ServiceProvider.Helpers;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Services
{
    public class RefreshTokenService
    {
        private readonly IUserRepository _userRepository; // existing
        private readonly IRefreshTokenRepository _refreshTokenRepo;
        private readonly JwtHelper _jwtHelper;
        private readonly IHttpContextAccessor _httpContextAccessor; // optional to capture IP

        public RefreshTokenService(IUserRepository userRepository,
                           IRefreshTokenRepository refreshTokenRepo,
                           JwtHelper jwtHelper,
                           IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _refreshTokenRepo = refreshTokenRepo;
            _jwtHelper = jwtHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<(string accessToken, string refreshToken)> GenerateTokensForUserAsync(User user)
        {
            var accessToken = _jwtHelper.GenerateToken(user);
            var refreshTokenString = _jwtHelper.GenerateRefreshTokenString();

            var ip = _httpContextAccessor?.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(30), // typical refresh token lifetime
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = ip,
                UserId = user.Id
            };

            await _refreshTokenRepo.AddAsync(refreshToken);

            return (accessToken, refreshTokenString);
        }

        public async Task<RefreshResponse> RefreshAsync(RefreshRequest request)
        {
            var existing = await _refreshTokenRepo.GetByTokenAsync(request.RefreshToken);
            if (existing == null)
                return new RefreshResponse { IsSuccess = false, Message = "Invalid refresh token." };

            if (existing.IsRevoked)
                return new RefreshResponse { IsSuccess = false, Message = "Refresh token revoked." };

            if (existing.ExpiresAt <= DateTime.UtcNow)
                return new RefreshResponse { IsSuccess = false, Message = "Refresh token expired." };

            // rotation: revoke current and create a new one
            var newRefreshTokenString = _jwtHelper.GenerateRefreshTokenString();
            var ip = _httpContextAccessor?.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            // revoke old
            existing.IsRevoked = true;
            existing.ReplacedByToken = newRefreshTokenString;
            await _refreshTokenRepo.UpdateAsync(existing);

            // create new
            var newRefreshToken = new RefreshToken
            {
                Token = newRefreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(30),
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = ip,
                UserId = existing.UserId
            };

            await _refreshTokenRepo.AddAsync(newRefreshToken);

            // create new access token
            var user = existing.User ?? await _userRepository.GetByEmailAsync(existing.User!.Email); // existing.User is included by repo
            var newAccessToken = _jwtHelper.GenerateToken(user!);

            return new RefreshResponse
            {
                IsSuccess = true,
                Message = "Token refreshed.",
                Token = newAccessToken,
                RefreshToken = newRefreshTokenString
            };
        }
    }
}
