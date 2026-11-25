namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class LeagueReportFixtureDto
    {
        public DateOnly? MatchDate { get; set; }
        public string? HomeTeam { get; set; }
        public string? AwayTeam { get; set; }
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public string? FixtureStatus { get; set; }
    }
}
