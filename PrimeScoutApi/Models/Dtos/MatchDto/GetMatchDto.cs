namespace PrimeScoutApi.Models.Dtos.MatchDto
{
    public class GetMatchDto
    {
        public int MatchId { get; set; }
        public DateOnly? MatchDate { get; set; }
        public string? MatchLocation { get; set; }
        public string? OpponentTeam { get; set; }
        public string? MatchType { get; set; }
        public bool? VerifiedStatus { get; set; }
        public int? CreatedByCoachId { get; set; }

        public int? YourScore { get; set; }
        public int? OpponentScore { get; set; }
        public string? Result { get; set; }
        public string? MatchNotes { get; set; }
    }
}
