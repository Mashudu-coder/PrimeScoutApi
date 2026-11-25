namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class ScoutReportDataDto
    {
        public string ScoutName { get; set; } = "";
        public string? Organization { get; set; }
        public DateTime GeneratedOn { get; set; }
        public string FilterSummary { get; set; } = "";
        public List<ScoutReportAthleteDto> Athletes { get; set; } = new();
    }
}
