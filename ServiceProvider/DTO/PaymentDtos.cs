namespace ServiceProvider.DTO
{
    public class PaymentDtos
    {
        public record CheckoutRequestDto(int BookingId, decimal Amount);
        public record CheckoutResponseDto(string CheckoutId, string Status);
        public record PaymentWebhookDto(string GatewayEvent, string GatewayId, int BookingId, decimal Amount, bool Success);

    }
}
