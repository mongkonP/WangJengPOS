using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockCountService : IService<StockCount, long>
{
    private readonly IRepository<StockCount, long> _repository;

    public StockCountService(IRepository<StockCount, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockCount> GetAll() => _repository.GetAll();

    public StockCount? GetById(long id) => _repository.GetById(id);

    public long Insert(StockCount entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(StockCount entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
