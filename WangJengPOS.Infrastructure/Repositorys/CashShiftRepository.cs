using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CashShiftRepository : IRepository<CashShift, long>
{
    private readonly WangJengPOSDBContext _context;

    public CashShiftRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<CashShift> GetAll() => _context.Set<CashShift>().AsNoTracking().ToList();

    public CashShift? GetById(long id) => _context.Set<CashShift>().Find(id);

    public long Insert(CashShift entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashShift>().Add(entity);
        _context.SaveChanges();
        return entity.CashShiftId;
    }

    public void Update(CashShift entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashShift>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<CashShift>().Remove(entity);
        _context.SaveChanges();
    }
}
