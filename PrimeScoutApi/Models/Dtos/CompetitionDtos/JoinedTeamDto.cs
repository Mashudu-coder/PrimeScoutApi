namespace PrimeScoutApi.Models.Dtos.CompetitionDtos
{
    public class JoinedTeamDto
    {
        public int TeamId { get; set; }
        public string? TeamName { get; set; }
        public string? CoachName { get; set; }
        public DateTime DateJoined { get; set; }
    }
}
