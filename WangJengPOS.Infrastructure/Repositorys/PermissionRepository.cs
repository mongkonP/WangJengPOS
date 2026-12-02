using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class PermissionRepository : IRepository<Permission, int>
{
    private readonly WangJengPOSDBContext _context;

    public PermissionRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Permission> GetAll() => _context.Set<Permission>().AsNoTracking().ToList();

    public Permission? GetById(int id) => _context.Set<Permission>().Find(id);

    public int Insert(Permission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Permission>().Add(entity);
        _context.SaveChanges();
        return entity.PermissionId;
    }

    public void Update(Permission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Permission>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Permission>().Remove(entity);
        _context.SaveChanges();
    }
}
