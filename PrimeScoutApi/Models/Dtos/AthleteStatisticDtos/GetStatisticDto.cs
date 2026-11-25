namespace PrimeScoutApi.Models.Dtos.AthleteStatisticDtos
{
    public class GetStatisticDto
    {
        public int StatId { get; set; }
        public int? AthleteId { get; set; }
        public int? MatchId { get; set; }
        public int? Goals { get; set; }
        public int? Assists { get; set; }
        public int? MinutesPlayed { get; set; }
        public decimal? MatchRating { get; set; }
        public int? Cards { get; set; }
        public bool Verified { get; set; }

        // Pulled from the linked Match — powers the stat card display
        public DateOnly? MatchDate { get; set; }
        public string? OpponentTeam { get; set; }
        public string? MatchType { get; set; }
        public bool Rejected { get; set; }
    }
}
