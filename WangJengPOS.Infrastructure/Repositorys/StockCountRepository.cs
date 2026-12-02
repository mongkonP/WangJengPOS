using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockCountRepository : IRepository<StockCount, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockCountRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockCount> GetAll() => _context.Set<StockCount>().AsNoTracking().ToList();

    public StockCount? GetById(long id) => _context.Set<StockCount>().Find(id);

    public long Insert(StockCount entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockCount>().Add(entity);
        _context.SaveChanges();
        return entity.StockCountId;
    }

    public void Update(StockCount entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockCount>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockCount>().Remove(entity);
        _context.SaveChanges();
    }
}
