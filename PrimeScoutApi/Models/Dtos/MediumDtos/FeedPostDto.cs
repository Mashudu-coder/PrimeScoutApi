namespace PrimeScoutApi.Models.Dtos.MediumDtos
{
    public class FeedPostDto
    {
        public int MediaId { get; set; }
        public int? AthleteId { get; set; }
        public string? AthleteName { get; set; }
        public string? Sport { get; set; }
        public string? Position { get; set; }
        public string? AthleteProfilePhoto { get; set; }

        public string? FileType { get; set; }
        public string? FileUrl { get; set; }
        public string? Caption { get; set; }
        public DateTime? UploadDate { get; set; }
        public bool? Verified { get; set; }

        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public bool LikedByMe { get; set; }
        public bool Rejected { get; set;  }
    }
}
