using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceProvider.DTO;
using ServiceProvider.Services;
using System.Security.Cryptography.Xml;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefreshTokenController : ControllerBase
    {
        private readonly RefreshTokenService _refreshTokenService;
        public RefreshTokenController(RefreshTokenService refreshTokenService)
        {
            _refreshTokenService = refreshTokenService;
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            var response = await _refreshTokenService.RefreshAsync(request);
            if (!response.IsSuccess) return Unauthorized(response);
            return Ok(response);
        }
    }
}
