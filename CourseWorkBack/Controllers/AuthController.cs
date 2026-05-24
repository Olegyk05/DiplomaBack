using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseWorkBack.Data;
using CourseWorkBack.Models;
using CourseWorkBack.DataTransferObjects;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CourseWorkBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController: ControllerBase
    {
        private readonly CourseWorkBackContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(CourseWorkBackContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO request)
        {
            if (_context.User.Any(u => u.Login == request.login))
                return BadRequest("User already exists.");

            bool roleExists = _context.UserType.Any(ut => ut.Id == request.roleId);
            if (!roleExists)
            {
                return BadRequest($"Role with ID {request.roleId} does not exist.");
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.password);

            var user = new User
            {
                Login = request.login,
                HashedPassword = passwordHash,
                Type = request.roleId,
                FullName = request.userName
            };

            _context.User.Add(user);
            await _context.SaveChangesAsync();

            return Ok("User created!");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO request)
        {
            var user = await _context.User.FirstOrDefaultAsync(u => u.Login == request.login);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.password, user.HashedPassword))
                return Unauthorized("Invalid credentials.");

            var userType = await _context.UserType.FirstOrDefaultAsync(ut => ut.Id == user.Type);
            string roleName = userType?.TypeName ?? "User";

            string token = CreateJwt(user,roleName);
            return Ok(new { token });
        }

        private string CreateJwt(User user,string roleName)
        {
            /*var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.userId.ToString()),
            new Claim(ClaimTypes.Name, user.username)
            };*/

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, roleName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration["JwtSettings:Key"]
            ));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(12),
                signingCredentials: creds
            );

            /*var token = new JwtSecurityToken(
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds
            )*/
            ;

            var result = new JwtSecurityTokenHandler().WriteToken(token);

            return result;
        }

    }
}
