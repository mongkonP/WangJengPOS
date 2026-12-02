using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CashClosingDetailRepository : IRepository<CashClosingDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public CashClosingDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<CashClosingDetail> GetAll() => _context.Set<CashClosingDetail>().AsNoTracking().ToList();

    public CashClosingDetail? GetById(long id) => _context.Set<CashClosingDetail>().Find(id);

    public long Insert(CashClosingDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashClosingDetail>().Add(entity);
        _context.SaveChanges();
        return entity.CashClosingDetailId;
    }

    public void Update(CashClosingDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashClosingDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<CashClosingDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
