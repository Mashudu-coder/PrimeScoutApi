namespace PrimeScoutApi.Models.Dtos.AthleteDtos
{
    public class MyOfferDto
    {
        public int OfferId { get; set; }
        public string? ScoutName { get; set; }
        public string? ScoutOrganization { get; set; }
        public bool ScoutVerified { get; set; }
        public string? Title { get; set; }
        public DateOnly? EventDate { get; set; }
        public string? Location { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? Status { get; set; }
        public bool RequiresParentConsent { get; set; }
        public DateTime DateSent { get; set; }
    }

    public class RespondToOfferDto
    {
        public bool Approve { get; set; }
    }
}