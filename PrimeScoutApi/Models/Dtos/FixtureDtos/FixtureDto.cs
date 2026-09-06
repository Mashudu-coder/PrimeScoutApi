namespace PrimeScoutApi.Models.Dtos.FixtureDtos
{
    public class FixtureDto
    {
        public int MatchId { get; set; }
        public int CompetitionId { get; set; }
        public int HomeTeamId { get; set; }
        public string? HomeTeamName { get; set; }
        public int AwayTeamId { get; set; }
        public string? AwayTeamName { get; set; }
        public string? MatchDate { get; set; } // "YYYY-MM-DD" string over the wire
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public string? FixtureStatus { get; set; }
    }
}
