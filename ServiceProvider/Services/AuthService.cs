using Microsoft.AspNetCore.Identity;
using ServiceProvider.API.DTO;
using ServiceProvider.Entities;
using ServiceProvider.Helpers;
using ServiceProvider.Interfaces;
using ServiceProvider.Repositories;
namespace ServiceProvider.Services
{
    public class AuthService
    {
        private readonly RefreshTokenService _refreshTokenService;
        private readonly IUserRepository _userRepository;
        private readonly JwtHelper _jwtHelper;
        private readonly PasswordHasher<User> _passwordHasher = new();
        public AuthService(IUserRepository userRepository, JwtHelper jwtHelper, RefreshTokenService refreshTokenService)
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
            _refreshTokenService = refreshTokenService;
        }
        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return new AuthResponse { IsSuccess = false, Message = "Email already exists." };
            }
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Password = request.Password,
                ConfirmPassword = request.Password
            };
            user.ConfirmPassword = _passwordHasher.HashPassword(user, request.ConfirmPassword);
            user.Password = _passwordHasher.HashPassword(user, request.Password);
            await _userRepository.AddUserAsync(user);
            return new AuthResponse { IsSuccess = true, Message = "Registration successful." };
        }
        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
                return new AuthResponse { IsSuccess = false, Message = "Invalid email or password." };

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);
            if (result == PasswordVerificationResult.Failed)
                return new AuthResponse { IsSuccess = false, Message = "Invalid email or password." };
            // Generate and store both tokens
            var (accessToken, refreshToken) = await _refreshTokenService.GenerateTokensForUserAsync(user);

            return new AuthResponse
            {
                IsSuccess = true,
                Message = "Login successful.",
                Token = accessToken,
                RefreshToken = refreshToken,
            };
        }
    }
}