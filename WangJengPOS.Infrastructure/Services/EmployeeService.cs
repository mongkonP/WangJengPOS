using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Repositorys;

namespace WangJengPOS.Infrastructure.Services;

public sealed class EmployeeService : IService<Employee, int>
{
    private readonly EmployeeRepository _repository;

    public EmployeeService(EmployeeRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Employee> GetAll() => _repository.GetAll();

    public Employee? GetById(int id) => _repository.GetById(id);

    public Employee? GetByEmployeeCode(string employeeCode) => _repository.GetByEmployeeCode(employeeCode);

    public int Insert(Employee entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Employee entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
