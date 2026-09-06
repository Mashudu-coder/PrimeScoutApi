namespace PrimeScoutApi.Models.Dtos
{
    public class UpdateUserDto
    {
        public string? Name { get; set; }

        // Athlete-specific
        public string? Sport { get; set; }
        public string? Position { get; set; }

        // Coach-specific
        public string? Affiliation { get; set; }

        // Parent-specific
        public string? ContactInfo { get; set; }
    }
}
