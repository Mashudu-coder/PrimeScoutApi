namespace PrimeScoutApi.Models.Dtos
{
    public class AddUserDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public required string Password { get; set; }
        public required string Role { get; set; }

        // Required only if athlete is under 18
        public int? ParentId { get; set; }
        public string? ParentEmail { get; set; } // required if Athlete and under 18
    }
}
