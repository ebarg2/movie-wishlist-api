using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyNewApi.Data;
using MyNewApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace MyNewApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserControoller : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public UserControoller(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Registration(string login, string password)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == login);
            if (existingUser != null)
            {
                return Conflict("Пользователь с таким логином уже существует");
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User
            {
                Username = login,
                PasswordHash = passwordHash
            };


            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Created($"/api/user/{user.Id}", new UserResponse
            {
                Id = user.Id,
                Username = user.Username
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string login, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == login);

            if (user == null)
            {
                return Unauthorized("Пользователя не найден");
            }

            bool passwordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!passwordValid)
            {
                return Unauthorized("Неверный пароль");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new {token = tokenString});
        }

        
        //private async Task<ActionResult<User>> GetUser(int id)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null) { return NotFound(); }
        //    return user;
        //}

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserResponse>> GetCurrentUser()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("Не удалось определить пользователя");
            }

            var userId = int.Parse(userIdClaim);
            var user = await _context.Users.FindAsync(userId);

            if (user==null)
            {
                return Unauthorized("Пользователь не найден");
            }

            return Ok(new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
            });
              
        }

    }
    
}