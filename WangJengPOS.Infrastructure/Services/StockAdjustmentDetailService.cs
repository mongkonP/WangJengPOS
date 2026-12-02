using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockAdjustmentDetailService : IService<StockAdjustmentDetail, long>
{
    private readonly IRepository<StockAdjustmentDetail, long> _repository;

    public StockAdjustmentDetailService(IRepository<StockAdjustmentDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockAdjustmentDetail> GetAll() => _repository.GetAll();

    public StockAdjustmentDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(StockAdjustmentDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(StockAdjustmentDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
