namespace PrimeScoutApi.Models.Dtos.ScoutDtos
{
    public class ScoutDto
    {
        public int ScoutId { get; set; }
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public string? Organization { get; set; }
        public string? SportFocus { get; set; }
        public string? ContactInfo { get; set; }
        public string? ProfilePhoto { get; set; }
        public string? About { get; set; }
    }
}
