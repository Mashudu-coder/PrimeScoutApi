namespace PrimeScoutApi.Models.Dtos.CompetitionDtos
{
    public class AddCompetitionDto
    {
        public required string CompetitionName { get; set; }
        public string? StartDate { get; set; } // must be "YYYY-MM-DD" if provided
        public string? Venue { get; set; }
    }
}
