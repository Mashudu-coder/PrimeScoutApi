namespace PrimeScoutApi.Models.Dtos.MatchDto
{
    public class UpdateMatchDto
    {
        public required int YourScore { get; set; }
        public required int OpponentScore { get; set; }
        public string? MatchNotes { get; set; }
    }
}
