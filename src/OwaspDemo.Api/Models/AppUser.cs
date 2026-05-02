namespace OwaspDemo.Api.Models;

public class AppUser
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public string PasswordHash { get; set; } = string.Empty;
    public string ApiKeyEncrypted { get; set; } = string.Empty;
}
