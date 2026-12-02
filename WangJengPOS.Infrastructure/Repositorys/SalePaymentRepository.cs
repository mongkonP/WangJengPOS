using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SalePaymentRepository : IRepository<SalePayment, long>
{
    private readonly WangJengPOSDBContext _context;

    public SalePaymentRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<SalePayment> GetAll() => _context.Set<SalePayment>().AsNoTracking().ToList();

    public SalePayment? GetById(long id) => _context.Set<SalePayment>().Find(id);

    public long Insert(SalePayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SalePayment>().Add(entity);
        _context.SaveChanges();
        return entity.SalePaymentId;
    }

    public void Update(SalePayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SalePayment>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<SalePayment>().Remove(entity);
        _context.SaveChanges();
    }
}
