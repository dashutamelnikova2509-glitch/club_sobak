namespace ClubAPI.Models
{
    public class LoginDto
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class TokenResponse
    {
        public string Token { get; set; }
    }
}