using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class WarehouseRepository : IRepository<Warehouse, int>
{
    private readonly WangJengPOSDBContext _context;

    public WarehouseRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Warehouse> GetAll() => _context.Set<Warehouse>().AsNoTracking().ToList();

    public Warehouse? GetById(int id) => _context.Set<Warehouse>().Find(id);

    public int Insert(Warehouse entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Warehouse>().Add(entity);
        _context.SaveChanges();
        return entity.WarehouseId;
    }

    public void Update(Warehouse entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Warehouse>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Warehouse>().Remove(entity);
        _context.SaveChanges();
    }
}
