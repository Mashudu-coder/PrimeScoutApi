namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class CoachReportPlayerDto
    {
        public int AthleteId { get; set; }
        public string? Name { get; set; }
        public string? Position { get; set; }
        public bool Verified { get; set; }

        public int MatchesPlayed { get; set; }
        public int TotalGoals { get; set; }
        public int TotalAssists { get; set; }
        public int TotalCards { get; set; }
        public double? AverageRating { get; set; }
    }
}
