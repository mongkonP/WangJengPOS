using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CustomerRepository : IRepository<Customer, long>
{
    private readonly WangJengPOSDBContext _context;

    public CustomerRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Customer> GetAll() => _context.Set<Customer>().AsNoTracking().ToList();

    public Customer? GetById(long id) => _context.Set<Customer>().Find(id);

    public long Insert(Customer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Customer>().Add(entity);
        _context.SaveChanges();
        return entity.CustomerId;
    }

    public void Update(Customer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Customer>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Customer>().Remove(entity);
        _context.SaveChanges();
    }
}
