
using Application.Services;
using Domain.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=products.db"));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

app.MapPost("/products", async (
    ProductService service,
    string name,
    decimal price,
    CancellationToken ct) =>
{
    var id = await service.CreateAsync(name, price, ct);
    return Results.Ok(id);
});

app.MapGet("/products/active", async (
    ProductService service,
    CancellationToken ct) =>
{
    var products = await service.GetActiveAsync(ct);
    return Results.Ok(products);
});

app.MapGet("/products/expensive", async (
    AppDbContext context,
    CancellationToken ct) =>
{
    var result = await context.Products
        .AsNoTracking()
        .Where(p => p.Price > 100)
        .Select(p => new { p.Id, p.Name, p.Price })
        .ToListAsync(ct);

    return Results.Ok(result);
});

app.MapPost("/products/bulk-increase", async (
    AppDbContext context,
    CancellationToken ct) =>
{
    await context.Products
        .Where(p => p.IsActive)
        .ExecuteUpdateAsync(setters =>
            setters.SetProperty(p => p.Price, p => p.Price * 1.1m), ct);

    return Results.NoContent();
});

app.Run();
