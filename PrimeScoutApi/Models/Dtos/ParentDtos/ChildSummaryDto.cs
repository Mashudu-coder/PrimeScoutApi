namespace PrimeScoutApi.Models.Dtos.ParentDtos
{
    public class ChildSummaryDto
    {
        public int AthleteId { get; set; }
        public string? Name { get; set; }
        public string? Sport { get; set; }
        public string? Position { get; set; }
        public string? Region { get; set; }
        public string? ProfilePhoto { get; set; }
        public int TotalGoals { get; set; }
        public int TotalAssists { get; set; }
        public int MatchesPlayed { get; set; }
        public double? AverageRating { get; set; }
    }
}
