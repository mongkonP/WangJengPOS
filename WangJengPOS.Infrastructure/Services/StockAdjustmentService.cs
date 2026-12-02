using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockAdjustmentService : IService<StockAdjustment, long>
{
    private readonly IRepository<StockAdjustment, long> _repository;

    public StockAdjustmentService(IRepository<StockAdjustment, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockAdjustment> GetAll() => _repository.GetAll();

    public StockAdjustment? GetById(long id) => _repository.GetById(id);

    public long Insert(StockAdjustment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(StockAdjustment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
