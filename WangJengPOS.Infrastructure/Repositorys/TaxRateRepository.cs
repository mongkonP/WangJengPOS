using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class TaxRateRepository : IRepository<TaxRate, int>
{
    private readonly WangJengPOSDBContext _context;

    public TaxRateRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<TaxRate> GetAll() => _context.Set<TaxRate>().AsNoTracking().ToList();

    public TaxRate? GetById(int id) => _context.Set<TaxRate>().Find(id);

    public int Insert(TaxRate entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<TaxRate>().Add(entity);
        _context.SaveChanges();
        return entity.TaxRateId;
    }

    public void Update(TaxRate entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<TaxRate>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<TaxRate>().Remove(entity);
        _context.SaveChanges();
    }
}
