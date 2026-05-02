using System.Net;

namespace OwaspDemo.Api.Security;

public class SsrfProtection
{
    private static readonly HashSet<string> AllowedHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "api.github.com",
        "jsonplaceholder.typicode.com"
    };

    public async Task<(bool IsAllowed, string Reason)> ValidateAsync(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return (false, "Invalid URL.");

        if (uri.Scheme != Uri.UriSchemeHttps)
            return (false, "Only HTTPS is allowed.");

        if (!AllowedHosts.Contains(uri.Host))
            return (false, "Host is not whitelisted.");

        var addresses = await Dns.GetHostAddressesAsync(uri.Host);
        if (addresses.Any(IsPrivateOrLocalAddress))
            return (false, "Private, loopback, link-local or metadata address blocked.");

        return (true, "OK");
    }

    private static bool IsPrivateOrLocalAddress(IPAddress ip)
    {
        if (IPAddress.IsLoopback(ip)) return true;
        var bytes = ip.GetAddressBytes();
        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        {
            return bytes[0] == 10 ||
                   bytes[0] == 127 ||
                   (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
                   (bytes[0] == 192 && bytes[1] == 168) ||
                   (bytes[0] == 169 && bytes[1] == 254); // cloud metadata/link-local
        }
        return ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal;
    }
}
