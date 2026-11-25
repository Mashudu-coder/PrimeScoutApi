namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class CoachReportDataDto
    {
        public string CoachName { get; set; } = "";
        public string? Affiliation { get; set; }
        public string? TeamName { get; set; }
        public DateTime GeneratedOn { get; set; }
        public string FilterSummary { get; set; } = "";

        public int MatchesPlayed { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public int GoalsScored { get; set; }
        public int GoalsConceded { get; set; }

        // Most recent results first, e.g. ["W", "W", "D", "L", "W"] — drawn
        // from the coach's full match history regardless of the report's
        // own date filters, since "current form" means right now.
        public List<string> RecentForm { get; set; } = new();

        public List<CoachReportMatchTypeBreakdownDto> MatchTypeBreakdown { get; set; } = new();
        public List<CoachReportMatchEntryDto> MatchHistory { get; set; } = new();
        public List<CoachReportMatchEntryDto> PendingResults { get; set; } = new();

        public List<CoachReportPlayerDto> Players { get; set; } = new();
        public List<CoachReportRosterGapDto> DidNotFeature { get; set; } = new();
        public List<CoachReportPositionDepthDto> SquadDepth { get; set; } = new();

        public int PendingStatVerifications { get; set; }
    }
}
