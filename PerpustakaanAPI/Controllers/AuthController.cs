using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PerpustakaanAPI.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using PerpustakaanAPI.Model;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PerpustakaanAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly perpusContext dbc;

        public AuthController(perpusContext context)
        {
            dbc = context;
        }

        private string HashPassword(String password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));

            return Convert.ToHexString(hash).ToLower();
        }

        private string GenerateToken(User user)
        {
            var claims = new[]
            {
               new Claim("userId", user.Id.ToString()),
               new Claim("email", user.Email),
               new Claim("role", user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk"));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(claims: claims, expires: DateTime.Now.AddDays(2), signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("Regsiter")]
        public async Task<IActionResult> register(registerrequest result)
        {
            var user = await dbc.Users.FirstOrDefaultAsync(u => u.Email == result.Email);

            if(user == null)
            {
                return BadRequest("Email belum digunakan");
            }

            var emailex = await dbc.Users.AnyAsync(u => u.Email == result.Email);

            if (emailex)
            {
                return Conflict("Email Sudah digunakan");
            }

            var users = new User
            {
                FullName = result.FullName,
                Username = result.UserName,
                Email = result.Email,
                PasswordHash = HashPassword(result.Password),
                Role = "user"
            };

            dbc.Users.Add(users);

            await dbc.SaveChangesAsync();

            return Ok("Berhasil Register");
        }

        [HttpPost("Login")]
        public IActionResult Login(loginRequest result)
        {
            var hashpasswrod = HashPassword(result.password);

            var user = dbc.Users.FirstOrDefault(u => u.Email == result.Email && u.PasswordHash == hashpasswrod);

            if (user == null)
            {
                return BadRequest("User Tidak Ditemukan dan passwrod tidak ditemukan");
            }

            

            var token = GenerateToken(user);

            return Ok(new
            {
                message = "berhasil Login",
                token = token
            });
        }

        public class registerrequest
        {
            [Required] public string FullName { get; set; }

            [Required] public string UserName { get; set; }
            [Required] public string Email { get; set; }
            [Required] public string Password { get; set;  }

        }

        public class loginRequest
        {
            [Required] public string Email { get; set; }
            [Required] public string password { get; set; }
        }

    }
}
