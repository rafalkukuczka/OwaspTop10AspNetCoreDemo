using Microsoft.AspNetCore.Mvc;

namespace OwaspDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiagnosticsController(ILogger<DiagnosticsController> logger) : ControllerBase
{
    // OWASP A09: secure logging example.
    [HttpGet("failed-login-log-demo")]
    public IActionResult FailedLoginLogDemo(string userName)
    {
        logger.LogWarning("Security event: failed login for {UserName} from {Ip}", userName, HttpContext.Connection.RemoteIpAddress);
        return Ok("Logged warning. Check console output.");
    }

    // OWASP A10 2025 - Mishandling of Exceptional Conditions: do not leak internals.
    [HttpGet("secure-error")]
    public IActionResult SecureError()
    {
        try
        {
            throw new InvalidOperationException("Internal database connection string would be bad to expose.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Internal error occurred.");
            return Problem(title: "Something went wrong", detail: "Contact support with the trace id.");
        }
    }
}
