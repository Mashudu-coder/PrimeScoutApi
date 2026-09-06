namespace PrimeScoutApi.Models.Dtos.ScoutDtos
{
    public class DiscoverFilterDto
    {
        public string? Sport { get; set; }
        public string? Position { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public string? Region { get; set; }
        public double? MinimumRating { get; set; }
    }
}
