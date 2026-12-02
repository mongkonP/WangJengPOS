using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CustomerGroupService : IService<CustomerGroup, int>
{
    private readonly IRepository<CustomerGroup, int> _repository;

    public CustomerGroupService(IRepository<CustomerGroup, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<CustomerGroup> GetAll() => _repository.GetAll();

    public CustomerGroup? GetById(int id) => _repository.GetById(id);

    public int Insert(CustomerGroup entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(CustomerGroup entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
