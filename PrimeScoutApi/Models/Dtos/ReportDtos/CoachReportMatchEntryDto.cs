namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class CoachReportMatchEntryDto
    {
        public DateOnly? MatchDate { get; set; }
        public string? OpponentTeam { get; set; }
        public string? MatchType { get; set; }
        public string? MatchLocation { get; set; }
        public int? YourScore { get; set; }
        public int? OpponentScore { get; set; }
        public string? Result { get; set; }
        public string? MatchNotes { get; set; }
    }
}
