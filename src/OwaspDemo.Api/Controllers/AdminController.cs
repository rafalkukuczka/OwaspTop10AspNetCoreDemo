using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OwaspDemo.Api.Data;

namespace OwaspDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController(AppDbContext db) : ControllerBase
{
    // OWASP A01: vulnerable. Any authenticated user can list users.
    [Authorize]
    [HttpGet("vulnerable/users")]
    public async Task<IActionResult> UsersVulnerable()
        => Ok(await db.Users.AsNoTracking().ToListAsync());

    // Fixed: role-based authorization.
    [Authorize(Roles = "Admin")]
    [HttpGet("secure/users")]
    public async Task<IActionResult> UsersSecure()
        => Ok(await db.Users.AsNoTracking().ToListAsync());
}
