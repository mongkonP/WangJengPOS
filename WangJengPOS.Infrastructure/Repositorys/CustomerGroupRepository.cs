using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CustomerGroupRepository : IRepository<CustomerGroup, int>
{
    private readonly WangJengPOSDBContext _context;

    public CustomerGroupRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<CustomerGroup> GetAll() => _context.Set<CustomerGroup>().AsNoTracking().ToList();

    public CustomerGroup? GetById(int id) => _context.Set<CustomerGroup>().Find(id);

    public int Insert(CustomerGroup entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CustomerGroup>().Add(entity);
        _context.SaveChanges();
        return entity.CustomerGroupId;
    }

    public void Update(CustomerGroup entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CustomerGroup>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<CustomerGroup>().Remove(entity);
        _context.SaveChanges();
    }
}
