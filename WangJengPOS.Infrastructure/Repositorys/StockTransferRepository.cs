using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockTransferRepository : IRepository<StockTransfer, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockTransferRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockTransfer> GetAll() => _context.Set<StockTransfer>().AsNoTracking().ToList();

    public StockTransfer? GetById(long id) => _context.Set<StockTransfer>().Find(id);

    public long Insert(StockTransfer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockTransfer>().Add(entity);
        _context.SaveChanges();
        return entity.StockTransferId;
    }

    public void Update(StockTransfer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockTransfer>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockTransfer>().Remove(entity);
        _context.SaveChanges();
    }
}
