namespace PrimeScoutApi.Models.Dtos.AthleteDtos
{
    public class AthleteDto
    {
        public int AthleteId { get; set; }
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Sport { get; set; }
        public string? Position { get; set; }
        public string? CareerProgression { get; set; }
        public string? ProfilePhoto { get; set; }
        public bool? Verified { get; set; }
        public int? ParentId { get; set; }
        public string? Region { get; set; }
        public string? About { get; set; }
        public bool Recommended { get; set; }
    }
}
