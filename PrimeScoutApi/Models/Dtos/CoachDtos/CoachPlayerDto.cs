namespace PrimeScoutApi.Models.Dtos.CoachDtos
{
    public class CoachPlayerDto
    {
        public int AthleteId { get; set; }
        public string? Name { get; set; }
        public string? Position { get; set; }
        public string? ProfilePhoto { get; set; }
        public bool? Verified { get; set; }
        public double? AverageRating { get; set; }
        public bool Recommended { get; set; }
    }
}
