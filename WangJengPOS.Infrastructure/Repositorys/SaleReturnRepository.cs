using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SaleReturnRepository : IRepository<SaleReturn, long>
{
    private readonly WangJengPOSDBContext _context;

    public SaleReturnRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<SaleReturn> GetAll() => _context.Set<SaleReturn>().AsNoTracking().ToList();

    public SaleReturn? GetById(long id) => _context.Set<SaleReturn>().Find(id);

    public long Insert(SaleReturn entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleReturn>().Add(entity);
        _context.SaveChanges();
        return entity.SaleReturnId;
    }

    public void Update(SaleReturn entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleReturn>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<SaleReturn>().Remove(entity);
        _context.SaveChanges();
    }
}
