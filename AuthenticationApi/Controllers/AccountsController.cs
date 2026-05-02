using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace AuthenticationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController(IConfiguration configuration) : ControllerBase
    {
        public static ConcurrentDictionary<string, string> UserData { get; set; } 
            = new ConcurrentDictionary<string, string>();

        [HttpPost("login/{email}/{password}")]
        public async Task<IActionResult> Login(string email, string password)
        {
            await Task.Delay(500);
            var getEmail = UserData!.Keys.Where(e => e.Equals(email)).FirstOrDefault();
            if (!string.IsNullOrEmpty(getEmail))
            {
                UserData!.TryGetValue(email, out string? dbPassword);
                if (!Equals(dbPassword, password))
                {
                    return BadRequest("Invalid credentials");
                }
                string jwtToken = GenerateToken(email);
                return Ok(jwtToken);
            }
            return NotFound("User doesn't exist");
        }

        private string GenerateToken(string email)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Authentication:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
                (
                    audience: configuration["Authentication:Audience"]!,
                    issuer: configuration["Authentication:Issuer"]!,
                    signingCredentials: credentials,
                    expires: null
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        [HttpPost("register/{email}/{password}")]
        public async Task<IActionResult> Register(string email, string password)
        {
            await Task.Delay(500);
            var getEmail = UserData!.Keys.Where(e => e.Equals(email)).FirstOrDefault();
            if (!string.IsNullOrEmpty(getEmail))
                return BadRequest("User already registered");
            UserData[email] = password;
            return Ok("User registered successfully");
        }
    }
}
