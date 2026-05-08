using Microsoft.AspNetCore.Mvc;
using UserService.DTOs.ApplicationUser;
using UserService.Services.Abstraction;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = await _accountService.Register(dto);

            if (user==false)
                return BadRequest();

            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _accountService.Login(dto);

            if (result == null)
                return Unauthorized();

            return Ok(result);
        }
    }
}
