using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockBalanceRepository : IRepository<StockBalance, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockBalanceRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockBalance> GetAll() => _context.Set<StockBalance>().AsNoTracking().ToList();

    public StockBalance? GetById(long id) => _context.Set<StockBalance>().Find(id);

    public long Insert(StockBalance entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockBalance>().Add(entity);
        _context.SaveChanges();
        return entity.StockBalanceId;
    }

    public void Update(StockBalance entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockBalance>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockBalance>().Remove(entity);
        _context.SaveChanges();
    }
}
