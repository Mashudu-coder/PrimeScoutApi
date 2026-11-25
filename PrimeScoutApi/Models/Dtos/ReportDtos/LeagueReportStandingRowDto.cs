namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class LeagueReportStandingRowDto
    {
        public string TeamName { get; set; } = "";
        public int Played { get; set; }
        public int Won { get; set; }
        public int Drawn { get; set; }
        public int Lost { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }
        public int GoalDifference { get; set; }
        public int Points { get; set; }

        // Most recent completed results first, e.g. ["W", "D", "L"] — drawn
        // from the team's full season history regardless of the report's
        // own date filters, since "current form" means right now.
        public List<string> Form { get; set; } = new();

        // Total disciplinary cards across the filtered fixtures, summed
        // from verified PlayerStatistic entries for that team's roster.
        public int Cards { get; set; }
    }
}
