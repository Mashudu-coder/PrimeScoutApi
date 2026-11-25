namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class ScoutReportMatchEntryDto
    {
        public DateOnly? MatchDate { get; set; }
        public string? OpponentTeam { get; set; }
        public string? MatchType { get; set; }
        public int? Goals { get; set; }
        public int? Assists { get; set; }
        public int? MinutesPlayed { get; set; }
        public decimal? MatchRating { get; set; }
        public int? Cards { get; set; }
    }
}
