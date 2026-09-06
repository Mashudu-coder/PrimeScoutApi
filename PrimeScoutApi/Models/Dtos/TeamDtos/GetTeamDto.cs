namespace PrimeScoutApi.Models.Dtos.TeamDtos
{
    public class GetTeamDto
    {
        public int TeamId { get; set; }
        public int CoachId { get; set; }
        public string? TeamName { get; set; }
        public string InviteCode { get; set; } = null!;
    }
}
