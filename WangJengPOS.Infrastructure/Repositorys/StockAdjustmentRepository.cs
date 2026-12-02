using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockAdjustmentRepository : IRepository<StockAdjustment, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockAdjustmentRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockAdjustment> GetAll() => _context.Set<StockAdjustment>().AsNoTracking().ToList();

    public StockAdjustment? GetById(long id) => _context.Set<StockAdjustment>().Find(id);

    public long Insert(StockAdjustment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockAdjustment>().Add(entity);
        _context.SaveChanges();
        return entity.StockAdjustmentId;
    }

    public void Update(StockAdjustment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockAdjustment>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockAdjustment>().Remove(entity);
        _context.SaveChanges();
    }
}
