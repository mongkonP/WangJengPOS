using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockAdjustmentDetailRepository : IRepository<StockAdjustmentDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockAdjustmentDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockAdjustmentDetail> GetAll() => _context.Set<StockAdjustmentDetail>().AsNoTracking().ToList();

    public StockAdjustmentDetail? GetById(long id) => _context.Set<StockAdjustmentDetail>().Find(id);

    public long Insert(StockAdjustmentDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockAdjustmentDetail>().Add(entity);
        _context.SaveChanges();
        return entity.StockAdjustmentDetailId;
    }

    public void Update(StockAdjustmentDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockAdjustmentDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockAdjustmentDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
