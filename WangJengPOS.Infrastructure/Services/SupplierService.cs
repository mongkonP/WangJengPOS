using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SupplierService : IService<Supplier, int>
{
    private readonly IRepository<Supplier, int> _repository;

    public SupplierService(IRepository<Supplier, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Supplier> GetAll() => _repository.GetAll();

    public Supplier? GetById(int id) => _repository.GetById(id);

    public int Insert(Supplier entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Supplier entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
