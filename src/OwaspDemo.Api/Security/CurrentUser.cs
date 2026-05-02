using System.Security.Claims;

namespace OwaspDemo.Api.Security;

public static class CurrentUser
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return int.TryParse(value, out var id) ? id : 0;
    }
}
