using Microsoft.EntityFrameworkCore;
using OwaspDemo.Api.Models;

namespace OwaspDemo.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasData(
            new AppUser { Id = 1, UserName = "alice", Role = "User", PasswordHash = "demo-not-for-prod" },
            new AppUser { Id = 2, UserName = "bob", Role = "User", PasswordHash = "demo-not-for-prod" },
            new AppUser { Id = 3, UserName = "admin", Role = "Admin", PasswordHash = "demo-not-for-prod" }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, UserId = 1, Product = "Industrial Gateway", Total = 1200, Status = "Completed" },
            new Order { Id = 2, UserId = 1, Product = "SCADA Connector", Total = 3500, Status = "Completed" },
            new Order { Id = 3, UserId = 2, Product = "MES Integration", Total = 9000, Status = "New" }
        );
    }
}
