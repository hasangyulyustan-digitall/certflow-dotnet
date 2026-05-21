using CertFlow.Api.Data;
using CertFlow.Api.DTOs;
using CertFlow.Api.Models;
using CertFlow.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(CertFlowDbContext db, IPasswordHasher passwordHasher) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email)) return BadRequest("Email is required.");
        if (string.IsNullOrWhiteSpace(request.FullName)) return BadRequest("Full name is required.");
        if (request.Password.Length <= 6) return BadRequest("Password must be longer than 6 characters.");
        if (await db.Users.AnyAsync(x => x.Email == email)) return Conflict("A user with this email already exists.");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            FullName = request.FullName.Trim(),
            Department = request.Department?.Trim() ?? string.Empty,
            Role = UserRole.Employee
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return Ok(ToResponse(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid email or password.");
        }

        return Ok(ToResponse(user));
    }

    private static object ToResponse(AppUser user) => new
    {
        user.Id,
        user.Email,
        user.FullName,
        user.Department,
        user.Role
    };
}
