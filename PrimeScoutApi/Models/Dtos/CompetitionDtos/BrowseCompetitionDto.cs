namespace PrimeScoutApi.Models.Dtos.CompetitionDtos
{
    public class BrowseCompetitionDto
    {
        public int CompetitionId { get; set; }
        public string? CompetitionName { get; set; }
        public string? StartDate { get; set; }
        public string? Venue { get; set; }
        public string? LeagueAdminName { get; set; }
        public bool MyTeamJoined { get; set; }
    }
}
