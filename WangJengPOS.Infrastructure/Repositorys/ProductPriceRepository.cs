using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class ProductPriceRepository : IRepository<ProductPrice, long>
{
    private readonly WangJengPOSDBContext _context;

    public ProductPriceRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<ProductPrice> GetAll() => _context.Set<ProductPrice>().AsNoTracking().ToList();

    public ProductPrice? GetById(long id) => _context.Set<ProductPrice>().Find(id);

    public long Insert(ProductPrice entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<ProductPrice>().Add(entity);
        _context.SaveChanges();
        return entity.ProductPriceId;
    }

    public void Update(ProductPrice entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<ProductPrice>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<ProductPrice>().Remove(entity);
        _context.SaveChanges();
    }
}
