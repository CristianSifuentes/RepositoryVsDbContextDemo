
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateAsync(string name, decimal price, CancellationToken ct)
    {
        var product = new Product(name, price);
        await _repository.AddAsync(product, ct);
        await _repository.SaveChangesAsync(ct);
        return product.Id;
    }

    public async Task<IReadOnlyList<Product>> GetActiveAsync(CancellationToken ct)
        => await _repository.GetActiveAsync(ct);
}
