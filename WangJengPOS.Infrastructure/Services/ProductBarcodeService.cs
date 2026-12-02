using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Repositorys;

namespace WangJengPOS.Infrastructure.Services;

public sealed class ProductBarcodeService : IService<ProductBarcode, long>
{
    private readonly ProductBarcodeRepository _repository;

    public ProductBarcodeService(ProductBarcodeRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<ProductBarcode> GetAll() => _repository.GetAll();

    public ProductBarcode? GetById(long id) => _repository.GetById(id);

    public long Insert(ProductBarcode entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Validate(entity);
        return _repository.Insert(entity);
    }

    public void Update(ProductBarcode entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Validate(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);

    private void Validate(ProductBarcode entity)
    {
        if (string.IsNullOrWhiteSpace(entity.BarcodeValue))
        {
            throw new ArgumentException("A barcode value is required.", nameof(entity));
        }

        var existing = _repository.GetByBarcodeValue(entity.BarcodeValue);
        if (existing is not null && existing.ProductBarcodeId != entity.ProductBarcodeId)
        {
            throw new InvalidOperationException($"Barcode '{entity.BarcodeValue}' is already assigned.");
        }
    }
}
