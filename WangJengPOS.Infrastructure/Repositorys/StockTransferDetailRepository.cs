using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockTransferDetailRepository : IRepository<StockTransferDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockTransferDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockTransferDetail> GetAll() => _context.Set<StockTransferDetail>().AsNoTracking().ToList();

    public StockTransferDetail? GetById(long id) => _context.Set<StockTransferDetail>().Find(id);

    public long Insert(StockTransferDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockTransferDetail>().Add(entity);
        _context.SaveChanges();
        return entity.StockTransferDetailId;
    }

    public void Update(StockTransferDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockTransferDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockTransferDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
