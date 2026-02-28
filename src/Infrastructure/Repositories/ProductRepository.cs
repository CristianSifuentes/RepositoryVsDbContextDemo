
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    private static readonly Func<AppDbContext, Guid, Task<Product?>> _compiledGet =
        EF.CompileAsyncQuery((AppDbContext ctx, Guid id) =>
            ctx.Products.FirstOrDefault(p => p.Id == id));

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetAsync(Guid id, CancellationToken ct)
        => await _compiledGet(_context, id);

    public async Task<IReadOnlyList<Product>> GetActiveAsync(CancellationToken ct)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Product product, CancellationToken ct)
        => await _context.Products.AddAsync(product, ct);

    public Task SaveChangesAsync(CancellationToken ct)
        => _context.SaveChangesAsync(ct);
}
