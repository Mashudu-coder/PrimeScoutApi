namespace PrimeScoutApi.Models.Dtos.CoachDtos
{
    public class GetCoachDto
    {
        public int CoachId { get; set; }
        public string? Name { get; set; }
        public string? Affiliation { get; set; }   // used as "Title" e.g. "Head Coach"
        public string? ProfilePhoto { get; set; }
        public string? About { get; set; }
        public double Rating { get; set; }
        public int MatchesPlayed { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public int? UserId { get; set; }
    }
}
