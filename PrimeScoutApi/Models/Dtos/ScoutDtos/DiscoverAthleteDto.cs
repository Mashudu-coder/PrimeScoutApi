namespace PrimeScoutApi.Models.Dtos.ScoutDtos
{
    public class DiscoverAthleteDto
    {
        public int AthleteId { get; set; }
        public string? Name { get; set; }
        public string? Sport { get; set; }
        public string? Position { get; set; }
        public string? Region { get; set; }
        public string? ProfilePhoto { get; set; }
        public bool? Verified { get; set; }
        public double? AverageRating { get; set; }
        public bool TopRated { get; set; }
        public bool IsFavorited { get; set; }
    }
}
