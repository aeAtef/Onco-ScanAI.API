using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OncoScanAI.API.Data;
using OncoScanAI.API.DTOs;
using OncoScanAI.API.Models;
using OncoScanAI.API.Services;
using System.Security.Claims;

namespace OncoScanAI.API.Controllers
{
    //https://www.???.com/api/Auth/me
    //https://www.???.com/api/Auth/login
    //https://www.???.com/api/Auth/register

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(ApplicationDbContext context,JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // ================= REGISTER =================
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existingUser = await _context.Patients.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (existingUser != null)
            {
                return BadRequest("Email already exists");
            }

            var patient = new Patient
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return Ok("User Registered Successfully");
        }

        // ================= LOGIN =================
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Patients.FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null)
            {
                return BadRequest("Invalid Email Or Password");
            }

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return BadRequest("Invalid Email Or Password");
            }

            return Ok(new
            {
                token = _jwtService.GenerateToken(user)
        });
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetMyData()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var name = User.FindFirst(ClaimTypes.Name)?.Value;

            if (userId == null)
                return Unauthorized();

            return Ok(new
            {
                Name = name,
                Email = email,
            });
        }
    }
}