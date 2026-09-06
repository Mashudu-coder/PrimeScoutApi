namespace PrimeScoutApi.Models.Dtos
{
    public class GetUserDto
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string Email { get; set; } = null!;
        public string? Role { get; set; }
        public string? Status { get; set; }
        public DateTime? LastLogin { get; set; }
     
    }
}
