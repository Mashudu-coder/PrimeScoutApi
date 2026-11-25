namespace PrimeScoutApi.Models.Dtos.ScoutDtos
{
    public class WatchlistEntryDto
    {
        public int AthleteId { get; set; }
        public string? AthleteName { get; set; }
        public string? AthleteProfilePhoto { get; set; }
        public string? Position { get; set; }
        public string? Tag { get; set; }
        public DateTime DateAdded { get; set; }
    }
}
