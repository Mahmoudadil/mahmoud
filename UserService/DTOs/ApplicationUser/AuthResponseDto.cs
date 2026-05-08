namespace UserService.DTOs.ApplicationUser
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;

        public DateTime ExpirationDate { get; set; }
    }
}
