using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class UnitService : IService<Unit, int>
{
    private readonly IRepository<Unit, int> _repository;

    public UnitService(IRepository<Unit, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Unit> GetAll() => _repository.GetAll();

    public Unit? GetById(int id) => _repository.GetById(id);

    public int Insert(Unit entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Unit entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
