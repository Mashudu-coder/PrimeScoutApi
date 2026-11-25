namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class LeagueReportTopScorerDto
    {
        public string? Name { get; set; }
        public string? TeamName { get; set; }
        public int Goals { get; set; }
        public int Assists { get; set; }
    }
}
