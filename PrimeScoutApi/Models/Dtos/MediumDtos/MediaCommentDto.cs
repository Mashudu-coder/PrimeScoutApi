namespace PrimeScoutApi.Models.Dtos.MediumDtos
{
    public class MediaCommentDto
    {
        public int MediaCommentId { get; set; }
        public int AthleteId { get; set; }
        public string? AthleteName { get; set; }
        public string? AthleteProfilePhoto { get; set; }
        public string? CommentText { get; set; }
        public DateTime CommentDate { get; set; }
    }
}
