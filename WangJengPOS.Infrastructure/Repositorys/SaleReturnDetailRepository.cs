using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SaleReturnDetailRepository : IRepository<SaleReturnDetail, long>
{
    private readonly WangJengPOSDBContext _context;

    public SaleReturnDetailRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<SaleReturnDetail> GetAll() => _context.Set<SaleReturnDetail>().AsNoTracking().ToList();

    public SaleReturnDetail? GetById(long id) => _context.Set<SaleReturnDetail>().Find(id);

    public long Insert(SaleReturnDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleReturnDetail>().Add(entity);
        _context.SaveChanges();
        return entity.SaleReturnDetailId;
    }

    public void Update(SaleReturnDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleReturnDetail>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<SaleReturnDetail>().Remove(entity);
        _context.SaveChanges();
    }
}
