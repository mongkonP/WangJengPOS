using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class PurchaseOrderRepository : IRepository<PurchaseOrder, long>
{
    private readonly WangJengPOSDBContext _context;

    public PurchaseOrderRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<PurchaseOrder> GetAll() => _context.Set<PurchaseOrder>().AsNoTracking().ToList();

    public PurchaseOrder? GetById(long id) => _context.Set<PurchaseOrder>().Find(id);

    public long Insert(PurchaseOrder entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PurchaseOrder>().Add(entity);
        _context.SaveChanges();
        return entity.PurchaseOrderId;
    }

    public void Update(PurchaseOrder entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PurchaseOrder>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<PurchaseOrder>().Remove(entity);
        _context.SaveChanges();
    }
}
