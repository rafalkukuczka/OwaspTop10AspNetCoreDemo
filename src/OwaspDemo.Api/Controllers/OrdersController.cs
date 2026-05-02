using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OwaspDemo.Api.Data;
using OwaspDemo.Api.Dtos;
using OwaspDemo.Api.Models;
using OwaspDemo.Api.Security;

namespace OwaspDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(AppDbContext db) : ControllerBase
{
    // OWASP A01 - Broken Access Control: vulnerable example.
    [Authorize]
    [HttpGet("vulnerable/{id:int}")]
    public async Task<IActionResult> GetVulnerable(int id)
    {
        var order = await db.Orders.FindAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    // OWASP A01 - fixed: check resource ownership.
    [Authorize]
    [HttpGet("secure/{id:int}")]
    public async Task<IActionResult> GetSecure(int id)
    {
        var userId = User.GetUserId();
        var order = await db.Orders
            .AsNoTracking()
            .Where(o => o.Id == id && o.UserId == userId)
            .FirstOrDefaultAsync();

        return order is null ? NotFound() : Ok(order);
    }

    // OWASP A04 - Insecure Design: no business rule validation.
    [Authorize]
    [HttpPost("vulnerable")]
    public async Task<IActionResult> CreateVulnerable(CreateOrderRequest request)
    {
        var order = new Order { Product = request.Product, Total = request.Total, UserId = User.GetUserId() };
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return Created($"/api/orders/vulnerable/{order.Id}", order);
    }

    // OWASP A04 - fixed: business rule validation.
    [Authorize]
    [HttpPost("secure")]
    public async Task<IActionResult> CreateSecure(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Product))
            return BadRequest("Product is required.");
        if (request.Total <= 0 || request.Total > 100_000)
            return BadRequest("Total must be between 0 and 100000.");

        var order = new Order { Product = request.Product.Trim(), Total = request.Total, UserId = User.GetUserId() };
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return Created($"/api/orders/secure/{order.Id}", order);
    }
}
