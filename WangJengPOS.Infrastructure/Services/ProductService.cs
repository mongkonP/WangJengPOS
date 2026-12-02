using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Repositorys;

namespace WangJengPOS.Infrastructure.Services;

public sealed class ProductService : IService<Product, long>
{
    private readonly ProductRepository _repository;

    public ProductService(ProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Product> GetAll() => _repository.GetAll();

    public Product? GetById(long id) => _repository.GetById(id);

    public long Insert(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Validate(entity);
        return _repository.Insert(entity);
    }

    public void Update(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Validate(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);

    private void Validate(Product entity)
    {
        if (string.IsNullOrWhiteSpace(entity.SKU))
        {
            throw new ArgumentException("A product SKU is required.", nameof(entity));
        }

        if (string.IsNullOrWhiteSpace(entity.ProductName))
        {
            throw new ArgumentException("A product name is required.", nameof(entity));
        }

        var existing = _repository.GetBySku(entity.SKU);
        if (existing is not null && existing.ProductId != entity.ProductId)
        {
            throw new InvalidOperationException($"A product with SKU '{entity.SKU}' already exists.");
        }
    }
}
