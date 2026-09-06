namespace PrimeScoutApi.Models.Dtos.MediumDtos
{
    public class AddPostDto
    {
        public required string FileType { get; set; } // "Photo" or "Video"
        public required string FileUrl { get; set; }
        public int? FileSize { get; set; }
        public string? Caption { get; set; }
    }
}
