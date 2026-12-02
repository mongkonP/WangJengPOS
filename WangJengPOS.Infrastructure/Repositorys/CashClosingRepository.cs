using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CashClosingRepository : IRepository<CashClosing, long>
{
    private readonly WangJengPOSDBContext _context;

    public CashClosingRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<CashClosing> GetAll() => _context.Set<CashClosing>().AsNoTracking().ToList();

    public CashClosing? GetById(long id) => _context.Set<CashClosing>().Find(id);

    public long Insert(CashClosing entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashClosing>().Add(entity);
        _context.SaveChanges();
        return entity.CashClosingId;
    }

    public void Update(CashClosing entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashClosing>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<CashClosing>().Remove(entity);
        _context.SaveChanges();
    }
}
