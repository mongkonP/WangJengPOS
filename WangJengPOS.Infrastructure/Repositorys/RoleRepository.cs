using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class RoleRepository : IRepository<Role, int>
{
    private readonly WangJengPOSDBContext _context;

    public RoleRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Role> GetAll() => _context.Set<Role>().AsNoTracking().ToList();

    public Role? GetById(int id) => _context.Set<Role>().Find(id);

    public Role? GetByRoleCode(string roleCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleCode);
        return _context.Roles.AsNoTracking().FirstOrDefault(role => role.RoleCode == roleCode);
    }

    public int Insert(Role entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Role>().Add(entity);
        _context.SaveChanges();
        return entity.RoleId;
    }

    public void Update(Role entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Role>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Role>().Remove(entity);
        _context.SaveChanges();
    }
}
