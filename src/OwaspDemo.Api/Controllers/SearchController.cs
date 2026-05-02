using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OwaspDemo.Api.Data;
using OwaspDemo.Api.Dtos;

namespace OwaspDemo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SearchController(AppDbContext db) : ControllerBase
{
    // OWASP A03 - Injection: vulnerable raw SQL string concatenation.
    [HttpPost("vulnerable/users-by-email")]
    public async Task<IActionResult> UsersByEmailVulnerable(SearchRequest request)
    {
        var sql = "SELECT * FROM Users WHERE UserName = '" + request.Email + "'";
        var result = await db.Users.FromSqlRaw(sql).ToListAsync();
        return Ok(new { warning = "Vulnerable demo endpoint", generatedSql = sql, result });
    }

    // Fixed: LINQ parameterization.
    [HttpPost("secure/users-by-email")]
    public async Task<IActionResult> UsersByEmailSecure(SearchRequest request)
    {
        var result = await db.Users
            .AsNoTracking()
            .Where(u => u.UserName == request.Email)
            .ToListAsync();
        return Ok(result);
    }
}
