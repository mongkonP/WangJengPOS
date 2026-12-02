using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class UserRoleRepository : IRepository<UserRole, (int UserId, int RoleId)>
{
    private readonly WangJengPOSDBContext _context;

    public UserRoleRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<UserRole> GetAll() => _context.Set<UserRole>().AsNoTracking().ToList();

    public UserRole? GetById((int UserId, int RoleId) id) => _context.Set<UserRole>().Find(id.UserId, id.RoleId);

    public (int UserId, int RoleId) Insert(UserRole entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<UserRole>().Add(entity);
        _context.SaveChanges();
        return (entity.UserId, entity.RoleId);
    }

    public void Update(UserRole entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<UserRole>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete((int UserId, int RoleId) id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<UserRole>().Remove(entity);
        _context.SaveChanges();
    }
}
