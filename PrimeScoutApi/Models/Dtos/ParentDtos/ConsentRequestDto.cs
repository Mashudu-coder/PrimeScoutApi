namespace PrimeScoutApi.Models.Dtos.ParentDtos
{
    public class ConsentRequestDto
    {
        public int OfferId { get; set; }
        public int AthleteId { get; set; }
        public string? AthleteName { get; set; }
        public string? ScoutName { get; set; }
        public string? ScoutOrganization { get; set; }
        public string? Title { get; set; }
        public DateOnly? EventDate { get; set; }
        public string? Location { get; set; }
        public string? AttachmentUrl { get; set; }
        public DateTime DateSent { get; set; }
        public bool? ParentApproved { get; set; }
    }
}
