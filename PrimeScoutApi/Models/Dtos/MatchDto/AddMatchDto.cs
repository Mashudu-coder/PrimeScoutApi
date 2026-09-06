namespace PrimeScoutApi.Models.Dtos.MatchDto
{
    public class AddMatchDto
    {
        public required DateOnly MatchDate { get; set; }
        public required string OpponentTeam { get; set; }
        public required string MatchType { get; set; }  
        public string? MatchLocation { get; set; }
    }
}
