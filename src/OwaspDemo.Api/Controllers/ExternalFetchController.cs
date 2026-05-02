using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OwaspDemo.Api.Dtos;
using OwaspDemo.Api.Services;

namespace OwaspDemo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ExternalFetchController(IHttpClientFactory httpClientFactory, SafeExternalFetchService safeFetch) : ControllerBase
{
    // OWASP A10 - SSRF: vulnerable. User controls the destination URL.
    [HttpPost("vulnerable")]
    public async Task<IActionResult> FetchVulnerable(FetchRequest request)
    {
        var client = httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(3);
        var content = await client.GetStringAsync(request.Url);
        return Ok(content.Length > 1000 ? content[..1000] : content);
    }

    // Fixed: whitelist + HTTPS + IP checks + timeout + length limit.
    [HttpPost("secure")]
    public async Task<IActionResult> FetchSecure(FetchRequest request)
    {
        try
        {
            return Ok(await safeFetch.FetchAsync(request.Url));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
