namespace OwaspDemo.Api.Dtos;

public record LoginRequest(string UserName, string Password);
public record CreateOrderRequest(string Product, decimal Total);
public record SearchRequest(string Email);
public record FetchRequest(string Url);
