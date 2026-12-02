using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class PurchaseOrderDetailRepository : IRepository<PurchaseOrderDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public PurchaseOrderDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<PurchaseOrderDetail> GetAll() => _context.Set<PurchaseOrderDetail>().AsNoTracking().ToList();

    public PurchaseOrderDetail? GetById(long id) => _context.Set<PurchaseOrderDetail>().Find(id);

    public long Insert(PurchaseOrderDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PurchaseOrderDetail>().Add(entity);
        _context.SaveChanges();
        return entity.PurchaseOrderDetailId;
    }

    public void Update(PurchaseOrderDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PurchaseOrderDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<PurchaseOrderDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
