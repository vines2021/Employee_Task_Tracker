using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EmployeeTaskTracker.API.Data;
using EmployeeTaskTracker.API.Models;

namespace EmployeeTaskTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
public async Task<IActionResult> Register(string email, string password, string role, int? managerId = null)
{
    if (_context.Users.Any(u => u.Email == email))
        return BadRequest("Email already exists.");

    var user = new User { Email = email, PasswordHash = password, Role = role };
    _context.Users.Add(user);
    await _context.SaveChangesAsync(); // Save User first

    if (role == "Manager")
    {
        _context.Managers.Add(new Manager { UserId = user.Id });
    }
    else if (role == "Employee")
    {
        if (managerId == null || !_context.Managers.Any(m => m.Id == managerId))
            return BadRequest("Valid ManagerId is required for Employee.");

        _context.Employees.Add(new Employee { UserId = user.Id, ManagerId = managerId.Value });
    }
    else
    {
        return BadRequest("Invalid role.");
    }

    await _context.SaveChangesAsync(); // Save Manager or Employee
    return Ok("User registered successfully.");
}

       [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || user.PasswordHash != password)
                return Unauthorized("Invalid credentials.");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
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

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { token = jwt });
        }
    }
}