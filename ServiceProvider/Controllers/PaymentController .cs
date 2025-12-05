using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceProvider.Services;
using static ServiceProvider.DTO.PaymentDtos;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _service;
        public PaymentController(PaymentService service) => _service = service;

        [HttpPost("checkout")]
        // [Authorize]
        public async Task<IActionResult> Checkout(CheckoutRequestDto dto)
        {
            var resp = await _service.CheckoutAsync(dto);
            return Ok(resp);
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook(PaymentWebhookDto dto)
        {
            await _service.HandleWebhookAsync(dto);
            return Ok();
        }
    }
}
