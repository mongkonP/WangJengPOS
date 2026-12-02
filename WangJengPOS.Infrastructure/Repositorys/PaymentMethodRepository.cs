using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class PaymentMethodRepository : IRepository<PaymentMethod, int>
{
    private readonly WangJengPOSDBContext _context;

    public PaymentMethodRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<PaymentMethod> GetAll() => _context.Set<PaymentMethod>().AsNoTracking().ToList();

    public PaymentMethod? GetById(int id) => _context.Set<PaymentMethod>().Find(id);

    public int Insert(PaymentMethod entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PaymentMethod>().Add(entity);
        _context.SaveChanges();
        return entity.PaymentMethodId;
    }

    public void Update(PaymentMethod entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PaymentMethod>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<PaymentMethod>().Remove(entity);
        _context.SaveChanges();
    }
}
