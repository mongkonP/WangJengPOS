using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class ProductBarcodeRepository : IRepository<ProductBarcode, long>
{
    private readonly WangJengPOSDBContext _context;

    public ProductBarcodeRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<ProductBarcode> GetAll() => _context.Set<ProductBarcode>().AsNoTracking().ToList();

    public ProductBarcode? GetById(long id) => _context.Set<ProductBarcode>().Find(id);

    public ProductBarcode? GetByBarcodeValue(string barcodeValue) =>
        _context.ProductBarcodes.AsNoTracking().FirstOrDefault(barcode => barcode.BarcodeValue == barcodeValue);

    public long Insert(ProductBarcode entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<ProductBarcode>().Add(entity);
        _context.SaveChanges();
        return entity.ProductBarcodeId;
    }

    public void Update(ProductBarcode entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<ProductBarcode>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<ProductBarcode>().Remove(entity);
        _context.SaveChanges();
    }
}
