namespace PrimeScoutApi.Models.Dtos.ParentDtos
{
    public class ConsentRequestDto
    {
        public int OfferId { get; set; }
        public int AthleteId { get; set; }
        public string? AthleteName { get; set; }
        public string? ScoutName { get; set; }
        public string? ScoutOrganization { get; set; }
        public string? OfferMessage { get; set; }
        public DateTime DateSent { get; set; }
        public bool? ParentApproved { get; set; }
    }
}
