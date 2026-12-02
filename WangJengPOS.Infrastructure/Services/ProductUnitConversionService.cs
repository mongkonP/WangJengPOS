using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Repositorys;

namespace WangJengPOS.Infrastructure.Services;

public sealed class ProductUnitConversionService : IService<ProductUnitConversion, long>
{
    private readonly ProductUnitConversionRepository _repository;

    public ProductUnitConversionService(ProductUnitConversionRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<ProductUnitConversion> GetAll() => _repository.GetAll();

    public ProductUnitConversion? GetById(long id) => _repository.GetById(id);

    public long Insert(ProductUnitConversion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Validate(entity);
        return _repository.Insert(entity);
    }

    public void Update(ProductUnitConversion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Validate(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);

    private void Validate(ProductUnitConversion entity)
    {
        if (entity.ConversionToBase <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(entity), "The conversion factor must be greater than zero.");
        }

        var existing = _repository.GetByProductAndUnit(entity.ProductId, entity.UnitId);
        if (existing is not null && existing.ProductUnitConversionId != entity.ProductUnitConversionId)
        {
            throw new InvalidOperationException("A conversion already exists for this product and unit.");
        }
    }
}
