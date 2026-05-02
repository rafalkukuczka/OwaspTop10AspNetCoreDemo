# OWASP Endpoint Map

## A01 Broken Access Control

Bad:

```csharp
var order = await db.Orders.FindAsync(id);
```

Good:

```csharp
var userId = User.GetUserId();
var order = await db.Orders
    .Where(o => o.Id == id && o.UserId == userId)
    .FirstOrDefaultAsync();
```

## A03 Injection

Bad:

```csharp
var sql = "SELECT * FROM Users WHERE UserName = '" + request.Email + "'";
```

Good:

```csharp
var result = await db.Users.Where(u => u.UserName == request.Email).ToListAsync();
```

## SSRF

Bad:

```csharp
await client.GetStringAsync(request.Url);
```

Good:

```csharp
await ssrfProtection.ValidateAsync(url);
```

## Insecure Design

Bad:

```csharp
new Order { Total = request.Total }
```

Good:

```csharp
if (request.Total <= 0 || request.Total > 100_000)
    return BadRequest();
```
