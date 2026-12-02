using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class ProductUnitConversionRepository : IRepository<ProductUnitConversion, long>
{
    private readonly WangJengPOSDBContext _context;

    public ProductUnitConversionRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<ProductUnitConversion> GetAll() => _context.Set<ProductUnitConversion>().AsNoTracking().ToList();

    public ProductUnitConversion? GetById(long id) => _context.Set<ProductUnitConversion>().Find(id);

    public ProductUnitConversion? GetByProductAndUnit(long productId, int unitId) =>
        _context.ProductUnitConversions.AsNoTracking()
            .FirstOrDefault(conversion => conversion.ProductId == productId && conversion.UnitId == unitId);

    public long Insert(ProductUnitConversion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<ProductUnitConversion>().Add(entity);
        _context.SaveChanges();
        return entity.ProductUnitConversionId;
    }

    public void Update(ProductUnitConversion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<ProductUnitConversion>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<ProductUnitConversion>().Remove(entity);
        _context.SaveChanges();
    }
}
