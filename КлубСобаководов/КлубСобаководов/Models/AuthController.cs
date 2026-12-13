using ClubAPI.Data;
using ClubAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ClubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // Ищем пользователя в БД по логину
            var user = await _context.KURS_Polzovatel
                .FirstOrDefaultAsync(u => u.Login == dto.Login);

            if (user == null)
                return Unauthorized(new { error = "Неверный логин или пароль" });

            // В реальности здесь должна быть проверка хеша пароля!
            // if (user.Parol_hash != PasswordHasher.Hash(dto.Password)) return Unauthorized(...);

            var token = GenerateJwtToken(user);
            return Ok(new TokenResponse { Token = token });
        }

        private string GenerateJwtToken(Polzovatel user) // Заменили KURS_Polzovatel на Polzovatel
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Роль берем из вашей БД. 1 = Admin, 2 = Owner (Visitor)
            string roleName = user.Kod_roli == 1 ? "Admin" : "Owner";

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Kod_polzovatelya.ToString()),
                new Claim(ClaimTypes.Name, user.Login),
                new Claim(ClaimTypes.Role, roleName)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}