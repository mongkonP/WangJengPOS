using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class UserRepository : IRepository<User, int>
{
    private readonly WangJengPOSDBContext _context;

    public UserRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<User> GetAll() => _context.Set<User>().AsNoTracking().ToList();

    public User? GetById(int id) => _context.Set<User>().Find(id);

    public User? GetByUserName(string userName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        return _context.Users.AsNoTracking().FirstOrDefault(user => user.UserName == userName);
    }

    public User? GetByEmployeeId(int employeeId) =>
        _context.Users.AsNoTracking().FirstOrDefault(user => user.EmployeeId == employeeId);

    public int Insert(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<User>().Add(entity);
        _context.SaveChanges();
        return entity.UserId;
    }

    public void Update(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<User>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<User>().Remove(entity);
        _context.SaveChanges();
    }
}
