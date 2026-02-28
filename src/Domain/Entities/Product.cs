
using Domain;

namespace Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }

    private Product() { }

    public Product(string name, decimal price)
    {
        if (price <= 0)
            throw new DomainException("Price must be positive.");

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("Product already inactive.");

        IsActive = false;
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new DomainException("Price must be positive.");

        Price = newPrice;
    }
}
