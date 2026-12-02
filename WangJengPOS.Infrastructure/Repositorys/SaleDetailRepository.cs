using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SaleDetailRepository : IRepository<SaleDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public SaleDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<SaleDetail> GetAll() => _context.Set<SaleDetail>().AsNoTracking().ToList();

    public SaleDetail? GetById(long id) => _context.Set<SaleDetail>().Find(id);

    public long Insert(SaleDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleDetail>().Add(entity);
        _context.SaveChanges();
        return entity.SaleDetailId;
    }

    public void Update(SaleDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<SaleDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
