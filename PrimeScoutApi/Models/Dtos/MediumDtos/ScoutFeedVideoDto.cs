namespace PrimeScoutApi.Models.Dtos.MediumDtos
{
    public class ScoutFeedVideoDto
    {
        public int MediaId { get; set; }
        public int AthleteId { get; set; }
        public string? AthleteName { get; set; }
        public string? AthleteProfilePhoto { get; set; }
        public bool AthleteVerified { get; set; }
        public bool Recommended { get; set; }
        public string? Position { get; set; }
        public int? BirthYear { get; set; }
        public string? Region { get; set; }
        public string? DominantSide { get; set; }
        public string? FileUrl { get; set; }
        public string? Caption { get; set; }
        public DateTime UploadDate { get; set; }
        public bool IsShortlisted { get; set; }
    }
}
