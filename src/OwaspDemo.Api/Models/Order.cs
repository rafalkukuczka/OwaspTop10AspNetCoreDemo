namespace OwaspDemo.Api.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser? User { get; set; }
    public string Product { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string Status { get; set; } = "New";
}
