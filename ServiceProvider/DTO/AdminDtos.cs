namespace ServiceProvider.DTO
{
    public class AdminDtos
    {
        public record AdminStatsDto(int TotalUsers, int TotalProviders, int TotalBookings, decimal Revenue);
    }
}
