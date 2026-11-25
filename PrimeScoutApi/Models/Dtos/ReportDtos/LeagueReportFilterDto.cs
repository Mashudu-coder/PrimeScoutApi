namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class LeagueReportFilterDto
    {
        // Which of the admin's competitions to report on. Optional only
        // when the admin runs exactly one competition — otherwise required.
        public int? CompetitionId { get; set; }

        // Applies to which fixtures count toward standings/top scorers/
        // results/upcoming below. Leave both null for the whole season.
        public DateOnly? DateFrom { get; set; }
        public DateOnly? DateTo { get; set; }

        // "pdf" or "excel"
        public string Format { get; set; } = "pdf";
    }
}
