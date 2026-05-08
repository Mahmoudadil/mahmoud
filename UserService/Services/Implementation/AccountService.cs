using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.DTOs.ApplicationUser;
using UserService.Models;
using UserService.Services.Abstraction;

namespace UserService.Services.Implementation
{
    public class AccountService:IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AccountService(UserManager<ApplicationUser> userManager, IConfiguration config, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _config = config;
            _roleManager = roleManager;
        }

        public async Task<AuthResponseDto?> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return null;

            var valid = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!valid)
                return null;

            var roles = await _userManager.GetRolesAsync(user);

            var token = GenerateAccessToken(user, roles);

            return new AuthResponseDto
            {
                Token = token,
                ExpirationDate = DateTime.UtcNow.AddHours(1),
            };
        }

        public async Task<bool> Register(RegisterDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return false;

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return false;

            if (!await _roleManager.RoleExistsAsync("Customer"))
                await _roleManager.CreateAsync(new IdentityRole("Customer"));

            await _userManager.AddToRoleAsync(user, "Customer");
            var assignRole = await _userManager.AddToRoleAsync(user, "Customer");
            if (assignRole == null)
            {
                await _userManager.DeleteAsync(user);
                return false;
            }


            return true;
        }

        private string GenerateAccessToken(ApplicationUser user, IList<string> roles)
        {
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.FullName));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));//to store unique identity (key)

            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:SecretKey"]));
            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);


            JwtSecurityToken token = new JwtSecurityToken(
       issuer: _config["JWT:IssuerIP"],
       audience: _config["JWT:AudienceIP"],
       expires: DateTime.UtcNow.AddHours(1),
       claims: claims,
       signingCredentials: signingCredentials
       );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
