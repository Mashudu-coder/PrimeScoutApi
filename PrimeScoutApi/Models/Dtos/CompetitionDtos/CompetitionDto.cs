namespace PrimeScoutApi.Models.Dtos.CompetitionDtos
{
    public class CompetitionDto
    {
        public int CompetitionId { get; set; }
        public string? CompetitionName { get; set; }
        public string? StartDate { get; set; } // "YYYY-MM-DD" string over the wire
        public string? Venue { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int TeamsJoinedCount { get; set; }
        public bool ScheduleGenerated { get; set; }
    }
}
