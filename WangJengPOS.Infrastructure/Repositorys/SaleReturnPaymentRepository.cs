using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SaleReturnPaymentRepository : IRepository<SaleReturnPayment, long>
{
    private readonly WangJengPOSDBContext _context;

    public SaleReturnPaymentRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<SaleReturnPayment> GetAll() => _context.Set<SaleReturnPayment>().AsNoTracking().ToList();

    public SaleReturnPayment? GetById(long id) => _context.Set<SaleReturnPayment>().Find(id);

    public long Insert(SaleReturnPayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleReturnPayment>().Add(entity);
        _context.SaveChanges();
        return entity.SaleReturnPaymentId;
    }

    public void Update(SaleReturnPayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleReturnPayment>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<SaleReturnPayment>().Remove(entity);
        _context.SaveChanges();
    }
}
