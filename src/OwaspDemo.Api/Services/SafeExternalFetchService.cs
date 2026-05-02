using OwaspDemo.Api.Security;

namespace OwaspDemo.Api.Services;

public class SafeExternalFetchService(HttpClient httpClient, SsrfProtection ssrfProtection)
{
    public async Task<string> FetchAsync(string url)
    {
        var validation = await ssrfProtection.ValidateAsync(url);
        if (!validation.IsAllowed)
            throw new InvalidOperationException(validation.Reason);

        using var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return content.Length > 2000 ? content[..2000] : content;
    }
}
