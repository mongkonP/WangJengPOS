using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class EmployeeRepository : IRepository<Employee, int>
{
    private readonly WangJengPOSDBContext _context;

    public EmployeeRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Employee> GetAll() => _context.Set<Employee>().AsNoTracking().ToList();

    public Employee? GetById(int id) => _context.Set<Employee>().Find(id);

    public Employee? GetByEmployeeCode(string employeeCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(employeeCode);
        return _context.Employees.AsNoTracking().FirstOrDefault(employee => employee.EmployeeCode == employeeCode);
    }

    public int Insert(Employee entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Employee>().Add(entity);
        _context.SaveChanges();
        return entity.EmployeeId;
    }

    public void Update(Employee entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Employee>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Employee>().Remove(entity);
        _context.SaveChanges();
    }
}
