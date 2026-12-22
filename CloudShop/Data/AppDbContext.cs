using Microsoft.EntityFrameworkCore;
using CloudShop.Models;

namespace CloudShop.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Product> Products { get; set; } = null!;
}
