using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SupplierRepository : IRepository<Supplier, int>
{
    private readonly WangJengPOSDBContext _context;

    public SupplierRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Supplier> GetAll() => _context.Set<Supplier>().AsNoTracking().ToList();

    public Supplier? GetById(int id) => _context.Set<Supplier>().Find(id);

    public int Insert(Supplier entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Supplier>().Add(entity);
        _context.SaveChanges();
        return entity.SupplierId;
    }

    public void Update(Supplier entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Supplier>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Supplier>().Remove(entity);
        _context.SaveChanges();
    }
}
