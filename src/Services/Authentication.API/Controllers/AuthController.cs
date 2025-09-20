using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using ELearning.Infrastructure.Services;
using ELearning.Models;
using Authentication.API.Models;

namespace Authentication.API.Controllers
{
    [EnableCors("AllowAll")] // This applies your CORS policy to this controller
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ICosmosDbService _cosmosDbService;
        private readonly IConfiguration _configuration;

        public AuthController(ICosmosDbService cosmosDbService, IConfiguration configuration)
        {
            _cosmosDbService = cosmosDbService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var users = await _cosmosDbService.GetItemsAsync<User>(
                    $"SELECT * FROM c WHERE c.Username = '{request.Username}'", 
                    "Users");
                
                var user = users.FirstOrDefault();
                
                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    return Unauthorized(new { message = "Invalid credentials" });
                }

                var token = GenerateJwtToken(user);
                return Ok(new { token, userId = user.Id, username = user.Username });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            Console.WriteLine("Register endpoint hit.");
            try
            {
                // Check if user exists
                Console.WriteLine("About to call GetItemsAsync...");
                var existingUsers = await _cosmosDbService.GetItemsAsync<User>(
                    $"SELECT * FROM c WHERE c.Username = '{request.Username}' OR c.email = '{request.Email}'",
                    "Users");

                if (existingUsers.Any())
                {
                    return BadRequest(new { message = "Username or email already exists" });
                }

                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
                };

                Console.WriteLine("About to call AddItemAsync...");
                await _cosmosDbService.AddItemAsync(user, user.Id, "Users");
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtSecret = _configuration["JwtSecret"] ?? "your-super-secret-jwt-key-that-should-be-at-least-32-characters-long";
            var key = Encoding.ASCII.GetBytes(jwtSecret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Name, user.Username)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
