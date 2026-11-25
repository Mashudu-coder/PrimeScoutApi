namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class ScoutReportAthleteDto
    {
        public int AthleteId { get; set; }
        public string? Name { get; set; }
        public string? Sport { get; set; }
        public string? Position { get; set; }
        public string? Region { get; set; }
        public bool Verified { get; set; }
        public string? Tag { get; set; }

        public int MatchesPlayed { get; set; }
        public int TotalGoals { get; set; }
        public int TotalAssists { get; set; }
        public double? AverageRating { get; set; }

        public List<ScoutReportMatchEntryDto> MatchHistory { get; set; } = new();
    }
}
