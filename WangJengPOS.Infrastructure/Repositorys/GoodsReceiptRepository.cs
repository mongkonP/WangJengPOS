using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class GoodsReceiptRepository : IRepository<GoodsReceipt, long>
{
    private readonly WangJengPOSDBContext _context;

    public GoodsReceiptRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<GoodsReceipt> GetAll() => _context.Set<GoodsReceipt>().AsNoTracking().ToList();

    public GoodsReceipt? GetById(long id) => _context.Set<GoodsReceipt>().Find(id);

    public long Insert(GoodsReceipt entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<GoodsReceipt>().Add(entity);
        _context.SaveChanges();
        return entity.GoodsReceiptId;
    }

    public void Update(GoodsReceipt entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<GoodsReceipt>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<GoodsReceipt>().Remove(entity);
        _context.SaveChanges();
    }
}
