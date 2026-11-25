namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class CoachReportFilterDto
    {
        public DateOnly? DateFrom { get; set; }
        public DateOnly? DateTo { get; set; }

        // "League" | "Cup" | "Friendly" | "Tournament" — leave null for all
        public string? MatchType { get; set; }

        // "Win" | "Loss" | "Draw" — leave null for all results, including
        // matches that haven't been played/recorded yet
        public string? Result { get; set; }

        // "pdf" or "excel"
        public string Format { get; set; } = "pdf";
    }
}
