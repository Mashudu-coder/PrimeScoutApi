namespace PrimeScoutApi.Models.Dtos.TeamDtos
{
    public class SquadMemberDto
    {
        public int AthleteId { get; set; }
        public string? Name { get; set; }
        public string? Position { get; set; }
        public string? ProfilePhoto { get; set; }
        public int? JerseyNumber { get; set; }
        public bool? Verified { get; set; }
    }
}
