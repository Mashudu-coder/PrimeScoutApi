namespace PrimeScoutApi.Models.Dtos.LeagueAdminDtos
{
    public class LeagueAdminDto
    {
        public int LeagueAdminId { get; set; }
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public string? Organization { get; set; }
    }
}
