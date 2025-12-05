namespace ServiceProvider.DTO
{
    public class OfferDtos
    {
        public record OfferDto(int Id, int ProviderId, int CategoryId, string Title, string Description, decimal Price, string City, bool Featured, double? Latitude, double? Longitude);
        public record CreateOfferDto(int CategoryId, string Title, string Description, decimal Price, string City, double? Latitude, double? Longitude);
        public record UpdateOfferDto(int CategoryId, string Title, string Description, decimal Price, string City, bool Featured, double? Latitude, double? Longitude);

    }
}
