using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class GoodsReceiptDetailRepository : IRepository<GoodsReceiptDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public GoodsReceiptDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<GoodsReceiptDetail> GetAll() => _context.Set<GoodsReceiptDetail>().AsNoTracking().ToList();

    public GoodsReceiptDetail? GetById(long id) => _context.Set<GoodsReceiptDetail>().Find(id);

    public long Insert(GoodsReceiptDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<GoodsReceiptDetail>().Add(entity);
        _context.SaveChanges();
        return entity.GoodsReceiptDetailId;
    }

    public void Update(GoodsReceiptDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<GoodsReceiptDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<GoodsReceiptDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
