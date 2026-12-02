using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockTransactionRepository : IRepository<StockTransaction, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockTransactionRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockTransaction> GetAll() => _context.Set<StockTransaction>().AsNoTracking().ToList();

    public StockTransaction? GetById(long id) => _context.Set<StockTransaction>().Find(id);

    public long Insert(StockTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockTransaction>().Add(entity);
        _context.SaveChanges();
        return entity.StockTransactionId;
    }

    public void Update(StockTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockTransaction>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockTransaction>().Remove(entity);
        _context.SaveChanges();
    }
}
