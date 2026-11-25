namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class LeagueReportDataDto
    {
        public string AdminName { get; set; } = "";
        public string? Organization { get; set; }
        public string CompetitionName { get; set; } = "";
        public string? Venue { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateTime GeneratedOn { get; set; }
        public string FilterSummary { get; set; } = "";

        public int TeamsJoined { get; set; }
        public int TotalFixtures { get; set; }
        public int CompletedFixtures { get; set; }
        public int UpcomingFixturesCount { get; set; }

        public List<LeagueReportStandingRowDto> Standings { get; set; } = new();
        public List<LeagueReportTopScorerDto> TopScorers { get; set; } = new();
        public List<LeagueReportFixtureDto> RecentResults { get; set; } = new();
        public List<LeagueReportFixtureDto> UpcomingFixtures { get; set; } = new();
    }
}
