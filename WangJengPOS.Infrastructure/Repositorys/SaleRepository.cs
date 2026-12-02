using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SaleRepository : IRepository<Sale, long>
{
    private readonly WangJengPOSDBContext _context;

    public SaleRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Sale> GetAll() => _context.Set<Sale>().AsNoTracking().ToList();

    public Sale? GetById(long id) => _context.Set<Sale>().Find(id);

    public long Insert(Sale entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Sale>().Add(entity);
        _context.SaveChanges();
        return entity.SaleId;
    }

    public void Update(Sale entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Sale>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Sale>().Remove(entity);
        _context.SaveChanges();
    }
}
