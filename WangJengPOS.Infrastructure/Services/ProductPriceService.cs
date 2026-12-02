using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class ProductPriceService : IService<ProductPrice, long>
{
    private readonly IRepository<ProductPrice, long> _repository;

    public ProductPriceService(IRepository<ProductPrice, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<ProductPrice> GetAll() => _repository.GetAll();

    public ProductPrice? GetById(long id) => _repository.GetById(id);

    public long Insert(ProductPrice entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(ProductPrice entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
