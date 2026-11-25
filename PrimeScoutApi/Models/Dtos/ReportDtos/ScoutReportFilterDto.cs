namespace PrimeScoutApi.Models.Dtos.ReportDtos
{
    public class ScoutReportFilterDto
    {
        public string Scope { get; set; } = "Watchlist";

        // Only applied when Scope == "Watchlist" — filters to a specific
        // shortlist tag (e.g. "Priority"). Leave null for every tag.
        public string? Tag { get; set; }

        // Match-history date range — only stats from matches inside this
        // window are counted and listed. Leave both null for "all time".
        public DateOnly? DateFrom { get; set; }
        public DateOnly? DateTo { get; set; }

        public string? Region { get; set; }
        public string? Sport { get; set; }
        public string? Position { get; set; }

        // Filters out athletes whose average (verified) match rating,
        // within the date range above, falls below this floor.
        public double? MinimumRating { get; set; }

        // "pdf" or "excel"
        public string Format { get; set; } = "pdf";
    }
}
