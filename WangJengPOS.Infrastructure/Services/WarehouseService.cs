using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class WarehouseService : IService<Warehouse, int>
{
    private readonly IRepository<Warehouse, int> _repository;

    public WarehouseService(IRepository<Warehouse, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Warehouse> GetAll() => _repository.GetAll();

    public Warehouse? GetById(int id) => _repository.GetById(id);

    public int Insert(Warehouse entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Warehouse entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
