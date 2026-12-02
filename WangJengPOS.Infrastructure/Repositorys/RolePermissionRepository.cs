using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class RolePermissionRepository : IRepository<RolePermission, (int RoleId, int PermissionId)>
{
    private readonly WangJengPOSDBContext _context;

    public RolePermissionRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<RolePermission> GetAll() => _context.Set<RolePermission>().AsNoTracking().ToList();

    public RolePermission? GetById((int RoleId, int PermissionId) id) => _context.Set<RolePermission>().Find(id.RoleId, id.PermissionId);

    public (int RoleId, int PermissionId) Insert(RolePermission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<RolePermission>().Add(entity);
        _context.SaveChanges();
        return (entity.RoleId, entity.PermissionId);
    }

    public void Update(RolePermission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<RolePermission>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete((int RoleId, int PermissionId) id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<RolePermission>().Remove(entity);
        _context.SaveChanges();
    }
}
