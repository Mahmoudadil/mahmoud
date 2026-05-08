using UserService.DTOs.ApplicationUser;

namespace UserService.Services.Abstraction
{
    public interface IAccountService
    {
        Task<AuthResponseDto?> Login(LoginDto dto);

        Task<bool> Register(RegisterDto dto);
    }
}
