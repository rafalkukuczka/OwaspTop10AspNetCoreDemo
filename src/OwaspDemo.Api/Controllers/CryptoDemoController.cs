using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace OwaspDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CryptoDemoController : ControllerBase
{
    // OWASP A02/A04 depending on list version: insecure crypto demo.
    [HttpGet("vulnerable-sha1")]
    public IActionResult Sha1(string value)
    {
        var hash = SHA1.HashData(Encoding.UTF8.GetBytes(value));
        return Ok(Convert.ToHexString(hash));
    }

    // Safer pattern for passwords: use ASP.NET Core Identity PasswordHasher in real apps.
    [HttpGet("secure-note")]
    public IActionResult SecureNote()
    {
        return Ok(new
        {
            message = "For passwords use ASP.NET Core Identity PasswordHasher or Identity user management. For app secrets use Key Vault / environment variables / DPAPI/Data Protection."
        });
    }
}
