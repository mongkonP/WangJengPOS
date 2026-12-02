using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CustomerService : IService<Customer, long>
{
    private readonly IRepository<Customer, long> _repository;

    public CustomerService(IRepository<Customer, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Customer> GetAll() => _repository.GetAll();

    public Customer? GetById(long id) => _repository.GetById(id);

    public long Insert(Customer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Customer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
