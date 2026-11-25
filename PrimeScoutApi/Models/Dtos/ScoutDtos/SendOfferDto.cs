namespace PrimeScoutApi.Models.Dtos.ScoutDtos
{
    public class SendOfferDto
    {
        public string? Title { get; set; }
        public DateOnly? EventDate { get; set; }
        public string? Location { get; set; }
        public string? AttachmentUrl { get; set; }
    }
}
