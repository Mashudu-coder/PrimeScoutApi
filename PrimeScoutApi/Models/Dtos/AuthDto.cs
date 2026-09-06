namespace PrimeScoutApi.Models.Dtos
{
    public class AuthDto
    {
        public int UserId { get; set; }
        public  required string Email { get; set; }
        public   string? Role { get; set; }
        public required string Token { get; set; }
    }
}
