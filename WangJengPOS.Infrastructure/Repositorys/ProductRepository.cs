using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class ProductRepository : IRepository<Product, long>
{
    private readonly WangJengPOSDBContext _context;

    public ProductRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Product> GetAll() => _context.Set<Product>().AsNoTracking().ToList();

    public Product? GetById(long id) => _context.Set<Product>().Find(id);

    public Product? GetBySku(string sku) =>
        _context.Products.AsNoTracking().FirstOrDefault(product => product.SKU == sku);

    public long Insert(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Product>().Add(entity);
        _context.SaveChanges();
        return entity.ProductId;
    }

    public void Update(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Product>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Product>().Remove(entity);
        _context.SaveChanges();
    }
}
