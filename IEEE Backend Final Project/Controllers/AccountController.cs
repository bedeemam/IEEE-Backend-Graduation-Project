using IEEE_Backend_Final_Project.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using IEEE_Backend_Final_Project.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.DependencyInjection; 
namespace IEEE_Backend_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public AccountController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                University = model.University
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // القيمة الافتراضية لأي حد بيسجل هي يوزر عادي
                string roleToAssign = "User";

                // بشوف لو الشخص ده كتب الكود السري صح وهو بيسجل بنقلبه أدمن 
                if (!string.IsNullOrEmpty(model.AdminSecretCode) && model.AdminSecretCode == "IEEE_Secret_Admin_2026")
                {
                    roleToAssign = "Admin";
                }

              
                // بنجيب الـ RoleManager عشان اشيك على الداتا بيز
                var roleManager = HttpContext.RequestServices.GetRequiredService<RoleManager<IdentityRole>>();

                if (!await roleManager.RoleExistsAsync(roleToAssign))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleToAssign));
                }
                // --------------------------------

                await _userManager.AddToRoleAsync(user, roleToAssign);

                string welcomeMessage = roleToAssign == "Admin"
                    ? "أهلاً يا أدمن! تم إنشاء حسابك بنجاح ولديك كل الصلاحيات."
                    : $"أهلاً وسهلاً بك يا {model.FullName}! تم إنشاء حسابك بنجاح.";

                return Ok(new
                {
                    message = welcomeMessage,
                    role = roleToAssign
                });
            }

            return BadRequest(result.Errors);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user != null && await _userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                var token = GenerateJwtToken(user, userRoles);

                // ---  رسالة الترحيب  ---
                string welcomeMessage = userRoles.Contains("Admin")
                    ? "أهلاً يا أدمن!"
                    : $" {user.FullName} أهلاً وسهلاً بك يا !";
                // ----------------------------------

                return Ok(new
                {
                    Token = token,
                    Message = welcomeMessage
                });
            }
            return Unauthorized();
        }

        private string GenerateJwtToken(ApplicationUser user, IList<string> roles)
        {
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var role in roles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var creds = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}