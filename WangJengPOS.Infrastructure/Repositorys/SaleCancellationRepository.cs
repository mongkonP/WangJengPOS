using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SaleCancellationRepository : IRepository<SaleCancellation, long>
{
    private readonly WangJengPOSDBContext _context;

    public SaleCancellationRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<SaleCancellation> GetAll() => _context.Set<SaleCancellation>().AsNoTracking().ToList();

    public SaleCancellation? GetById(long id) => _context.Set<SaleCancellation>().Find(id);

    public long Insert(SaleCancellation entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleCancellation>().Add(entity);
        _context.SaveChanges();
        return entity.SaleCancellationId;
    }

    public void Update(SaleCancellation entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SaleCancellation>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<SaleCancellation>().Remove(entity);
        _context.SaveChanges();
    }
}
