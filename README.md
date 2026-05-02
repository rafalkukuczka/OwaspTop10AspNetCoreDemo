# OWASP Top 10 ASP.NET Core Demo

A ready-to-run ASP.NET Core Web API project showing insecure and secure implementations for common OWASP Top 10 risks.

## What is inside

- ASP.NET Core Web API (.NET 8)
- SQLite database with seeded users and orders
- JWT authentication demo
- Vulnerable vs secure endpoints
- SSRF protection service
- Broken access control examples
- Injection example
- Insecure design example
- Security headers example
- Rate limiting example
- Logging example
- xUnit tests with FluentAssertions
- PNG diagrams in `/assets`

## Demo users

All users use this demo password:

```text
Password123!
```

Users:

```text
alice / User
bob / User
admin / Admin
```

## Run

```bash
dotnet restore
dotnet run --project src/OwaspDemo.Api
```

Open Swagger in development:

```text
https://localhost:5001/swagger
```

If Visual Studio chooses another port, use the URL shown in the console.

## Run tests

```bash
dotnet test
```

## Get token

```http
POST /api/auth/login
Content-Type: application/json

{
  "userName": "alice",
  "password": "Password123!"
}
```

Copy `access_token` and use it as Bearer token in Swagger or Postman.

## Key endpoints

| Area | Vulnerable endpoint | Secure endpoint |
|---|---|---|
| Broken Access Control | `GET /api/orders/vulnerable/{id}` | `GET /api/orders/secure/{id}` |
| Admin Authorization | `GET /api/admin/vulnerable/users` | `GET /api/admin/secure/users` |
| Injection | `POST /api/search/vulnerable/users-by-email` | `POST /api/search/secure/users-by-email` |
| SSRF | `POST /api/externalfetch/vulnerable` | `POST /api/externalfetch/secure` |
| Insecure Design | `POST /api/orders/vulnerable` | `POST /api/orders/secure` |
| Crypto Demo | `GET /api/cryptodemo/vulnerable-sha1` | `GET /api/cryptodemo/secure-note` |
| Logging | - | `GET /api/diagnostics/failed-login-log-demo` |

## Example: Broken Access Control

Login as `alice`, then call:

```http
GET /api/orders/vulnerable/3
```

Order 3 belongs to `bob`, but vulnerable endpoint returns it.

Secure endpoint blocks it:

```http
GET /api/orders/secure/3
```

Expected result: `404 Not Found`.

## Example: SSRF

Vulnerable pattern:

```http
POST /api/externalfetch/vulnerable

{
  "url": "http://localhost:5000/admin"
}
```

Secure endpoint blocks non-whitelisted/internal destinations:

```http
POST /api/externalfetch/secure

{
  "url": "http://localhost:5000/admin"
}
```

Allowed hosts in the demo:

```text
api.github.com
jsonplaceholder.typicode.com
```

## Notes

This is a learning project. Do not copy the demo login/password logic into production. In production, use ASP.NET Core Identity, external IdP, strong secrets, HTTPS, secure cookies, proper token lifetime, monitoring, and dependency scanning.

## Suggested article section
You can use this project as a downloadable companion for an article titled:

**OWASP Top 10 (2025) Explained with ASP.NET Core — Real Examples...:** 
https://pkey.info/knowledge-base/owasp-top-10-aspnet-core-examples/