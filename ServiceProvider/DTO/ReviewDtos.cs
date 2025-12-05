namespace ServiceProvider.DTO
{
    public class ReviewDtos
    {
        public record CreateReviewDto(int BookingId, int Rating, string Comment);
        public record ReviewDto(int Id, int BookingId, int ProviderId, int CustomerId, int Rating, string Comment);

    }
}
