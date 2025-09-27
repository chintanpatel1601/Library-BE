
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Api.Data;
using OnlineLibrary.Api.Dtos;
using OnlineLibrary.Api.Models;
using OnlineLibrary.Api.Services;

namespace OnlineLibrary.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokens;
        public AuthController(AppDbContext db, IConfiguration cfg)
        {
            _db = db;
            _tokens = new TokenService(cfg);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Email & Password required");

            if (await _db.Users.AnyAsync(u => u.Email == req.Email))
                return Conflict("Email already exists");

            var user = new User
            {
                Name = req.Name,
                Email = req.Email,
                PasswordHash = PasswordService.Hash(req.Password),
                Role = string.IsNullOrWhiteSpace(req.Role) ? "User" : req.Role
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(new { user.UserId, user.Name, user.Email, user.Role });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user is null || !PasswordService.Verify(req.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = _tokens.CreateToken(user.UserId, user.Name, user.Email, user.Role);
            var resp = new LoginResponse
            {
                UserId = user.UserId,
                Name = user.Name,
                Role = user.Role,
                Token = token
            };
            return Ok(resp);
        }
    }
}
