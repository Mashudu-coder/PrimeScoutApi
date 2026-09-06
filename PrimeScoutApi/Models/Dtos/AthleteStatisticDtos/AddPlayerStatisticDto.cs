namespace PrimeScoutApi.Models.Dtos.AthleteStatisticDtos
{
    public class AddPlayerStatisticDto
    {
        public required int MatchId { get; set; }
        public int? Goals { get; set; }
        public int? Assists { get; set; }
        public int? MinutesPlayed { get; set; }
        public decimal? MatchRating { get; set; }
        public int? Cards { get; set; }
    }
}
