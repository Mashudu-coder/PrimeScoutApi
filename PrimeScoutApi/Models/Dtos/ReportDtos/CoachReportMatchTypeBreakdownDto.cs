namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class CoachReportMatchTypeBreakdownDto
    {
        public string MatchType { get; set; } = "";
        public int Played { get; set; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }
    }
}
