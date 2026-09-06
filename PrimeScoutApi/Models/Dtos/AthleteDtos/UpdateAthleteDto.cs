namespace PrimeScoutApi.Models.Dtos.AthleteDtos
{
    public class UpdateAthleteDto
    {
        public string? Name { get; set; }
        public string? Sport { get; set; }
        public string? Position { get; set; }
        public string? CareerProgression { get; set; }
        public string? ProfilePhoto { get; set; }

        public string? Region { get; set; }
        public string? About { get; set; }
    }
}
