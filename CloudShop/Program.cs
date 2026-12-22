using Microsoft.EntityFrameworkCore;
using CloudShop.Data;
using CloudShop.Models;

var builder = WebApplication.CreateBuilder(args);
var connString = builder.Configuration.GetConnectionString("DefaultConnection");

if (!string.IsNullOrEmpty(connString))
{
    builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connString));
}
else
{
    builder.Services.AddSingleton(new List<Product>
    {
        new Product { Id = 1, Name = "Игровой ноутбук (демо)", Price = 85000 },
        new Product { Id = 2, Name = "Беспроводная мышь (демо)", Price = 2500 }
    });
}

var app = builder.Build();

if (!string.IsNullOrEmpty(connString))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/products", async (IServiceProvider sp) =>
{
    var db = sp.GetService<AppDbContext>();
    if (db != null)
        return Results.Ok(await db.Products.OrderBy(p => p.Id).ToListAsync());

    var list = sp.GetRequiredService<List<Product>>();
    lock (list) return Results.Ok(list.ToArray());
});

app.MapPost("/api/products", async (Product product, IServiceProvider sp) =>
{
    if (string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0)
        return Results.BadRequest("Введите название и положительную цену");

    product.Name = product.Name.Trim();
    product.Id = 0;
    var db = sp.GetService<AppDbContext>();
    if (db != null)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return Results.Ok(product);
    }

    var list = sp.GetRequiredService<List<Product>>();
    lock (list)
    {
        product.Id = list.Count + 1;
        list.Add(product);
    }
    return Results.Ok(product);
});

app.Run();
