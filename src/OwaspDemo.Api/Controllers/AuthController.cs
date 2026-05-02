using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OwaspDemo.Api.Data;
using OwaspDemo.Api.Dtos;
using OwaspDemo.Api.Security;

namespace OwaspDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, JwtTokenService tokenService, ILogger<AuthController> logger) : ControllerBase
{
    // DEMO ONLY: password is always "Password123!".
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
        if (user is null || request.Password != "Password123!")
        {
            logger.LogWarning("Failed login for {UserName}", request.UserName);
            return Unauthorized(new { message = "Invalid credentials" });
        }

        logger.LogInformation("Successful login for {UserName}", request.UserName);
        return Ok(new { access_token = tokenService.CreateToken(user), role = user.Role });
    }
}
