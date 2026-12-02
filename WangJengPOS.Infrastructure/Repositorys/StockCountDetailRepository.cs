using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class StockCountDetailRepository : IRepository<StockCountDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public StockCountDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<StockCountDetail> GetAll() => _context.Set<StockCountDetail>().AsNoTracking().ToList();

    public StockCountDetail? GetById(long id) => _context.Set<StockCountDetail>().Find(id);

    public long Insert(StockCountDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockCountDetail>().Add(entity);
        _context.SaveChanges();
        return entity.StockCountDetailId;
    }

    public void Update(StockCountDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<StockCountDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<StockCountDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
