using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class UnitRepository : IRepository<Unit, int>
{
    private readonly WangJengPOSDBContext _context;

    public UnitRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Unit> GetAll() => _context.Set<Unit>().AsNoTracking().ToList();

    public Unit? GetById(int id) => _context.Set<Unit>().Find(id);

    public int Insert(Unit entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Unit>().Add(entity);
        _context.SaveChanges();
        return entity.UnitId;
    }

    public void Update(Unit entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Unit>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Unit>().Remove(entity);
        _context.SaveChanges();
    }
}
