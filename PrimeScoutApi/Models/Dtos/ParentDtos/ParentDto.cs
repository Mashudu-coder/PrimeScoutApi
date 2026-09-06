namespace PrimeScoutApi.Models.Dtos.ParentDtos
{
    public class ParentDto
    {
        public int ParentId { get; set; }
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public string? ContactInfo { get; set; }
        public bool? ConsentStatus { get; set; }
    }
}
